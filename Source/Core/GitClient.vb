Option Strict On
Option Explicit On
Option Infer Off

Imports System.ComponentModel
Imports System.Diagnostics
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.Win32.SafeHandles

''' <summary>
''' Runs Git without a console window and reports transfer information from stderr.
''' </summary>
Public NotInheritable Class GitClient
    Implements IGitClient, IExistingRepositoryGitClient

    ''' <summary>
    ''' The pattern identifying Git diagnostics associated with potentially transient network failures.
    ''' </summary>
    Private Shared ReadOnly StalledNetwork As New Regex(
        "could not resolve (host|proxy)|failed to connect|connection (reset|timed out|closed|refused)|operation (timed out|too slow)|early EOF|remote end hung up|HTTP (429|50[0234])|returned error: (429|50[0234])|SSL connection timeout|unexpected disconnect",
        RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))

    ''' <summary>
    ''' The Git executable resolved by the installation check.
    ''' </summary>
    Private gitPath As String

    ''' <summary>
    ''' The optional fully qualified Git executable path supplied by the user.
    ''' </summary>
    Private ReadOnly configuredPath As String

    ''' <summary>
    ''' The selected working-copy clone mode.
    ''' </summary>
    Private ReadOnly mode As CloneMode

    ''' <summary>
    ''' The requested history depth for shallow clones.
    ''' </summary>
    Private ReadOnly depth As Integer

    ''' <summary>
    ''' Initializes a new instance of the <see cref="GitClient"/> class.
    ''' </summary>
    ''' <param name="mode">
    ''' The selected clone mode.
    ''' </param>
    ''' <param name="depth">
    ''' The requested shallow clone depth.
    ''' </param>
    ''' <param name="executable">
    ''' An optional fully qualified path to the Git executable.
    ''' </param>
    '''
    ''' <exception cref="ArgumentOutOfRangeException">
    ''' The clone mode is unsupported or the shallow depth is less than one.
    ''' </exception>
    Public Sub New(Optional mode As CloneMode = CloneMode.Full, Optional depth As Integer = 1,
                   Optional executable As String = Nothing)
        If Not [Enum].IsDefined(GetType(CloneMode), mode) Then Throw New ArgumentOutOfRangeException(NameOf(mode))
#If NETCOREAPP Then
        ArgumentOutOfRangeException.ThrowIfLessThan(depth, 1)
#Else
        If depth < 1 Then Throw New ArgumentOutOfRangeException(NameOf(depth))
