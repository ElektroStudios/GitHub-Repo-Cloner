Option Strict On
Option Explicit On
Option Infer Off

Imports System.ComponentModel
Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>Coordinates discovery, staged clones, retries, and the cooldown between repositories.</summary>
Public NotInheritable Class CloneBatch

    Private Shared ReadOnly RepositoryPattern As New Regex("\A[A-Za-z0-9_.-]{1,100}\z", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))
    Private Shared ReadOnly WindowsDevice As New Regex("\A(?:CON|PRN|AUX|NUL|COM[0-9]|LPT[0-9])(?:\.|\z)", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))

    ''' <summary>
    ''' The individual terminal outcomes of the current or most recently completed batch.
    ''' </summary>
    Private ReadOnly outcomes As New List(Of RepositoryResult)()

    ''' <summary>
    ''' Returns a detached read-only snapshot of terminal outcomes after batch completion or cancellation.
    ''' </summary>
    ''' <returns>
    ''' A detached read-only snapshot of terminal repository results.
    ''' </returns>
    Public Function GetResults() As IReadOnlyList(Of RepositoryResult)
        Return New List(Of RepositoryResult)(Me.outcomes).AsReadOnly()
    End Function

    Private ReadOnly catalog As IRepositoryCatalog
    Private ReadOnly git As IGitClient
    Private ReadOnly pause As Func(Of TimeSpan, CancellationToken, Task)

    Public Sub New(catalog As IRepositoryCatalog, git As IGitClient)
        Me.New(catalog, git, AddressOf Task.Delay)
    End Sub

    Friend Sub New(catalog As IRepositoryCatalog, git As IGitClient, pause As Func(Of TimeSpan, CancellationToken, Task))
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(catalog)
        ArgumentNullException.ThrowIfNull(git)
        ArgumentNullException.ThrowIfNull(pause)
#Else
        If catalog Is Nothing Then Throw New ArgumentNullException(NameOf(catalog))
        If git Is Nothing Then Throw New ArgumentNullException(NameOf(git))
        If pause Is Nothing Then Throw New ArgumentNullException(NameOf(pause))
#End If
        Me.catalog = catalog
        Me.git = git
        Me.pause = pause
    End Sub

    ''' <summary>
    ''' Coordinates sequential discovery or selection, cloning and optional verified existing-repository operations.
    ''' </summary>
    ''' <param name="options">
    ''' The validated batch options.
    ''' </param>
    ''' <param name="progress">
    ''' The recipient of batch progress snapshots.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing completion of the operation and its result.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException"></exception>
    Public Async Function RunAsync(options As CloneOptions, progress As IProgress(Of BatchUpdate), cancellation As CancellationToken) As Task(Of BatchUpdate)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(options)
        ArgumentNullException.ThrowIfNull(progress)
#Else
        If options Is Nothing Then Throw New ArgumentNullException(NameOf(options))
        If progress Is Nothing Then Throw New ArgumentNullException(NameOf(progress))
#End If
        cancellation.ThrowIfCancellationRequested()

        Me.outcomes.Clear()
        Dim state As New BatchState(progress)
        state.Publish("Checking Git…")
        Await Me.git.CheckAsync(cancellation).ConfigureAwait(False)
        Await Task.Run(Sub() Directory.CreateDirectory(options.DirectoryPath), cancellation).ConfigureAwait(False)
        Dim repositories As IReadOnlyList(Of Repository) =
            Await Me.catalog.GetRepositoriesAsync(options.Owner, Sub(message As String) state.Publish(message), cancellation).ConfigureAwait(False)
        cancellation.ThrowIfCancellationRequested()

        Dim names As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim selected As New List(Of Repository)()
        For Each repository As Repository In repositories
            If (options.IncludeForks OrElse Not repository.IsFork) AndAlso (options.IncludeArchived OrElse Not repository.IsArchived) AndAlso names.Add(repository.Name) Then selected.Add(repository)
        Next
        state.Total = selected.Count
        state.Publish(If(state.Total = 0, "No matching public repositories found.", $"Found {state.Total} matching public repositories."))

        For Each repository As Repository In selected
            cancellation.ThrowIfCancellationRequested()
            state.Current = repository.Name
            Dim clonedBefore As Integer = state.Cloned
            Dim updatedBefore As Integer = state.Updated
            Dim skippedBefore As Integer = state.Skipped
            If Not IsSafeName(repository.Name) Then
                state.Failed += 1
                state.Publish($"Skipped unsafe Windows repository name: {repository.Name}.", BatchMessageKind.Failure)
            Else
                Await Me.CloneOneAsync(options, repository, state, cancellation).ConfigureAwait(False)
            End If

            Dim outcome As RepositoryOutcome = If(state.Cloned > clonedBefore, RepositoryOutcome.Cloned,
                If(state.Updated > updatedBefore, RepositoryOutcome.Updated,
                If(state.Skipped > skippedBefore, RepositoryOutcome.Skipped, RepositoryOutcome.Failed)))
            Me.outcomes.Add(New RepositoryResult(repository, outcome, state.LastMessage))
            state.Current = Nothing
        Next

        cancellation.ThrowIfCancellationRequested()
        Return state.Publish(If(state.Failed = 0, "Batch finished.", "Batch finished with errors."),
                             If(state.Failed = 0, BatchMessageKind.Success, BatchMessageKind.Warning))
    End Function

    ''' <summary>
    ''' Determines whether a repository name can be used as a single safe Windows destination component.
    ''' </summary>
    ''' <param name="name">
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    ''' <returns>
    ''' True if the name is safe for a single Windows directory component; otherwise, False.
    ''' </returns>
    Public Shared Function IsSafeRepositoryName(name As String) As Boolean
        Return IsSafeName(name)
    End Function

    Friend Shared Function IsSafeName(name As String) As Boolean
