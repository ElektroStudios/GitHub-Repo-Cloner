#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Runtime.InteropServices
Imports System.Text

#End Region

#Region " WindowsPresentation "

Namespace UI
    ''' <summary>Provides native Windows presentation helpers for the application.</summary>
    Friend NotInheritable Class WindowsPresentation

        ''' <summary>Requests rounding to the nearest displayed digit in the native size formatter.</summary>
        Private Const RoundToNearestDisplayedDigit As UInteger = 1UI

        ''' <summary>Prevents a default instance of the <see cref="WindowsPresentation"/> class from being created.</summary>
        Private Sub New()
        End Sub

        ''' <summary>Sets a Desktop Window Manager window attribute.</summary>
        ''' <param name="window">The window handle.</param>
        ''' <param name="attribute">The native attribute identifier.</param>
        ''' <param name="value">The attribute value.</param>
        ''' <param name="length">The value size in bytes.</param>
        ''' <returns>The native HRESULT.</returns>
        <DllImport("dwmapi.dll", ExactSpelling:=True)>
        Private Shared Function DwmSetWindowAttribute(window As IntPtr, attribute As UInteger, ByRef value As Integer, length As UInteger) As Integer
        End Function

        ''' <summary>Formats a byte count using the Windows Shell formatter.</summary>
        ''' <param name="bytes">The size in bytes.</param>
        ''' <param name="flags">The rounding mode.</param>
        ''' <param name="buffer">The output character buffer.</param>
        ''' <param name="capacity">The buffer capacity in characters.</param>
        ''' <returns>The native HRESULT.</returns>
        <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
        Private Shared Function StrFormatByteSizeEx(bytes As ULong, flags As UInteger, <Out> buffer As StringBuilder, capacity As UInteger) As Integer
        End Function

        ''' <summary>Compares text using Windows natural ordering.</summary>
        ''' <param name="left">The first string.</param>
        ''' <param name="right">The second string.</param>
        ''' <returns>A negative, zero or positive comparison result.</returns>
        <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
        Friend Shared Function StrCmpLogicalW(left As String, right As String) As Integer
        End Function

        ''' <summary>Applies the application's dark nonclient appearance, leaving the native default when unsupported.</summary>
        ''' <param name="window">The created window handle.</param>
        Friend Shared Sub ApplyDarkTitleBar(window As IntPtr)
            If SystemInformation.HighContrast OrElse System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime Then Return
            Dim enabled As Integer = 1
            Dim result As Integer = DwmSetWindowAttribute(window, 20UI, enabled, 4UI)
            If result <> 0 Then
                result = DwmSetWindowAttribute(window, 19UI, enabled, 4UI)
                If result <> 0 Then Return ' Unsupported DWM attribute: keep the native title bar.
            End If
        End Sub

        ''' <summary>Formats a nonnegative byte count with the native Shell size units.</summary>
        ''' <param name="bytes">The size in bytes, optionally fractional before rounding.</param>
        ''' <returns>The human-readable Windows size.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">The size is negative or outside the unsigned 64-bit range.</exception>
        Friend Shared Function FormatBytes(bytes As Decimal) As String
            If bytes < 0D OrElse bytes > ULong.MaxValue Then Throw New ArgumentOutOfRangeException(NameOf(bytes))
            Dim buffer As New StringBuilder(64)
            Dim hr As Integer = StrFormatByteSizeEx(CULng(bytes), RoundToNearestDisplayedDigit, buffer, CUInt(buffer.Capacity))
            If hr < 0 Then Marshal.ThrowExceptionForHR(hr)
            Return buffer.ToString()
        End Function
    End Class
End Namespace

#End Region
