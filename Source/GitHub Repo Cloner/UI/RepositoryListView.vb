#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.ComponentModel
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

#End Region

Namespace UI

    ''' <summary>
    ''' A native details list with double-buffered rows and custom column headers.
    ''' </summary>
    Friend NotInheritable Class RepositoryListView
        Inherits ListView

        ''' <summary>
        ''' The Windows notification message.
        ''' </summary>
        Private Const WmNotify As Integer = &H4E

        ''' <summary>
        ''' The list-view message that retrieves its header window.
        ''' </summary>
        Private Const LvmGetHeader As Integer = &H101F

        ''' <summary>
        ''' The custom-draw notification code.
        ''' </summary>
        Private Const NmCustomDraw As Integer = -12

        ''' <summary>
        ''' The control prepaint stage.
        ''' </summary>
        Private Const CddsPrePaint As UInteger = 1UI

        ''' <summary>
        ''' The individual header item prepaint stage.
        ''' </summary>
        Private Const CddsItemPrePaint As UInteger = &H10001UI

        ''' <summary>
        ''' Requests individual header item notifications.
        ''' </summary>
        Private Const CdrfNotifyItemDraw As Integer = &H20

        ''' <summary>
        ''' Indicates that the item has been painted by the application.
        ''' </summary>
        Private Const CdrfSkipDefault As Integer = 4

        ''' <summary>
        ''' The active sort column, or -1 when none is active.
        ''' </summary>
        Private sortColumn As Integer = -1

        ''' <summary>
        ''' Whether the active sort direction is ascending.
        ''' </summary>
        Private sortAscending As Boolean = True

        ''' <summary>
        ''' Initializes a native list with buffered row painting.
        ''' </summary>
        Public Sub New()
            Me.DoubleBuffered = True
        End Sub

        ''' <summary>
        ''' Requests the native dark visual style when the list-view handle is created.
        ''' </summary>
        ''' <param name="e">
        ''' The event data.
        ''' </param>
        Protected Overrides Sub OnHandleCreated(e As EventArgs)
            MyBase.OnHandleCreated(e)
            WindowsPresentation.RequestDarkScrollBarTheme(Me.Handle)
        End Sub

        ''' <summary>
        ''' Contains the source and code of a native notification.
        ''' </summary>
        <StructLayout(LayoutKind.Sequential)>
        Private Structure NotificationHeader

            ''' <summary>
            ''' The originating window.
            ''' </summary>
            Public Window As IntPtr

            ''' <summary>
            ''' The originating control identifier.
            ''' </summary>
            Public Identifier As UIntPtr

            ''' <summary>
            ''' The notification code.
            ''' </summary>
            Public Code As Integer
        End Structure

        ''' <summary>
        ''' Contains the native rectangle coordinates.
        ''' </summary>
        <StructLayout(LayoutKind.Sequential)>
        Private Structure NativeRectangle

            ''' <summary>
            ''' The left coordinate.
            ''' </summary>
            Public Left As Integer

            ''' <summary>
            ''' The top coordinate.
            ''' </summary>
            Public Top As Integer

            ''' <summary>
            ''' The right coordinate.
            ''' </summary>
            Public Right As Integer

            ''' <summary>
            ''' The bottom coordinate.
            ''' </summary>
            Public Bottom As Integer
        End Structure

        ''' <summary>
        ''' Contains the native custom-draw notification data.
        ''' </summary>
        <StructLayout(LayoutKind.Sequential)>
        Private Structure CustomDraw

            ''' <summary>
            ''' The notification header.
            ''' </summary>
            Public Header As NotificationHeader

            ''' <summary>
            ''' The current drawing stage.
            ''' </summary>
            Public Stage As UInteger

            ''' <summary>
            ''' The borrowed drawing context.
            ''' </summary>
            Public DeviceContext As IntPtr

            ''' <summary>
            ''' The bounds of the control or item.
            ''' </summary>
            Public Bounds As NativeRectangle

            ''' <summary>
            ''' The header item index.
            ''' </summary>
            Public Item As UIntPtr

            ''' <summary>
            ''' The native item state.
            ''' </summary>
            Public State As UInteger

            ''' <summary>
            ''' The application-defined item data.
            ''' </summary>
            Public ItemData As IntPtr
        End Structure

        ''' <summary>
        ''' Sends a message to a native window.
        ''' </summary>
        ''' <param name="window">
        ''' The destination window.
        ''' </param>
        ''' <param name="message">
        ''' The message identifier.
        ''' </param>
        ''' <param name="wParam">
        ''' The first message parameter.
        ''' </param>
        ''' <param name="lParam">
        ''' The second message parameter.
        ''' </param>
        ''' <returns>
        ''' The native message result.
        ''' </returns>
        <DllImport("user32.dll", EntryPoint:="SendMessageW", ExactSpelling:=True)>
        Private Shared Function SendMessage(window As IntPtr, message As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
        End Function

        ''' <summary>
        ''' Invalidates a window client area without erasing its background.
        ''' </summary>
        ''' <param name="window">
        ''' The window to invalidate.
        ''' </param>
        ''' <param name="rectangle">
        ''' A rectangle pointer, or zero for the entire client area.
        ''' </param>
        ''' <param name="erase">
        ''' Whether to request background erasure.
        ''' </param>
        ''' <returns>
        ''' Whether invalidation succeeded.
        ''' </returns>
        <DllImport("user32.dll", ExactSpelling:=True)>
        Private Shared Function InvalidateRect(window As IntPtr, rectangle As IntPtr, <MarshalAs(UnmanagedType.Bool)> [erase] As Boolean) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        ''' <summary>
        ''' Gets the bounds of a native window's client area.
        ''' </summary>
        ''' <param name="window">
        ''' The window to query.
        ''' </param>
        ''' <param name="rectangle">
        ''' The returned client rectangle.
        ''' </param>
        ''' <returns>
        ''' Whether the query succeeded.
        ''' </returns>
        <DllImport("user32.dll", ExactSpelling:=True)>
        Private Shared Function GetClientRect(window As IntPtr, ByRef rectangle As NativeRectangle) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        ''' <summary>
        ''' Updates the header indicator without invalidating the rows.
        ''' </summary>
        ''' <param name="column">
        ''' The sorted column index.
        ''' </param>
        ''' <param name="ascending">
        ''' Whether the sort is ascending.
        ''' </param>
        Friend Sub SetSortIndicator(column As Integer, ascending As Boolean)
            If Me.sortColumn = column AndAlso Me.sortAscending = ascending Then Return
            Me.sortColumn = column
            Me.sortAscending = ascending
            If Me.IsHandleCreated Then
                Dim header As IntPtr = SendMessage(Me.Handle, LvmGetHeader, IntPtr.Zero, IntPtr.Zero)
                If header <> IntPtr.Zero Then
                    If Not InvalidateRect(header, IntPtr.Zero, False) Then Return
                End If
            End If
        End Sub

        ''' <summary>
        ''' Gets a DPI-scaled minimum column width.
        ''' </summary>
        ''' <returns>
        ''' The minimum width in device pixels.
        ''' </returns>
        Private Function MinimumColumnWidth() As Integer
            Return Math.Max(1, CInt(Math.Ceiling(64.0R * Me.DeviceDpi / 96.0R)))
        End Function

        ''' <summary>
        ''' Rejects interactive column widths that would make a column disappear.
        ''' </summary>
        ''' <param name="e">
        ''' The proposed column width.
        ''' </param>
        Protected Overrides Sub OnColumnWidthChanging(e As ColumnWidthChangingEventArgs)
            MyBase.OnColumnWidthChanging(e)
            If e.NewWidth >= 0 AndAlso e.NewWidth < Me.MinimumColumnWidth() Then
                e.NewWidth = Me.MinimumColumnWidth()
                e.Cancel = True
            End If
        End Sub

        ''' <summary>
        ''' Enforces the minimum after resizing or native auto-sizing.
        ''' </summary>
        ''' <param name="e">
        ''' The changed column.
        ''' </param>
        Protected Overrides Sub OnColumnWidthChanged(e As ColumnWidthChangedEventArgs)
            If e.ColumnIndex >= 0 AndAlso e.ColumnIndex < Me.Columns.Count Then
                Dim header As ColumnHeader = Me.Columns(e.ColumnIndex)
                Dim minimum As Integer = Me.MinimumColumnWidth()
                If header.Width >= 0 AndAlso header.Width < minimum Then header.Width = minimum
            End If
            MyBase.OnColumnWidthChanged(e)
        End Sub

        ''' <summary>
        ''' Handles header custom draw while leaving list-view row notifications native.
        ''' </summary>
        ''' <param name="m">
        ''' The Windows message.
        ''' </param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            If m.Msg = WmNotify AndAlso m.LParam <> IntPtr.Zero AndAlso Me.IsHandleCreated AndAlso
                Not SystemInformation.HighContrast AndAlso LicenseManager.UsageMode <> LicenseUsageMode.Designtime Then
                Dim notice As NotificationHeader = Marshal.PtrToStructure(Of NotificationHeader)(m.LParam)
                If notice.Code = NmCustomDraw AndAlso notice.Window <> IntPtr.Zero AndAlso
                    notice.Window = SendMessage(Me.Handle, LvmGetHeader, IntPtr.Zero, IntPtr.Zero) Then
                    Dim draw As CustomDraw = Marshal.PtrToStructure(Of CustomDraw)(m.LParam)
                    If draw.Stage = CddsPrePaint Then
                        Dim bounds As NativeRectangle
                        If GetClientRect(notice.Window, bounds) Then
                            Using g As Graphics = Graphics.FromHdc(draw.DeviceContext), background As New SolidBrush(Color.FromArgb(33, 38, 45))
                                g.FillRectangle(background, Rectangle.FromLTRB(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom))
                            End Using
                        End If
                        m.Result = New IntPtr(CdrfNotifyItemDraw)
                        Return
                    ElseIf draw.Stage = CddsItemPrePaint AndAlso draw.Item.ToUInt64() < CULng(Me.Columns.Count) Then
                        Me.PaintHeader(draw)
                        m.Result = New IntPtr(CdrfSkipDefault)
                        Return
                    End If
                End If
            End If
            MyBase.WndProc(m)
        End Sub

        ''' <summary>
        ''' Draws a header caption and a separate right-aligned sorting arrow.
        ''' </summary>
        ''' <param name="draw">
        ''' The native header drawing notification.
        ''' </param>
        Private Sub PaintHeader(draw As CustomDraw)
            Dim bounds As Rectangle = Rectangle.FromLTRB(draw.Bounds.Left, draw.Bounds.Top, draw.Bounds.Right, draw.Bounds.Bottom)
            If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return
            Dim index As Integer = CInt(draw.Item.ToUInt64())
            Dim margin As Integer = Math.Max(4, CInt(Math.Ceiling(6.0R * Me.DeviceDpi / 96.0R)))
            Dim arrowWidth As Integer = Math.Max(8, CInt(Math.Ceiling(9.0R * Me.DeviceDpi / 96.0R)))
            Dim hasArrow As Boolean = index = Me.sortColumn
            Dim textBounds As Rectangle = Rectangle.FromLTRB(bounds.Left + margin, bounds.Top, bounds.Right - margin - If(hasArrow, arrowWidth + margin, 0), bounds.Bottom)
            Using g As Graphics = Graphics.FromHdc(draw.DeviceContext), background As New SolidBrush(Color.FromArgb(33, 38, 45)),
                  border As New Pen(Color.FromArgb(48, 54, 61)), arrow As New SolidBrush(Me.ForeColor)
                g.SetClip(bounds, Drawing2D.CombineMode.Intersect)
                g.FillRectangle(background, bounds)
                g.DrawLine(border, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom - 1)
                g.DrawLine(border, bounds.Left, bounds.Bottom - 1, bounds.Right - 1, bounds.Bottom - 1)
                If textBounds.Width > 0 Then
                    TextRenderer.DrawText(g, Me.Columns(index).Text, Me.Font, textBounds, Me.ForeColor,
                        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or TextFormatFlags.PreserveGraphicsClipping)
                End If
                If hasArrow AndAlso bounds.Width >= arrowWidth + margin * 2 Then
                    Dim right As Integer = bounds.Right - margin - 1
                    Dim left As Integer = right - arrowWidth
                    Dim center As Integer = (left + right) \ 2
                    Dim middle As Integer = bounds.Top + bounds.Height \ 2
                    Dim half As Integer = Math.Max(2, arrowWidth \ 3)
                    Dim tip As Integer = If(Me.sortAscending, middle - half, middle + half)
                    Dim baseY As Integer = If(Me.sortAscending, middle + half, middle - half)
                    g.FillPolygon(arrow, New Point() {New Point(center, tip), New Point(left, baseY), New Point(right, baseY)})
                End If
            End Using
        End Sub
    End Class
End Namespace