#If NETCOREAPP Then
        Return name IsNot Nothing AndAlso RepositoryPattern.IsMatch(name) AndAlso Not name.EndsWith("."c) AndAlso
               Not WindowsDevice.IsMatch(name) AndAlso Not String.Equals(name, ".git", StringComparison.OrdinalIgnoreCase)
#Else
        Return name IsNot Nothing AndAlso RepositoryPattern.IsMatch(name) AndAlso Not name.EndsWith(".", StringComparison.Ordinal) AndAlso
               Not WindowsDevice.IsMatch(name) AndAlso Not String.Equals(name, ".git", StringComparison.OrdinalIgnoreCase)
#End If
    End Function

    ''' <summary>
    ''' Clones one eligible repository into owned staging or applies the explicit existing-destination policy.
    ''' </summary>
    ''' <param name="options">
    ''' The validated batch options.
    ''' </param>
    ''' <param name="repository">
    ''' The repository associated with the result.
    ''' </param>
    ''' <param name="state">
    ''' The mutable state owned by the current sequential batch.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing completion of the repository operation.
    ''' </returns>
    '''
    ''' <exception cref="IOException"></exception>
    Private Async Function CloneOneAsync(options As CloneOptions, repository As Repository, state As BatchState, cancellation As CancellationToken) As Task
        Dim destination As String = Path.Combine(options.DirectoryPath, repository.Name)
        Dim uri As New Uri($"https://github.com/{options.Owner}/{repository.Name}.git")
        If Exists(destination) Then
            If options.ExistingPolicy = ExistingRepositoryPolicy.Skip Then
                SkipExisting(destination, state)
            Else
                Await Me.UpdateExistingAsync(options, uri, destination, state, cancellation).ConfigureAwait(False)
            End If
            Return
        End If

        For attempt As Integer = 1 To 3
            cancellation.ThrowIfCancellationRequested()
            Dim staging As String = Path.Combine(options.DirectoryPath, $".cloner-{Guid.NewGuid():N}")
            Dim failure As Exception = Nothing
            Dim retry As Boolean = False
            Dim receivedSize As String = Nothing
            Try
                cancellation.ThrowIfCancellationRequested()
                Directory.CreateDirectory(staging)
                If attempt = 1 AndAlso state.CooldownPending Then
                    state.Publish($"Waiting {options.Delay.TotalSeconds:g} s before cloning {repository.Name}…")
                    Await Me.pause(options.Delay, cancellation).ConfigureAwait(False)
                    state.CooldownPending = False
                    cancellation.ThrowIfCancellationRequested()
                    If SkipExisting(destination, state) Then Return
                End If
                state.Publish($"Cloning {repository.Name} (attempt {attempt}/3)…")
                state.CooldownPending = options.Delay > TimeSpan.Zero
                Await Me.git.CloneAsync(uri, staging,
                    Sub(transfer As GitTransfer)
                        If transfer.Size.Length > 0 Then receivedSize = transfer.Size
                        state.Publish(Nothing, transfer:=transfer)
                    End Sub, cancellation).ConfigureAwait(False)
                cancellation.ThrowIfCancellationRequested()
                If Not Directory.Exists(Path.Combine(staging, ".git")) Then
                    Throw New IOException("Git reported success but did not produce a working copy.")
                End If

                Try
                    Directory.Move(staging, destination)
                Catch ex As IOException When Exists(destination)
                    state.Skipped += 1
                    state.Publish($"Destination appeared while cloning: {repository.Name}.", BatchMessageKind.Warning)
                    Return
                End Try

                state.Cloned += 1
                state.Publish(If(receivedSize Is Nothing, $"Cloned {repository.Name}.", $"Cloned {repository.Name} · received {receivedSize}."),
                              BatchMessageKind.Success)
                Return
            Catch ex As GitCommandException
                failure = ex
                retry = ex.IsTransient AndAlso attempt < 3
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                             TypeOf ex Is Win32Exception OrElse TypeOf ex Is NotSupportedException
                failure = ex
            Finally
                If Directory.Exists(staging) Then
                    Try
                        DeleteStaging(staging)
                    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                        state.Publish($"Could not remove temporary folder '{staging}': {ex.Message}", BatchMessageKind.Warning)
                    End Try
                End If
            End Try

            If Not retry Then
                state.Failed += 1
                state.Publish($"Could not clone {repository.Name}: {failure.Message}", BatchMessageKind.Failure)
                Return
            End If

            Dim delay As TimeSpan = TimeSpan.FromSeconds(Math.Pow(2, attempt))
            state.Publish($"{repository.Name}: {failure.Message} Retrying in {delay.TotalSeconds:g} s…", BatchMessageKind.Warning)
            Await Me.pause(delay, cancellation).ConfigureAwait(False)
        Next
    End Function

    ''' <summary>
    ''' Runs an explicitly requested update without taking ownership of the existing directory.
    ''' </summary>
    ''' <param name="options">
    ''' The validated batch options.
    ''' </param>
    ''' <param name="uri">
    ''' The uri value used by the operation.
    ''' </param>
    ''' <param name="destination">
    ''' The destination value used by the operation.
    ''' </param>
    ''' <param name="state">
    ''' The mutable state owned by the current sequential batch.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task representing completion of the existing-repository operation.
    ''' </returns>
    '''
    ''' <exception cref="InvalidOperationException"></exception>
    ''' <exception cref="IOException"></exception>
    Private Async Function UpdateExistingAsync(options As CloneOptions, uri As Uri, destination As String,
                                               state As BatchState, cancellation As CancellationToken) As Task
        Try
            Dim updater As IExistingRepositoryGitClient = TryCast(Me.git, IExistingRepositoryGitClient)
            If updater Is Nothing Then Throw New InvalidOperationException("The Git client does not support updates.")
            If Not Directory.Exists(destination) Then Throw New IOException("The destination is not a directory.")
            If state.CooldownPending Then
                Await Me.pause(options.Delay, cancellation).ConfigureAwait(False)
                state.CooldownPending = False
            End If
            state.Publish($"Updating {state.Current}…")
            state.CooldownPending = options.Delay > TimeSpan.Zero
            Await updater.UpdateAsync(uri, destination, options.ExistingPolicy,
                Sub(transfer As GitTransfer) state.Publish(Nothing, transfer:=transfer), cancellation).ConfigureAwait(False)
            state.Updated += 1
            state.Publish($"Updated {state.Current} ({options.ExistingPolicy}).", BatchMessageKind.Success)
        Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is Win32Exception
            state.Failed += 1
            state.Publish($"Could not update {state.Current}: {ex.Message}", BatchMessageKind.Failure)
        End Try
    End Function

    Private Shared Sub DeleteStaging(path As String)
        Dim pending As New Stack(Of DirectoryInfo)()
        Dim directories As New Stack(Of DirectoryInfo)()
        pending.Push(New DirectoryInfo(path))
        While pending.Count > 0
            Dim directory As DirectoryInfo = pending.Pop()
            If (directory.Attributes And FileAttributes.ReparsePoint) <> 0 Then
                directory.Delete()
                Continue While
            End If

            directories.Push(directory)
            For Each entry As FileSystemInfo In directory.EnumerateFileSystemInfos()