#End If
        Me.mode = mode
        Me.depth = depth
        Me.configuredPath = If(executable, String.Empty)
    End Sub

    ''' <summary>
    ''' Returns only the allowlisted Git arguments associated with the selected clone mode.
    ''' </summary>
    ''' <param name="mode">
    ''' The selected clone mode.
    ''' </param>
    ''' <param name="depth">
    ''' The requested shallow clone depth.
    ''' </param>
    ''' <returns>
    ''' The allowlisted argument fragment, including its trailing separator when nonempty.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentOutOfRangeException">
    ''' The mode is unsupported or the shallow depth is less than one.
    ''' </exception>
    Friend Shared Function ModeArguments(mode As CloneMode, depth As Integer) As String
        Select Case mode
            Case CloneMode.Full : Return String.Empty
            Case CloneMode.Shallow
#If NETCOREAPP Then
                ArgumentOutOfRangeException.ThrowIfLessThan(depth, 1)
#Else
                If depth < 1 Then Throw New ArgumentOutOfRangeException(NameOf(depth))
#End If
                Return FormattableString.Invariant($"--depth {depth} ")
            Case CloneMode.Partial : Return "--filter=blob:none "
            Case Else : Throw New ArgumentOutOfRangeException(NameOf(mode))
        End Select
    End Function

    ''' <summary>
    ''' Locates or validates Git and checks that the executable reports a valid version.
    ''' </summary>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing Git executable verification.
    ''' </returns>
    '''
    ''' <exception cref="FileNotFoundException">
    ''' The configured executable or an automatically discovered Git installation is unavailable.
    ''' </exception>
    ''' <exception cref="ArgumentException">
    ''' The configured executable path is not fully qualified.
    ''' </exception>
    ''' <exception cref="InvalidOperationException">
    ''' Git does not report a valid version.
    ''' </exception>
    Public Async Function CheckAsync(cancellation As CancellationToken) As Task Implements IGitClient.CheckAsync
        cancellation.ThrowIfCancellationRequested()
        If Me.configuredPath.Length = 0 Then
            Me.gitPath = FindGit()
        Else
            If Not Path.IsPathRooted(Me.configuredPath) OrElse Not File.Exists(Me.configuredPath) OrElse
               Not String.Equals(Path.GetFileName(Me.configuredPath), If(Path.DirectorySeparatorChar = "\"c, "git.exe", "git"), StringComparison.OrdinalIgnoreCase) Then
                Throw New FileNotFoundException("Choose a valid absolute path to the Git executable.")
            End If
            Dim absolutePath As String = Path.GetFullPath(Me.configuredPath)
            If Not String.Equals(Me.configuredPath, absolutePath, StringComparison.OrdinalIgnoreCase) Then Throw New ArgumentException("Choose a fully qualified Git executable path.", NameOf(Me.configuredPath))
            Me.gitPath = absolutePath
        End If
        Dim result As CommandResult = Await Me.RunAsync("--version", Sub(transfer As GitTransfer) Return, cancellation).ConfigureAwait(False)
        If result.ExitCode <> 0 OrElse Not Array.Exists(result.Output, Function(line As String) line.StartsWith("git version ", StringComparison.OrdinalIgnoreCase)) Then
            Throw New InvalidOperationException("Git could not be started correctly. Verify your Git for Windows installation.")
        End If
    End Function

    ''' <summary>
    ''' Clones the requested repository into the supplied staging directory using the configured mode.
    ''' </summary>
    ''' <param name="repositoryUri">
    ''' The expected repository URI.
    ''' </param>
    ''' <param name="target">
    ''' The local staging or working-copy directory, as appropriate.
    ''' </param>
    ''' <param name="report">
    ''' The callback that receives progress or diagnostic updates.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing completion of the clone operation.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' The repository URI, target path or progress callback is <see langword="Nothing"/>.
    ''' </exception>
    ''' <exception cref="InvalidOperationException">
    ''' Git has not been validated successfully.
    ''' </exception>
    ''' <exception cref="GitCommandException">
    ''' Git returns a nonzero exit code.
    ''' </exception>
    Public Async Function CloneAsync(repositoryUri As Uri, target As String, report As Action(Of GitTransfer), cancellation As CancellationToken) As Task Implements IGitClient.CloneAsync
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(repositoryUri)
        ArgumentNullException.ThrowIfNull(target)
        ArgumentNullException.ThrowIfNull(report)
#Else
        If repositoryUri Is Nothing Then Throw New ArgumentNullException(NameOf(repositoryUri))
        If target Is Nothing Then Throw New ArgumentNullException(NameOf(target))
        If report Is Nothing Then Throw New ArgumentNullException(NameOf(report))
#End If
        If Me.gitPath Is Nothing Then Throw New InvalidOperationException("Verify Git before cloning a repository.")

        Dim arguments As String = $"-c color.ui=false -c http.lowSpeedLimit=1 -c http.lowSpeedTime=60 clone --progress {ModeArguments(Me.mode, Me.depth)}-- {QuoteArgument(repositoryUri.AbsoluteUri)} {QuoteArgument(target)}"
        Dim result As CommandResult = Await Me.RunAsync(arguments, report, cancellation).ConfigureAwait(False)
        If result.ExitCode <> 0 Then
            Dim details As String = If(result.Output.Length = 0, "Git returned no details.", String.Join(" "c, result.Output))
            Throw New GitCommandException($"Git exit {result.ExitCode}: {details}", StalledNetwork.IsMatch(details))
        End If
    End Function

    ''' <summary>
    ''' Fetches or fast-forwards an existing working copy after verifying its identity and applicable preconditions.
    ''' </summary>
    ''' <param name="repositoryUri">
    ''' The expected repository URI.
    ''' </param>
    ''' <param name="target">
    ''' The local staging or working-copy directory, as appropriate.
    ''' </param>
    ''' <param name="policy">
    ''' The explicitly requested existing-repository policy.
    ''' </param>
    ''' <param name="report">
    ''' The callback that receives progress or diagnostic updates.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing the requested update operation.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' A required URI, target or progress callback is Nothing.
    ''' </exception>
    ''' <exception cref="ArgumentOutOfRangeException">
    ''' The requested update policy is unsupported.
    ''' </exception>
    ''' <exception cref="InvalidOperationException">
    ''' Git has not been verified.
    ''' </exception>
    ''' <exception cref="IOException">
    ''' The repository identity, state or command result cannot be verified safely.
    ''' </exception>
    Public Async Function UpdateAsync(repositoryUri As Uri, target As String, policy As ExistingRepositoryPolicy,
                                      report As Action(Of GitTransfer), cancellation As CancellationToken) As Task Implements IExistingRepositoryGitClient.UpdateAsync
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(repositoryUri)
        ArgumentNullException.ThrowIfNull(target)
        ArgumentNullException.ThrowIfNull(report)
#Else
        If repositoryUri Is Nothing Then Throw New ArgumentNullException(NameOf(repositoryUri))
        If target Is Nothing Then Throw New ArgumentNullException(NameOf(target))
        If report Is Nothing Then Throw New ArgumentNullException(NameOf(report))
#End If
        If Me.gitPath Is Nothing Then Throw New InvalidOperationException("Verify Git before updating a repository.")
        If policy <> ExistingRepositoryPolicy.Fetch AndAlso policy <> ExistingRepositoryPolicy.FastForward Then Throw New ArgumentOutOfRangeException(NameOf(policy))
        Dim metadata As String = Path.Combine(target, ".git")
        If Not Directory.Exists(metadata) OrElse (File.GetAttributes(target) And FileAttributes.ReparsePoint) <> 0 OrElse
            (File.GetAttributes(metadata) And FileAttributes.ReparsePoint) <> 0 Then Throw New IOException("Not an ordinary Git working copy.")
        Dim prefix As String = $"-C {QuoteArgument(target)} -c color.ui=false -c http.lowSpeedLimit=1 -c http.lowSpeedTime=60 "
        Dim root As String = Await Me.ReadSingleAsync($"{prefix}rev-parse --show-toplevel", cancellation).ConfigureAwait(False)
        If Not String.Equals(Path.GetFullPath(root), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase) Then Throw New IOException("Unexpected Git working tree root.")
        Dim gitDirectory As String = Await Me.ReadSingleAsync($"{prefix}rev-parse --absolute-git-dir", cancellation).ConfigureAwait(False)
        If Not String.Equals(Path.GetFullPath(gitDirectory), Path.GetFullPath(metadata), StringComparison.OrdinalIgnoreCase) Then Throw New IOException("Unexpected Git metadata directory.")
        Dim remote As String = Await Me.ReadSingleAsync($"{prefix}remote get-url origin", cancellation).ConfigureAwait(False)
        If Not String.Equals(remote, repositoryUri.AbsoluteUri, StringComparison.OrdinalIgnoreCase) AndAlso
           Not String.Equals($"{remote.TrimEnd("/"c)}.git", repositoryUri.AbsoluteUri, StringComparison.OrdinalIgnoreCase) Then
            Throw New IOException("The origin URL does not match the selected public repository.")
        End If
        If policy = ExistingRepositoryPolicy.Fetch Then
            Await Me.CheckedCommandAsync($"{prefix}fetch --progress --no-recurse-submodules --no-tags --no-prune --refmap= origin +refs/heads/*:refs/remotes/origin/*", report, cancellation).ConfigureAwait(False)
            Return
        End If
        Dim branch As String = Await Me.ReadSingleAsync($"{prefix}symbolic-ref --quiet --short HEAD", cancellation).ConfigureAwait(False)
        Dim upstream As String = Await Me.ReadSingleAsync($"{prefix}rev-parse --symbolic-full-name @{{upstream}}", cancellation).ConfigureAwait(False)
        If Not String.Equals(upstream, $"refs/remotes/origin/{branch}", StringComparison.Ordinal) Then Throw New IOException("The current branch must track the corresponding origin branch.")
        EnsureNoOperation(metadata)
        Await Me.EnsureCleanAsync(prefix, cancellation).ConfigureAwait(False)
        Dim refspec As String = $"+refs/heads/{branch}:{upstream}"
        Await Me.CheckedCommandAsync($"{prefix}fetch --progress --no-recurse-submodules --no-tags --no-prune --refmap= origin {QuoteArgument(refspec)}", report, cancellation).ConfigureAwait(False)
        Await Me.EnsureCleanAsync(prefix, cancellation).ConfigureAwait(False)
        EnsureNoOperation(metadata)
        Dim currentBranch As String = Await Me.ReadSingleAsync($"{prefix}symbolic-ref --quiet --short HEAD", cancellation).ConfigureAwait(False)
        Dim currentUpstream As String = Await Me.ReadSingleAsync($"{prefix}rev-parse --symbolic-full-name @{{upstream}}", cancellation).ConfigureAwait(False)
        If Not String.Equals(currentBranch, branch, StringComparison.Ordinal) OrElse Not String.Equals(currentUpstream, upstream, StringComparison.Ordinal) Then Throw New IOException("The checked-out branch or upstream changed during the fetch.")
        ' A nonzero ancestor check rejects divergence and local-only commits.
        Await Me.CheckedCommandAsync($"{prefix}merge-base --is-ancestor HEAD {QuoteArgument(upstream)}", Sub(transfer As GitTransfer) Return, cancellation).ConfigureAwait(False)
        Await Me.CheckedCommandAsync($"{prefix}-c merge.autostash=false -c submodule.recurse=false merge --ff-only --no-edit --no-overwrite-ignore {QuoteArgument(upstream)}", report, cancellation).ConfigureAwait(False)
    End Function

    ''' <summary>
    ''' Rejects working copies with an in-progress Git operation or index lock.
    ''' </summary>
    ''' <param name="metadata">
    ''' The validated Git metadata directory.
    ''' </param>
    '''
    ''' <exception cref="IOException">
    ''' A conflicting Git operation or index lock exists.
    ''' </exception>
    Private Shared Sub EnsureNoOperation(metadata As String)
        For Each name As String In {"MERGE_HEAD", "CHERRY_PICK_HEAD", "REVERT_HEAD", "rebase-merge", "rebase-apply", "sequencer", "BISECT_LOG", "index.lock"}
            Dim operationPath As String = Path.Combine(metadata, name)
            If File.Exists(operationPath) OrElse Directory.Exists(operationPath) Then Throw New IOException("A Git operation is already in progress.")
        Next
    End Sub

    ''' <summary>
    ''' Checks that the working copy has no reported tracked, untracked or submodule changes.
    ''' </summary>
    ''' <param name="prefix">
    ''' The Git command prefix identifying the existing working tree.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing working-copy validation.
    ''' </returns>
    '''
    ''' <exception cref="IOException">
    ''' The working copy is dirty or cannot be verified.
    ''' </exception>
    Private Async Function EnsureCleanAsync(prefix As String, cancellation As CancellationToken) As Task
        Dim result As CommandResult = Await Me.RunAsync($"{prefix}status --porcelain --untracked-files=all --ignore-submodules=none", Sub(transfer As GitTransfer) Return, cancellation).ConfigureAwait(False)
        If result.ExitCode <> 0 OrElse result.Output.Length <> 0 Then Throw New IOException("The working copy is not clean. Commit or stash local changes first.")
    End Function

    ''' <summary>
    ''' Runs a Git verification command and returns its single unambiguous output line.
    ''' </summary>
    ''' <param name="arguments">
    ''' The safely quoted arguments supplied to Git.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task whose result is the single verification output line.
    ''' </returns>
    '''
    ''' <exception cref="IOException">
    ''' The verification command did not produce exactly one successful output line.
    ''' </exception>
    Private Async Function ReadSingleAsync(arguments As String, cancellation As CancellationToken) As Task(Of String)
        Dim result As CommandResult = Await Me.RunAsync(arguments, Sub(transfer As GitTransfer) Return, cancellation).ConfigureAwait(False)
        If result.ExitCode <> 0 OrElse result.Output.Length <> 1 Then Throw New IOException("Could not verify the local repository configuration.")
        Return result.Output(0)
    End Function

    ''' <summary>
    ''' Runs a Git command and reports nonzero exit codes as nonretryable command failures.
    ''' </summary>
    ''' <param name="arguments">
    ''' The safely quoted arguments supplied to Git.
    ''' </param>
    ''' <param name="report">
    ''' The callback that receives progress or diagnostic updates.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing successful command completion.
    ''' </returns>
    '''
    ''' <exception cref="GitCommandException">
    ''' Git returned a nonzero exit code.
    ''' </exception>
    Private Async Function CheckedCommandAsync(arguments As String, report As Action(Of GitTransfer), cancellation As CancellationToken) As Task
        Dim result As CommandResult = Await Me.RunAsync(arguments, report, cancellation).ConfigureAwait(False)
        If result.ExitCode <> 0 Then Throw New GitCommandException($"Git exit {result.ExitCode}: {String.Join(" "c, result.Output)}", False)
    End Function

    ''' <summary>
    ''' Starts Git with redirected streams and sanitized repository-selection environment variables, then awaits completion or cancellation.
    ''' </summary>
    ''' <param name="arguments">
    ''' The safely quoted arguments supplied to Git.
    ''' </param>
    ''' <param name="report">
    ''' The callback that receives progress or diagnostic updates.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing completion of the operation and its result.
    ''' </returns>
    '''
    ''' <exception cref="InvalidOperationException">
    ''' The Git process cannot be started.
    ''' </exception>
    ''' <exception cref="IOException">
    ''' Launching the Git executable fails with a native Win32 error.
    ''' </exception>
    Private Async Function RunAsync(arguments As String, report As Action(Of GitTransfer), cancellation As CancellationToken) As Task(Of CommandResult)
        cancellation.ThrowIfCancellationRequested()
        Dim start As New ProcessStartInfo(Me.gitPath, arguments) With {
            .UseShellExecute = False, .RedirectStandardOutput = True, .RedirectStandardError = True,
            .RedirectStandardInput = True, .CreateNoWindow = True
        }
        start.EnvironmentVariables("GIT_TERMINAL_PROMPT") = "0"
        start.EnvironmentVariables("GCM_INTERACTIVE") = "never"
        start.EnvironmentVariables("LANG") = "C"
        start.EnvironmentVariables("LC_ALL") = "C"
        start.EnvironmentVariables.Remove("GITHUB_TOKEN")
        For Each name As String In {"GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_COMMON_DIR", "GIT_OBJECT_DIRECTORY", "GIT_ALTERNATE_OBJECT_DIRECTORIES", "GIT_NAMESPACE", "GIT_PREFIX"}
            start.EnvironmentVariables.Remove(name)
        Next

        Using process As New Process With {.StartInfo = start, .EnableRaisingEvents = True}
            Dim exited As New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            AddHandler process.Exited, Sub(sender As Object, args As EventArgs) exited.TrySetResult(True)
            Try
                If Not process.Start() Then Throw New InvalidOperationException("Git could not be started.")
            Catch ex As Win32Exception
                Throw New IOException($"Could not launch Git at '{Me.gitPath}': {ex.Message}", ex)
            End Try
            Dim job As SafeFileHandle = Nothing
