Option Strict On
Option Explicit On
Option Infer Off

#If NETFRAMEWORK Then
Imports System.Diagnostics
Imports System.Runtime.InteropServices
Imports Microsoft.Win32.SafeHandles

''' <summary>
''' Keeps Git's Windows subprocesses in a kill-on-close job when the host permits it.
''' </summary>
Friend NotInheritable Class WindowsProcessJob

    ''' <summary>
    ''' The native job information class for extended limit settings.
    ''' </summary>
    Private Const ExtendedLimitInformation As Integer = 9

    ''' <summary>
    ''' The native limit flag that terminates associated processes when the last job handle closes.
    ''' </summary>
    Private Const KillOnJobClose As UInteger = &H2000UI

    ''' <summary>
    ''' Prevents a default instance of the <see cref="WindowsProcessJob"/> class from being created.
    ''' </summary>
    Private Sub New()
    End Sub

    ''' <summary>
    ''' Attempts to attach a running process to a newly created kill-on-close Windows job.
    ''' </summary>
    ''' <param name="process">
    ''' The already-started process to associate with the job.
    ''' </param>
    ''' <returns>
    ''' An owned safe job handle on success, or <see langword="Nothing"/> if job creation, configuration or attachment fails. The caller must dispose a returned handle.
    ''' </returns>
    Friend Shared Function TryAttach(process As Process) As SafeFileHandle
        Dim job As SafeFileHandle = CreateJobObject(IntPtr.Zero, Nothing)
        If job.IsInvalid Then
            job.Dispose()
            Return Nothing
        End If

        Dim configuration As New ExtendedLimits()
        configuration.Basic.LimitFlags = KillOnJobClose
        Dim attached As Boolean = False
        Try
            If SetInformationJobObject(job, ExtendedLimitInformation, configuration, CUInt(Marshal.SizeOf(Of ExtendedLimits)())) AndAlso
               Not process.HasExited Then
                attached = AssignProcessToJobObject(job, process.Handle)
            End If
            Return If(attached, job, Nothing)
        Finally
            If Not attached Then job.Dispose()
        End Try
    End Function

    ''' <summary>
    ''' Maps the native JOBOBJECT_BASIC_LIMIT_INFORMATION structure.
    ''' </summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure BasicLimits

        ''' <summary>
        ''' The per-process user-mode execution time limit, in 100-nanosecond units.
        ''' </summary>
        Public PerProcessUserTimeLimit As Long

        ''' <summary>
        ''' The cumulative job user-mode execution time limit, in 100-nanosecond units.
        ''' </summary>
        Public PerJobUserTimeLimit As Long

        ''' <summary>
        ''' The flags specifying which job limits are enabled.
        ''' </summary>
        Public LimitFlags As UInteger

        ''' <summary>
        ''' The minimum process working-set size, in bytes.
        ''' </summary>
        Public MinimumWorkingSetSize As UIntPtr

        ''' <summary>
        ''' The maximum process working-set size, in bytes.
        ''' </summary>
        Public MaximumWorkingSetSize As UIntPtr

        ''' <summary>
        ''' The maximum number of active processes in the job.
        ''' </summary>
        Public ActiveProcessLimit As UInteger

        ''' <summary>
        ''' The processor affinity mask associated with the job.
        ''' </summary>
        Public Affinity As UIntPtr

        ''' <summary>
        ''' The priority class assigned to associated processes.
        ''' </summary>
        Public PriorityClass As UInteger

        ''' <summary>
        ''' The scheduling class assigned to associated processes.
        ''' </summary>
        Public SchedulingClass As UInteger
    End Structure

    ''' <summary>
    ''' Maps the native IO_COUNTERS structure containing job I/O statistics.
    ''' </summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure IoCounters

        ''' <summary>
        ''' The number of read operations.
        ''' </summary>
        Public ReadOperationCount As ULong

        ''' <summary>
        ''' The number of write operations.
        ''' </summary>
        Public WriteOperationCount As ULong

        ''' <summary>
        ''' The number of I/O operations other than reads and writes.
        ''' </summary>
        Public OtherOperationCount As ULong

        ''' <summary>
        ''' The number of bytes transferred by read operations.
        ''' </summary>
        Public ReadTransferCount As ULong

        ''' <summary>
        ''' The number of bytes transferred by write operations.
        ''' </summary>
        Public WriteTransferCount As ULong

        ''' <summary>
        ''' The number of bytes transferred by other I/O operations.
        ''' </summary>
        Public OtherTransferCount As ULong
    End Structure

    ''' <summary>
    ''' Maps the native JOBOBJECT_EXTENDED_LIMIT_INFORMATION structure.
    ''' </summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure ExtendedLimits

        ''' <summary>
        ''' The basic limit settings associated with the job.
        ''' </summary>
        Public Basic As BasicLimits

        ''' <summary>
        ''' The I/O accounting information associated with the job.
        ''' </summary>
        Public Io As IoCounters

        ''' <summary>
        ''' The maximum committed memory per process, in bytes.
        ''' </summary>
        Public ProcessMemoryLimit As UIntPtr

        ''' <summary>
        ''' The maximum committed memory for the entire job, in bytes.
        ''' </summary>
        Public JobMemoryLimit As UIntPtr

        ''' <summary>
        ''' The peak committed memory used by a process, in bytes.
        ''' </summary>
        Public PeakProcessMemoryUsed As UIntPtr

        ''' <summary>
        ''' The peak committed memory used by the job, in bytes.
        ''' </summary>
        Public PeakJobMemoryUsed As UIntPtr
    End Structure

    ''' <summary>
    ''' Creates or opens a native Windows job object.
    ''' </summary>
    ''' <param name="attributes">
    ''' A pointer to optional SECURITY_ATTRIBUTES, or IntPtr.Zero for default attributes.
    ''' </param>
    ''' <param name="name">
    ''' The optional job name; Nothing creates an unnamed job.
    ''' </param>
    ''' <returns>
    ''' An owned safe handle to the job, or an invalid handle on failure.
    ''' </returns>
    <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function CreateJobObject(attributes As IntPtr, name As String) As SafeFileHandle
    End Function

    ''' <summary>
    ''' Applies extended limit settings to a Windows job object.
    ''' </summary>
    ''' <param name="job">
    ''' The handle of the job to configure.
    ''' </param>
    ''' <param name="informationClass">
    ''' The native information class identifying the supplied structure.
    ''' </param>
    ''' <param name="information">
    ''' The extended limit information passed to the native API.
    ''' </param>
    ''' <param name="length">
    ''' The size of the information structure, in bytes.
    ''' </param>
    ''' <returns>
    ''' <see langword="True"/> on success; otherwise, <see langword="False"/>. The native last-error value provides additional information on failure.
    ''' </returns>
    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function SetInformationJobObject(job As SafeFileHandle, informationClass As Integer, ByRef information As ExtendedLimits, length As UInteger) As Boolean
    End Function

    ''' <summary>
    ''' Associates a process with a Windows job object.
    ''' </summary>
    ''' <param name="job">
    ''' The target job handle.
    ''' </param>
    ''' <param name="process">
    ''' The native handle of the process to associate with the job.
    ''' </param>
    ''' <returns>
    ''' <see langword="True"/> on success; otherwise, <see langword="False"/>. The native last-error value provides additional information on failure.
    ''' </returns>
    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function AssignProcessToJobObject(job As SafeFileHandle, process As IntPtr) As Boolean
    End Function

End Class
#End If
