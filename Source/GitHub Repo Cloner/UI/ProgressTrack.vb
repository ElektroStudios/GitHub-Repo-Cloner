Option Strict On
Option Explicit On
Option Infer Off

Namespace UI

    ''' <summary>
    ''' A dark progress track with a themed fill.
    ''' </summary>
    Public NotInheritable Class ProgressTrack
        Inherits Control

        ''' <summary>
        ''' The displayed progress fraction, clamped to the inclusive range from zero to one.
        ''' </summary>
        Private fraction As Single

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ProgressTrack"/> class.
        ''' </summary>
        Public Sub New()
            Me.DoubleBuffered = True
            Me.ResizeRedraw = True
            Me.AccessibleRole = AccessibleRole.ProgressBar
            Me.TabStop = False
        End Sub

        ''' <summary>
        ''' Updates the displayed progress fraction and invalidates the track only when the fraction changes.
        ''' </summary>
        ''' <param name="value">
        ''' The current progress value.
        ''' </param>
        ''' <param name="maximum">
        ''' The maximum progress value; a nonpositive maximum produces an empty track.
        ''' </param>
        Public Sub UpdateProgress(value As Integer, maximum As Integer)
            Dim nextFraction As Single = If(maximum > 0, CSng(Math.Min(1.0, Math.Max(0.0, value / CDbl(maximum)))), 0.0F)
            If Me.fraction = nextFraction Then Return
            Me.fraction = nextFraction
            Me.Invalidate()
        End Sub

        ''' <summary>
        ''' Paints the filled portion of the progress track using its foreground color.
        ''' </summary>
        ''' <param name="e">
        ''' The paint event data, including the graphics surface and clipping rectangle.
        ''' </param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim width As Integer = CInt(Math.Floor(Me.ClientSize.Width * Me.fraction))
            If width > 0 AndAlso Me.ClientSize.Height > 0 Then
                Using brush As New SolidBrush(Me.ForeColor)
                    e.Graphics.FillRectangle(brush, New Rectangle(0, 0, width, Me.ClientSize.Height))
                End Using
            End If
        End Sub
    End Class
End Namespace