#If NETFRAMEWORK Then
            job = WindowsProcessJob.TryAttach(process)
#End If
            Using job
                Return Await ReadProcessAsync(process, exited, report, job, cancellation).ConfigureAwait(False)
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Drains both redirected streams, observes process completion, and terminates the owned process on cancellation.
    ''' </summary>
    ''' <param name="process">
    ''' The running Git process with redirected standard streams.
    ''' </param>
    ''' <param name="exited">
    ''' The completion source signaled when the process exits.
    ''' </param>
    ''' <param name="report">
    ''' The callback receiving parsed Git transfer updates.
    ''' </param>
    ''' <param name="job">
    ''' The optional owned Windows job handle used to terminate descendants.
    ''' </param>
    ''' <param name="cancellation">
    ''' The token that requests termination of the owned process.
    ''' </param>
    ''' <returns>
    ''' A task whose result contains the exit code and combined diagnostic output.
    ''' </returns>
    '''
    ''' <exception cref="OperationCanceledException">
    ''' Cancellation is requested before the operation finishes.
    ''' </exception>
    Private Shared Async Function ReadProcessAsync(process As Process, exited As TaskCompletionSource(Of Boolean),
                                                   report As Action(Of GitTransfer), job As SafeFileHandle,
                                                   cancellation As CancellationToken) As Task(Of CommandResult)
        process.StandardInput.Close()
        If process.HasExited Then exited.TrySetResult(True)
        Dim output As Task(Of String()) = ReadOutputAsync(process.StandardOutput, Sub(transfer As GitTransfer) Return)
        Dim errors As Task(Of String()) = ReadOutputAsync(process.StandardError, report)
        Dim finished As Task = Task.WhenAll(exited.Task, output, errors)
        Dim canceled As New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)

        Using registration As CancellationTokenRegistration = cancellation.Register(Sub() canceled.TrySetResult(True))
            If Await Task.WhenAny(finished, canceled.Task).ConfigureAwait(False) Is canceled.Task Then
                If job IsNot Nothing Then job.Dispose()
                If job Is Nothing OrElse Not process.WaitForExit(1500) Then StopProcess(process)
                Try
                    Await finished.ConfigureAwait(False)
                Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is ObjectDisposedException
                    cancellation.ThrowIfCancellationRequested()
                End Try
                cancellation.ThrowIfCancellationRequested()
            End If
        End Using

        Await finished.ConfigureAwait(False)
        cancellation.ThrowIfCancellationRequested()
        Return New CommandResult(process.ExitCode, output.GetAwaiter().GetResult().Concat(errors.GetAwaiter().GetResult()).ToArray())
    End Function

    ''' <summary>
    ''' Reads a redirected Git stream, reports throttled progress samples, and retains a bounded tail of diagnostic lines.
    ''' </summary>
    ''' <param name="reader">
    ''' The redirected stream reader to drain until end of stream.
    ''' </param>
    ''' <param name="report">
    ''' The callback receiving recognized progress samples.
    ''' </param>
    ''' <returns>
    ''' A task whose result contains the retained non-progress output lines.
    ''' </returns>
    Private Shared Async Function ReadOutputAsync(reader As StreamReader, report As Action(Of GitTransfer)) As Task(Of String())
        Dim tail As New Queue(Of String)()
        Dim last As GitTransfer = Nothing
        Dim timer As Stopwatch = Stopwatch.StartNew()

        While True
            Dim line As String = Await reader.ReadLineAsync().ConfigureAwait(False)
            If line Is Nothing Then Exit While
            Dim transfer As GitTransfer = GitProgressParser.Parse(line)
            If transfer IsNot Nothing Then
                If GitProgressParser.ShouldReport(last, transfer, timer.ElapsedMilliseconds) Then
                    report(transfer)
                    last = transfer
                    timer.Restart()
                End If
            ElseIf Not String.IsNullOrWhiteSpace(line) Then
                tail.Enqueue(If(line.Length > 400, line.Substring(0, 400), line))
                If tail.Count > 8 Then tail.Dequeue()
            End If
        End While
        Return tail.ToArray()
    End Function

    ''' <summary>
    ''' Terminates the owned Git process and, where supported, its descendant processes, then waits for exit.
    ''' </summary>
    ''' <param name="process">
    ''' The owned Git process to terminate.
    ''' </param>
    '''
    ''' <exception cref="IOException">
    ''' The process does not exit within the final termination wait.
    ''' </exception>
    Private Shared Sub StopProcess(process As Process)
        If process.HasExited Then Return
#If NETFRAMEWORK Then
        Dim command As New ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "taskkill.exe"),
            FormattableString.Invariant($"/PID {process.Id} /T /F")) With {.UseShellExecute = False, .CreateNoWindow = True}
        Try
            Using killer As Process = Process.Start(command)
                If Not killer.WaitForExit(5000) Then
                    killer.Kill()
                End If
            End Using
        Catch ex As Win32Exception
            If Not process.HasExited Then process.Kill()
        Catch ex As InvalidOperationException When process.HasExited
            Return
        End Try
        If Not process.WaitForExit(1500) Then process.Kill()
#Else
        process.Kill(entireProcessTree:=True)
#End If
        If Not process.WaitForExit(5000) Then Throw New IOException("Git did not exit after it was asked to stop.")
    End Sub

    ''' <summary>
    ''' Locates Git in absolute PATH entries or known installation directories.
    ''' </summary>
    ''' <returns>
    ''' The absolute path of the first matching Git executable.
    ''' </returns>
    '''
    ''' <exception cref="FileNotFoundException">
    ''' No Git executable is found in the supported search locations.
    ''' </exception>
    Private Shared Function FindGit() As String
        Dim windows As Boolean = Path.DirectorySeparatorChar = ChrW(92)
        Dim executable As String = If(windows, "git.exe", "git")
        Dim entries As New List(Of String)(If(Environment.GetEnvironmentVariable("PATH"), String.Empty).Split(Path.PathSeparator))
        If windows Then
            For Each folder As Environment.SpecialFolder In {Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.LocalApplicationData}
                Dim root As String = Environment.GetFolderPath(folder)
                If root.Length > 0 Then
                    entries.Add(If(folder = Environment.SpecialFolder.LocalApplicationData, Path.Combine(root, "Programs", "Git", "cmd"), Path.Combine(root, "Git", "cmd")))
                End If
            Next
        End If
        For Each entry As String In entries
            Dim directory As String = entry.Trim().Trim(""""c)
            If directory.IndexOfAny(Path.GetInvalidPathChars()) >= 0 OrElse Not Path.IsPathRooted(directory) Then Continue For
            Dim candidate As String = Path.Combine(directory, executable)
            If File.Exists(candidate) Then Return candidate
        Next
        Throw New FileNotFoundException("Git was not found. Install Git for Windows or add its cmd folder to PATH, then restart the app.")
    End Function

    ''' <summary>
    ''' Quotes a command-line argument, escaping quotes and backslashes according to Windows argument parsing rules.
    ''' </summary>
    ''' <param name="value">
    ''' The non-null argument to escape and quote.
    ''' </param>
    ''' <returns>
    ''' The escaped argument enclosed in double quotes.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' The argument is <see langword="Nothing"/>.
    ''' </exception>
    Friend Shared Function QuoteArgument(value As String) As String
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(value)
#Else
        If value Is Nothing Then Throw New ArgumentNullException(NameOf(value))
