#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Drawing
Imports System.Windows.Forms

#End Region

#Region " InputBorderFrame "

Namespace UI

    ''' <summary>
    ''' Hosts one native numeric or combo box editor inside a fixed single-line border.
    ''' </summary>
    ''' <remarks>
    ''' The parent window clips the combo box's native outermost border pixels instead of repainting over them.
    ''' The native editor retains its text, input, drop-down, spin buttons and keyboard behavior.
    ''' </remarks>
    Friend NotInheritable Class InputBorderFrame
        Inherits Panel

        ''' <summary>
        ''' Prevents nested layout events when positioning the hosted editor.
        ''' </summary>
        Private arranging As Boolean

        ''' <summary>
        ''' Initializes a new instance of the <see cref="InputBorderFrame"/> class.
        ''' </summary>
        Public Sub New()
            Me.BorderStyle = BorderStyle.FixedSingle
            Me.TabStop = False
        End Sub

        ''' <summary>
        ''' Subscribes to native combo box geometry changes when an editor is added.
        ''' </summary>
        ''' <param name="e">
        ''' The control added to the frame.
        ''' </param>
        Protected Overrides Sub OnControlAdded(e As ControlEventArgs)
            MyBase.OnControlAdded(e)

            If TypeOf e.Control Is ComboBox Then
                AddHandler e.Control.HandleCreated, AddressOf Me.ComboGeometryChanged
                AddHandler e.Control.ClientSizeChanged, AddressOf Me.ComboGeometryChanged
                Me.PerformLayout()
            End If
        End Sub

        ''' <summary>
        ''' Removes geometry event subscriptions when an editor is removed.
        ''' </summary>
        ''' <param name="e">
        ''' The control removed from the frame.
        ''' </param>
        Protected Overrides Sub OnControlRemoved(e As ControlEventArgs)
            If TypeOf e.Control Is ComboBox Then
                RemoveHandler e.Control.HandleCreated, AddressOf Me.ComboGeometryChanged
                RemoveHandler e.Control.ClientSizeChanged, AddressOf Me.ComboGeometryChanged
            End If

            MyBase.OnControlRemoved(e)
        End Sub

        ''' <summary>
        ''' Recalculates clipping after native handle creation or changes to the editor's client size.
        ''' </summary>
        ''' <param name="sender">
        ''' The combo box whose geometry changed.
        ''' </param>
        ''' <param name="e">
        ''' The event data.
        ''' </param>
        Private Sub ComboGeometryChanged(sender As Object, e As EventArgs)
            Me.PerformLayout()
        End Sub

        ''' <summary>
        ''' Fits the native editor inside the frame without overlay painting or changing its text coordinates on focus.
        ''' </summary>
        ''' <param name="e">
        ''' The layout event data.
        ''' </param>
        Protected Overrides Sub OnLayout(e As LayoutEventArgs)
            If Me.arranging Then Return
            Me.arranging = True
            Try
                MyBase.OnLayout(e)
                ' The designer and initialization may lay out a frame before its editor is added.
                If Me.Controls.Count <> 1 Then Return

                Dim editor As Control = Me.Controls(0)
                Dim combo As ComboBox = TryCast(editor, ComboBox)
                Dim numeric As NumericUpDown = TryCast(editor, NumericUpDown)
                If combo IsNot Nothing Then
                    ' FlatStyle.Flat draws its outer border at the edges of the combo box client area.
                    ' Clip those pixels using the effective client bounds, not the requested height.
                    Const outerBorder As Integer = 1
                    Dim width As Integer = Math.Max(1, Me.ClientSize.Width + 2 * outerBorder)
                    If combo.Left <> -outerBorder OrElse combo.Top <> -outerBorder OrElse combo.Width <> width Then
                        combo.SetBounds(-outerBorder, -outerBorder, width, combo.PreferredHeight)
                    End If

                    Dim clientBounds As Rectangle = combo.ClientRectangle
                    If combo.IsHandleCreated Then
                        clientBounds = Me.RectangleToClient(combo.RectangleToScreen(clientBounds))
                    Else
                        clientBounds.Offset(combo.Location)
                    End If

                    ' Rectangle.Bottom is exclusive. The last native border pixel must be outside
                    ' the frame's client area, even when Windows adjusts the combo box height.
                    Dim verticalFrame As Integer = Me.Height - Me.ClientSize.Height
                    Dim height As Integer = Math.Max(1, clientBounds.Bottom - outerBorder) + verticalFrame
                    If Me.Height <> height Then Me.Height = height
                ElseIf numeric IsNot Nothing Then
                    ' BorderStyle.None leaves only the native editor and spinner inside the frame.
                    Dim height As Integer = numeric.PreferredHeight
                    ' Preserve the standard bordered editor height; center its borderless native child.
                    Dim frameHeight As Integer = height + 4 * SystemInformation.BorderSize.Height
                    If Me.Height <> frameHeight Then Me.Height = frameHeight
                    Dim bounds As New Rectangle(0, Math.Max(0, (Me.ClientSize.Height - height) \ 2),
                        Math.Max(1, Me.ClientSize.Width), height)
                    If numeric.Bounds <> bounds Then numeric.Bounds = bounds
                End If
            Finally
                Me.arranging = False
            End Try
        End Sub

    End Class

End Namespace

#End Region
