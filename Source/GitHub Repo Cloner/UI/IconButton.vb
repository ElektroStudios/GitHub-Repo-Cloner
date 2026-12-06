Option Strict On
Option Explicit On
Option Infer Off

Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging

Namespace UI

    ''' <summary>
    ''' An icon-only control with button semantics and fully custom painting.
    ''' </summary>
    Public NotInheritable Class IconButton
        Inherits Control

        ''' <summary>
        ''' The owned bitmap containing the current glyph, or Nothing until assigned.
        ''' </summary>
        Private icon As Bitmap

        ''' <summary>
        ''' Indicates whether the pointer is over the control.
        ''' </summary>
        Private pointerInside As Boolean

        ''' <summary>
        ''' Indicates whether a left-button press is in progress.
        ''' </summary>
        Private pointerPressed As Boolean

        ''' <summary>
        ''' The activation key currently held down, or Keys.None.
        ''' </summary>
        Private pressedKey As Keys

        ''' <summary>
        ''' Indicates whether focus was acquired through pointer interaction.
        ''' </summary>
        Private pointerFocus As Boolean

        ''' <summary>
        ''' Initializes a new instance of the <see cref="IconButton"/> class.
        ''' </summary>
        Public Sub New()
            Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                        ControlStyles.OptimizedDoubleBuffer Or ControlStyles.SupportsTransparentBackColor Or
                        ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
            Me.SetStyle(ControlStyles.StandardClick Or ControlStyles.StandardDoubleClick, False)
            Me.BackColor = Color.Transparent
            Me.TabStop = True
            Me.AccessibleRole = AccessibleRole.PushButton
        End Sub

        ''' <summary>
        ''' Copies a glyph into an owned bitmap and preserves its alpha channel.
        ''' </summary>
        ''' <param name="image">
        ''' The source image to copy; ownership of the source remains with the caller.
        ''' </param>
        '''
        ''' <exception cref="ArgumentNullException">
        ''' The source image is <see langword="Nothing"/>.
        ''' </exception>
        Public Sub SetIcon(image As Image)
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(image)
#Else
            If image Is Nothing Then Throw New ArgumentNullException(NameOf(image))
#End If

            Dim bitmap As New Bitmap(image.Width, image.Height, PixelFormat.Format32bppPArgb)
            Try
                Using graphics As Graphics = Graphics.FromImage(bitmap)
                    graphics.CompositingMode = CompositingMode.SourceCopy
                    Dim bounds As New Rectangle(0, 0, bitmap.Width, bitmap.Height)
                    graphics.DrawImage(image, bounds, bounds, GraphicsUnit.Pixel)
                End Using
            Catch
                bitmap.Dispose()
                Throw
            End Try

            If Me.icon IsNot Nothing Then Me.icon.Dispose()
            Me.icon = bitmap
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Releases the owned glyph when disposing the control and invokes base disposal.
        ''' </summary>
        ''' <param name="disposing">
        ''' <see langword="True"/> to release managed resources as well as unmanaged resources; otherwise, <see langword="False"/>.
        ''' </param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso Me.icon IsNot Nothing Then
                Me.icon.Dispose()
                Me.icon = Nothing
            End If
            MyBase.Dispose(disposing)
        End Sub

        ''' <summary>
        ''' Paints the glyph, interaction background and keyboard focus indicator.
        ''' </summary>
        ''' <param name="e">
        ''' The paint event data, including the graphics surface and clipping rectangle.
        ''' </param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim diameter As Integer = Math.Min(Me.Width, Me.Height) - Me.LogicalToDeviceUnits(6)
            If diameter <= 0 Then Return

            Dim graphics As Graphics = e.Graphics
            Dim state As GraphicsState = graphics.Save()
            Try
                graphics.SmoothingMode = SmoothingMode.AntiAlias
                graphics.CompositingMode = CompositingMode.SourceOver
                Dim circle As New Rectangle((Me.Width - diameter) \ 2, (Me.Height - diameter) \ 2, diameter, diameter)
                Dim pressed As Boolean = (Me.pointerInside AndAlso Me.pointerPressed) OrElse Me.pressedKey <> Keys.None
                If Me.Enabled AndAlso (Me.pointerInside OrElse pressed) Then
                    Using fill As New SolidBrush(If(pressed, Color.FromArgb(48, 54, 61), Color.FromArgb(33, 38, 45)))
                        graphics.FillEllipse(fill, circle)
                    End Using
                End If

                If Me.icon IsNot Nothing Then
                    Me.PaintIcon(graphics, Math.Min(diameter, Me.LogicalToDeviceUnits(20)))
                End If

                If Me.Enabled AndAlso Me.Focused AndAlso Not Me.pointerFocus AndAlso Me.ShowFocusCues Then
                    Dim focusColor As Color = If(SystemInformation.HighContrast, SystemColors.Highlight, Color.FromArgb(88, 166, 255))
                    Using outline As New Pen(focusColor, Me.LogicalToDeviceUnits(2))
                        graphics.DrawEllipse(outline, circle)
                    End Using
                End If
            Finally
                graphics.Restore(state)
            End Try
        End Sub

        ''' <summary>
        ''' Draws the owned glyph centered at the specified maximum size, reducing opacity when disabled.
        ''' </summary>
        ''' <param name="graphics">
        ''' The borrowed graphics surface used for painting.
        ''' </param>
        ''' <param name="size">
        ''' The maximum width or height of the rendered glyph, in device pixels.
        ''' </param>
        Private Sub PaintIcon(graphics As Graphics, size As Integer)
            Dim scale As Double = size / CDbl(Math.Max(Me.icon.Width, Me.icon.Height))
            Dim width As Integer = Math.Max(1, CInt(Math.Round(Me.icon.Width * scale)))
            Dim height As Integer = Math.Max(1, CInt(Math.Round(Me.icon.Height * scale)))
            Dim target As New Rectangle((Me.Width - width) \ 2, (Me.Height - height) \ 2, width, height)

            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic
            graphics.PixelOffsetMode = PixelOffsetMode.Half
            Using attributes As New ImageAttributes()
                attributes.SetWrapMode(WrapMode.TileFlipXY)
                If Not Me.Enabled Then
                    attributes.SetColorMatrix(New ColorMatrix() With {.Matrix33 = 0.45F})
                End If
                graphics.DrawImage(Me.icon, target, 0, 0, Me.icon.Width, Me.icon.Height, GraphicsUnit.Pixel, attributes)
            End Using
        End Sub

        ''' <summary>
        ''' Records pointer entry and refreshes the hover appearance.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            Me.pointerInside = True
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Records pointer departure and refreshes the hover appearance.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            Me.pointerInside = False
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Captures a left-button press on an enabled control and moves focus to it.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If e.Button <> MouseButtons.Left OrElse Not Me.Enabled Then Return

            Me.pointerFocus = True
            Me.Focus()
            Me.pointerPressed = True
            Me.Capture = True
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Releases pointer capture and activates the control if the press ends within its bounds.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            MyBase.OnMouseUp(e)
            If e.Button <> MouseButtons.Left Then Return

            Dim activate As Boolean = Me.pointerPressed AndAlso Me.ClientRectangle.Contains(e.Location)
            Me.pointerPressed = False
            Me.Capture = False
            Me.Invalidate()
            If activate Then Me.PerformClick()
        End Sub

        ''' <summary>
        ''' Clears the pressed state if mouse capture is lost.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            MyBase.OnMouseCaptureChanged(e)
            If Not Me.Capture Then
                Me.pointerPressed = False
                Me.Invalidate()
            End If
        End Sub

        ''' <summary>
        ''' Determines whether a key is processed as an input key by the control, including Space and Enter.
        ''' </summary>
        ''' <param name="keyData">
        ''' The key code and modifier flags to classify.
        ''' </param>
        ''' <returns>
        ''' <see langword="True"/> for Space, Enter or a key accepted by the base implementation; otherwise, <see langword="False"/>.
        ''' </returns>
        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            Dim key As Keys = keyData And Keys.KeyCode
            Return key = Keys.Space OrElse key = Keys.Enter OrElse MyBase.IsInputKey(keyData)
        End Function

        ''' <summary>
        ''' Records an unmodified activation key press and refreshes the keyboard interaction state.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            If e.Modifiers <> Keys.None OrElse (e.KeyCode <> Keys.Space AndAlso e.KeyCode <> Keys.Enter) Then Return

            If Me.pressedKey = Keys.None Then Me.pressedKey = e.KeyCode
            Me.pointerFocus = False
            e.Handled = True
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Completes the matching activation key press and invokes the click action while focused.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
            MyBase.OnKeyUp(e)
            If e.KeyCode <> Me.pressedKey Then Return

            Me.pressedKey = Keys.None
            e.Handled = True
            Me.Invalidate()
            If Me.Focused Then Me.PerformClick()
        End Sub

        ''' <summary>
        ''' Refreshes the focus indication after the control receives focus.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Clears pointer and keyboard interaction state when focus leaves the control.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnLostFocus(e As EventArgs)
            Me.pointerFocus = False
            Me.pointerPressed = False
            Me.pressedKey = Keys.None
            MyBase.OnLostFocus(e)
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Refreshes the control when Windows changes keyboard or focus cue visibility.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnChangeUICues(e As UICuesEventArgs)
            MyBase.OnChangeUICues(e)
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Clears pending activation state and refreshes the enabled or disabled appearance.
        ''' </summary>
        ''' <param name="e">
        ''' The event data supplied by WinForms.
        ''' </param>
        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            Me.pointerPressed = False
            Me.pressedKey = Keys.None
            MyBase.OnEnabledChanged(e)
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Creates the accessible object exposing the control's button action.
        ''' </summary>
        ''' <returns>
        ''' An accessible object exposing the icon button's default action.
        ''' </returns>
        Protected Overrides Function CreateAccessibilityInstance() As AccessibleObject
            Return New IconButtonAccessibleObject(Me)
        End Function

        ''' <summary>
        ''' Raises the click event when the control is visible and enabled.
        ''' </summary>
        Private Sub PerformClick()
            If Me.Enabled AndAlso Me.Visible Then Me.OnClick(EventArgs.Empty)
        End Sub

        ''' <summary>
        ''' Exposes the icon button's default action to accessibility clients.
        ''' </summary>
        Private NotInheritable Class IconButtonAccessibleObject
            Inherits ControlAccessibleObject

            ''' <summary>
            ''' The icon button represented by this accessible object.
            ''' </summary>
            Private ReadOnly button As IconButton

            ''' <summary>
            ''' Initializes a new instance of the <see cref="IconButtonAccessibleObject"/> class.
            ''' </summary>
            ''' <param name="button">
            ''' The icon button exposed to accessibility clients.
            ''' </param>
            Public Sub New(button As IconButton)
                MyBase.New(button)
                Me.button = button
            End Sub

            ''' <summary>
            ''' Gets the accessible name of the default button action.
            ''' </summary>
            ''' <value>
            ''' The string "Press".
            ''' </value>
            Public Overrides ReadOnly Property DefaultAction As String
                Get
                    Return "Press"
                End Get
            End Property

            ''' <summary>
            ''' Invokes the represented button's default click action.
            ''' </summary>
            Public Overrides Sub DoDefaultAction()
                Me.button.PerformClick()
            End Sub
        End Class

    End Class
End Namespace