#If DEBUG Then
                Thread.CurrentThread.Join(0) ' Pumps pending messages to prevent ContextSwitchDeadlock during long-running file system enumerations.
#End If
                Dim child As DirectoryInfo = TryCast(entry, DirectoryInfo)
                If child IsNot Nothing Then
                    pending.Push(child)
                Else
                    Dim attributes As FileAttributes = entry.Attributes
                    If (attributes And (FileAttributes.ReadOnly Or FileAttributes.ReparsePoint)) = FileAttributes.ReadOnly Then
                        entry.Attributes = attributes And Not FileAttributes.ReadOnly
                    End If
                    entry.Delete()
                End If
            Next
        End While

        While directories.Count > 0
            directories.Pop().Delete()
        End While
    End Sub

    Private Shared Function SkipExisting(destination As String, state As BatchState) As Boolean
        If Not Exists(destination) Then Return False
        state.Skipped += 1
        state.Publish($"Already exists: {state.Current}.", BatchMessageKind.Warning)
        Return True
    End Function

    Private Shared Function Exists(path As String) As Boolean
        Return Directory.Exists(path) OrElse File.Exists(path)
    End Function

    Private NotInheritable Class BatchState
        Private ReadOnly progress As IProgress(Of BatchUpdate)
        Public CooldownPending As Boolean
        Public Total As Integer
        Public Cloned As Integer
        Public Skipped As Integer
        Public Failed As Integer

        ''' <summary>
        ''' The number of successful existing-repository operations.
        ''' </summary>
        Public Updated As Integer

        ''' <summary>
        ''' The last diagnostic published for the active repository.
        ''' </summary>
        Public LastMessage As String
        Public Current As String

        Public Sub New(progress As IProgress(Of BatchUpdate))
            Me.progress = progress
        End Sub

        ''' <summary>
        ''' Publishes a snapshot of the current batch counters and optional transfer details.
        ''' </summary>
        ''' <param name="message">
        ''' The diagnostic or status message.
        ''' </param>
        ''' <param name="kind">
        ''' The severity of the message.
        ''' </param>
        ''' <param name="transfer">
        ''' The current Git progress sample.
        ''' </param>
        ''' <returns>
        ''' The progress snapshot published to the recipient.
        ''' </returns>
        Public Function Publish(message As String, Optional kind As BatchMessageKind = BatchMessageKind.Information,
                                Optional transfer As GitTransfer = Nothing) As BatchUpdate
            If message IsNot Nothing Then Me.LastMessage = message
            Dim update As New BatchUpdate(Me.Total, Me.Cloned, Me.Skipped, Me.Failed, Me.Current, transfer, message, kind, Me.Updated)
            Me.progress.Report(update)
            Return update
        End Function
    End Class
End Class
