#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Text

#End Region

#Region " WindowsPresentation "

Namespace UI

    ''' <summary>
    ''' Provides native Windows presentation helpers for the application.
    ''' </summary>
    Friend NotInheritable Class WindowsPresentation

        ''' <summary>
        ''' Requests rounding to the nearest displayed digit in the native size formatter.
        ''' </summary>
        Private Const RoundToNearestDisplayedDigit As UInteger = 1UI

        ''' <summary>
        ''' Prevents a default instance of the <see cref="WindowsPresentation"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Sets a Desktop Window Manager window attribute.
        ''' </summary>
        ''' <param name="window">
        ''' The window handle.
        ''' </param>
        ''' <param name="attribute">
        ''' The native attribute identifier.
        ''' </param>
        ''' <param name="value">
        ''' The attribute value.
        ''' </param>
        ''' <param name="length">
        ''' The value size in bytes.
        ''' </param>
        ''' <returns>
        ''' The native HRESULT.
        ''' </returns>
        <DllImport("dwmapi.dll", ExactSpelling:=True)>
        Private Shared Function DwmSetWindowAttribute(window As IntPtr, attribute As UInteger, ByRef value As Integer, length As UInteger) As Integer
        End Function

        ''' <summary>
        ''' Associates a native window with a visual-style application name.
        ''' </summary>
        ''' <param name="window">
        ''' The created native window handle.
        ''' </param>
        ''' <param name="subAppName">
        ''' The visual-style application name, or <see langword="Nothing"/> for the default.
        ''' </param>
        ''' <param name="subIdList">
        ''' The visual-style class list, or <see langword="Nothing"/> to retain the default class list.
        ''' </param>
        ''' <returns>
        ''' The native HRESULT.
        ''' </returns>
        <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
        Private Shared Function SetWindowTheme(window As IntPtr, subAppName As String, subIdList As String) As Integer
        End Function

        ''' <summary>
        ''' Requests the native dark Explorer visual style for a scrollable window.
        ''' </summary>
        ''' <param name="window">
        ''' The native handle of the scrollable control.
        ''' </param>
        ''' <remarks>
        ''' DarkMode_Explorer is an undocumented theme name. Its availability and scrollbar coverage
        ''' vary with the Windows build and control class. Success does not guarantee dark scrollbars.
        ''' No painting, scrolling messages or global theme settings are overridden.
        ''' </remarks>
        Friend Shared Sub RequestDarkScrollBarTheme(window As IntPtr)
            If SystemInformation.HighContrast OrElse System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime Then Return
            Dim version As Version = Environment.OSVersion.Version
            If version.Major < 10 OrElse (version.Major = 10 AndAlso version.Build < 17763) Then Return
            If Not Application.RenderWithVisualStyles Then Return

            Dim result As Integer = SetWindowTheme(window, "DarkMode_Explorer", Nothing)
            If result < 0 Then
                System.Diagnostics.Trace.TraceWarning($"Could not apply the native dark visual style (HRESULT 0x{result:X8}).")
                Dim resetResult As Integer = SetWindowTheme(window, Nothing, Nothing)
                If resetResult < 0 Then
                    System.Diagnostics.Trace.TraceWarning($"Could not restore the default native visual style (HRESULT 0x{resetResult:X8}).")
                End If
            End If
        End Sub

        ''' <summary>
        ''' Formats a byte count using the Windows Shell formatter.
        ''' </summary>
        ''' <param name="bytes">
        ''' The size in bytes.
        ''' </param>
        ''' <param name="flags">
        ''' The rounding mode.
        ''' </param>
        ''' <param name="buffer">
        ''' The output character buffer.
        ''' </param>
        ''' <param name="capacity">
        ''' The buffer capacity in characters.
        ''' </param>
        ''' <returns>
        ''' The native HRESULT.
        ''' </returns>
        <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
        Private Shared Function StrFormatByteSizeEx(bytes As ULong, flags As UInteger, <Out> buffer As StringBuilder, capacity As UInteger) As Integer
        End Function

        ''' <summary>
        ''' Compares text using Windows natural ordering.
        ''' </summary>
        ''' <param name="left">
        ''' The first string.
        ''' </param>
        ''' <param name="right">
        ''' The second string.
        ''' </param>
        ''' <returns>
        ''' A negative, zero or positive comparison result.
        ''' </returns>
        <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
        Friend Shared Function StrCmpLogicalW(left As String, right As String) As Integer
        End Function

        ''' <summary>
        ''' Applies the application's dark nonclient appearance, leaving the native default when unsupported.
        ''' </summary>
        ''' <param name="window">
        ''' The created window handle.
        ''' </param>
        Friend Shared Sub ApplyDarkTitleBar(window As IntPtr)
            If SystemInformation.HighContrast OrElse System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime Then Return
            Dim enabled As Integer = 1
            Dim result As Integer = DwmSetWindowAttribute(window, 20UI, enabled, 4UI)
            If result <> 0 Then
                result = DwmSetWindowAttribute(window, 19UI, enabled, 4UI)
                If result <> 0 Then Return ' Unsupported DWM attribute: keep the native title bar.
            End If
        End Sub

        ''' <summary>
        ''' Describes the actual exception instead of displaying only a reflection invocation wrapper.
        ''' </summary>
        ''' <param name="exception">
        ''' The exception reported by the failed operation.
        ''' </param>
        ''' <returns>
        ''' The exception type and message, including any nested exception details.
        ''' </returns>
        '''
        ''' <exception cref="ArgumentNullException">
        ''' <paramref name="exception"/> is <see langword="Nothing"/>.
        ''' </exception>
        Friend Shared Function DescribeException(exception As Exception) As String
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(exception)
#Else
            If exception Is Nothing Then Throw New ArgumentNullException(NameOf(exception))
#End If

            Dim current As Exception = exception
            While TypeOf current Is TargetInvocationException AndAlso current.InnerException IsNot Nothing
                current = current.InnerException
            End While

            Dim details As New StringBuilder()
            While current IsNot Nothing
                If details.Length > 0 Then details.AppendLine().AppendLine("Caused by:")
                details.Append(current.GetType().FullName).Append(": ").Append(current.Message)
                current = current.InnerException
            End While
            Return details.ToString()
        End Function

        ''' <summary>
        ''' Formats a nonnegative byte count with the native Shell size units.
        ''' </summary>
        ''' <param name="bytes">
        ''' The size in bytes, optionally fractional before rounding.
        ''' </param>
        ''' <returns>
        ''' The human-readable Windows size.
        ''' </returns>
        '''
        ''' <exception cref="ArgumentOutOfRangeException">
        ''' The size is negative or outside the unsigned 64-bit range.
        ''' </exception>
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
