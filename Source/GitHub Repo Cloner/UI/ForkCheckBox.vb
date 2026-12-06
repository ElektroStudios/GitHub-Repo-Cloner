Option Strict On
Option Explicit On
Option Infer Off

Imports System.Drawing.Drawing2D

Namespace UI

    ''' <summary>
    ''' A keyboard-accessible checkbox with a fully painted dark surface.
    ''' </summary>
    Public NotInheritable Class ForkCheckBox
        Inherits CheckBox

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ForkCheckBox"/> class.
        ''' </summary>
        Public Sub New()
            Me.SetStyle(ControlStyles.Opaque Or ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
            Me.AutoSize = False
            Me.FlatStyle = FlatStyle.Flat
        End Sub

        ''' <summary>
        ''' Paints the checkbox background, check mark, caption and keyboard focus indication.
        ''' </summary>
        ''' <param name="e">
        ''' The paint event data, including the graphics surface and clipping rectangle.
        ''' </param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            'A reused WinForms paint buffer can contain pixels from another control.
            Using background As New SolidBrush(Me.BackColor)
                e.Graphics.FillRectangle(background, e.ClipRectangle)
            End Using

            Dim size As Integer = Math.Min(Me.Height - 4, Me.Font.Height)
            If size < 4 Then Return
            Dim box As New Rectangle(3, (Me.Height - size) \ 2, size, size)
            Dim ink As Color = If(Me.Enabled, Color.Gainsboro, Color.Gray)
            Dim accent As Color = If(Me.Enabled AndAlso Me.Checked, Color.FromArgb(54, 99, 146), Color.FromArgb(33, 38, 45))
            Dim hovered As Boolean = Me.Enabled AndAlso Me.ClientRectangle.Contains(Me.PointToClient(Cursor.Position))
            Using fill As New SolidBrush(accent), border As New Pen(If(hovered OrElse Me.Focused, Color.LightSteelBlue, Color.SlateGray))
                e.Graphics.FillRectangle(fill, box)
                e.Graphics.DrawRectangle(border, box)
            End Using
            If Me.Checked Then
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                Using mark As New Pen(ink, CSng(size) / 8)
                    e.Graphics.DrawLines(mark, {New Point(box.X + size \ 5, box.Y + size \ 2), New Point(box.X + size * 2 \ 5, box.Y + size * 7 \ 10), New Point(box.X + size * 4 \ 5, box.Y + size \ 4)})
                End Using
            End If
            Dim labelArea As Rectangle = Rectangle.FromLTRB(box.Right + 7, 0, Me.Width, Me.Height)
            TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, labelArea, ink, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix Or TextFormatFlags.PreserveGraphicsClipping)
            If Me.Focused AndAlso Me.ShowFocusCues Then ControlPaint.DrawFocusRectangle(e.Graphics, labelArea, ink, Me.BackColor)
        End Sub
    End Class
End Namespace