#End If
        Dim result As New StringBuilder()
        Dim backslash As Char = ChrW(92)
        result.Append(""""c)
        Dim slashes As Integer = 0
        For Each character As Char In value
            If character = backslash Then
                slashes += 1
            Else
                result.Append(backslash, If(character = """"c, (slashes * 2) + 1, slashes))
                result.Append(character)
                slashes = 0
            End If
        Next
        result.Append(backslash, slashes * 2).Append(""""c)
        Return result.ToString()
    End Function

    ''' <summary>
    ''' Contains the exit code and retained output from a completed Git command.
    ''' </summary>
    Private NotInheritable Class CommandResult

        ''' <summary>
        ''' The exit code returned by the Git process.
        ''' </summary>
        Public ReadOnly ExitCode As Integer

        ''' <summary>
        ''' The retained non-progress lines from standard output and standard error.
        ''' </summary>
        Public ReadOnly Output As String()

        ''' <summary>
        ''' Initializes a new instance of the <see cref="CommandResult"/> class.
        ''' </summary>
        ''' <param name="exitCode">
        ''' The exit code of the completed process.
        ''' </param>
        ''' <param name="output">
        ''' The retained diagnostic output lines.
        ''' </param>
        Public Sub New(exitCode As Integer, output As String())
            Me.ExitCode = exitCode
            Me.Output = output
        End Sub
    End Class

End Class
