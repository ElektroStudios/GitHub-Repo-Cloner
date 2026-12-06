Option Strict On
Option Explicit On
Option Infer Off

Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports GitHub_Repo_Cloner.Core

Public NotInheritable Class BatchTests

#Region " Constructors "

    ''' <summary>
    ''' Initializes a new instance of the <see cref="BatchTests"/> class.
    ''' </summary>
    Public Sub New()
    End Sub

#End Region

    <Fact>
    Public Async Function CountsOutcomesAndPreservesExistingDestinations() As Task
        Using temp As New TemporaryFolder()
            Dim existing As String = Path.Combine(temp.Value, "Existing")
#If NETCOREAPP Then
            Await File.WriteAllTextAsync(existing, "keep").ConfigureAwait(False)
#Else
            File.WriteAllText(existing, "keep")
#End If
            Dim successPaths As New List(Of String)()
            Dim git As New FakeGit(
                Function(uri As Uri, staging As String, cancellation As CancellationToken) As Task
                    If uri.AbsolutePath.EndsWith("/Broken.git", StringComparison.Ordinal) Then
                        Dim partialFile As String = Path.Combine(staging, "partial.txt")
                        File.WriteAllText(partialFile, "partial")
                        File.SetAttributes(partialFile, File.GetAttributes(partialFile) Or FileAttributes.ReadOnly)
                        Throw New GitCommandException("permanent", False)
                    End If
                    successPaths.Add(uri.AbsolutePath)
                    Directory.CreateDirectory(Path.Combine(staging, ".git"))
                    Return Task.CompletedTask
                End Function)
            Dim waits As New List(Of TimeSpan)()
            Dim batch As CloneBatch = MakeBatch(git, waits, {"Existing", "Broken", "Healthy", "healthy", "CON", "../external"}, includeFork:=True)
            Dim progress As New Recorder()
            Dim result As BatchUpdate = Await batch.RunAsync(Options(temp, 3), progress, CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(5, result.Total)
            Assert.Equal(5, result.Processed)
            Assert.Equal(1, result.Cloned)
            Assert.Equal(1, result.Skipped)
            Assert.Equal(3, result.Failed)
#If NETCOREAPP Then
            Assert.Equal("keep", Await File.ReadAllTextAsync(existing).ConfigureAwait(False))
#Else
            Assert.Equal("keep", File.ReadAllText(existing))
#End If
            Assert.True(Directory.Exists(Path.Combine(temp.Value, "Healthy", ".git")))
            Assert.False(Directory.Exists(Path.Combine(temp.Value, "Broken")))
            Assert.Equal("/owner/Healthy.git", Assert.Single(successPaths))
            Assert.Single(waits)
            Assert.All(waits, Sub(wait As TimeSpan) Assert.Equal(TimeSpan.FromSeconds(3), wait))
            Assert.Empty(Directory.GetDirectories(temp.Value, ".cloner-*"))
        End Using
    End Function

    <Fact>
    Public Async Function RetriesTransientGitFailuresInFreshFolders() As Task
        Using temp As New TemporaryFolder()
            Dim seen As New List(Of String)()
            Dim git As New FakeGit(
                Function(uri As Uri, staging As String, cancellation As CancellationToken) As Task
                    Assert.Empty(Directory.GetFileSystemEntries(staging))
                    seen.Add(staging)
                    If seen.Count < 3 Then
                        File.WriteAllText(Path.Combine(staging, "partial"), "data")
                        Throw New GitCommandException("early EOF", True)
                    End If
                    Directory.CreateDirectory(Path.Combine(staging, ".git"))
                    Return Task.CompletedTask
                End Function)
            Dim waits As New List(Of TimeSpan)()
            Dim result As BatchUpdate = Await MakeBatch(git, waits, {"Repo"}).RunAsync(Options(temp), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(3, seen.Distinct().Count())
            Assert.Equal(1, result.Cloned)
            Assert.Collection(waits, Sub(wait As TimeSpan) Assert.Equal(TimeSpan.FromSeconds(2), wait),
                                      Sub(wait As TimeSpan) Assert.Equal(TimeSpan.FromSeconds(4), wait))
            Assert.Empty(Directory.GetDirectories(temp.Value, ".cloner-*"))
        End Using
    End Function

    <Fact>
    Public Async Function CancelingCloneKeepsEarlierReposAndCleansPartialClone() As Task
        Using temp As New TemporaryFolder(), cancellation As New CancellationTokenSource()
            Dim git As New FakeGit(
                Function(uri As Uri, staging As String, token As CancellationToken) As Task
                    Directory.CreateDirectory(Path.Combine(staging, ".git"))
                    If uri.AbsolutePath.EndsWith("/Second.git", StringComparison.Ordinal) Then
                        cancellation.Cancel()
                        Return Task.FromCanceled(token)
                    End If
                    Return Task.CompletedTask
                End Function)
            Dim batch As CloneBatch = MakeBatch(git, New List(Of TimeSpan)(), {"First", "Second", "Never"})
            Await Assert.ThrowsAnyAsync(Of OperationCanceledException)(
                Function() batch.RunAsync(Options(temp), New Recorder(), cancellation.Token)).ConfigureAwait(False)
            Assert.True(Directory.Exists(Path.Combine(temp.Value, "First", ".git")))
            Assert.False(Directory.Exists(Path.Combine(temp.Value, "Second")))
            Assert.False(Directory.Exists(Path.Combine(temp.Value, "Never")))
            Dim outcome As RepositoryResult = Assert.Single(batch.GetResults())
            Assert.Equal("First", outcome.Repository.Name)
            Assert.Equal(RepositoryOutcome.Cloned, outcome.Outcome)
            Assert.Empty(Directory.GetDirectories(temp.Value, ".cloner-*"))
        End Using
    End Function

    <Fact>
    Public Async Function NeverOverwritesDestinationCreatedMidDownload() As Task
        Using temp As New TemporaryFolder()
            Dim final As String = Path.Combine(temp.Value, "Repo")
            Dim git As New FakeGit(
                Function(uri As Uri, staging As String, token As CancellationToken) As Task
                    Directory.CreateDirectory(Path.Combine(staging, ".git"))
                    Directory.CreateDirectory(final)
                    File.WriteAllText(Path.Combine(final, "precious"), "keep")
                    Return Task.CompletedTask
                End Function)
            Dim batch As CloneBatch = MakeBatch(git, New List(Of TimeSpan)(), {"Repo"})
            Dim result As BatchUpdate = Await batch.RunAsync(Options(temp), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(1, result.Skipped)
#If NETCOREAPP Then
            Assert.Equal("keep", Await File.ReadAllTextAsync(Path.Combine(final, "precious")).ConfigureAwait(False))
#Else
            Assert.Equal("keep", File.ReadAllText(Path.Combine(final, "precious")))
#End If
            Assert.False(Directory.Exists(Path.Combine(final, ".git")))
            Assert.Empty(Directory.GetDirectories(temp.Value, ".cloner-*"))
        End Using
    End Function

    <Fact>
    Public Async Function GitSuccessWithoutWorkingCopyIsReportedAsFailure() As Task
        Using temp As New TemporaryFolder()
            Dim git As New FakeGit(Function(uri As Uri, staging As String, token As CancellationToken) Task.CompletedTask)
            Dim result As BatchUpdate = Await MakeBatch(git, New List(Of TimeSpan)(), {"Repo"}).RunAsync(Options(temp), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(1, result.Failed)
            Assert.Empty(Directory.GetFileSystemEntries(temp.Value))
        End Using
    End Function

    <Fact>
    Public Async Function AUserWithOnlyForksHasNoWork() As Task
        Using temp As New TemporaryFolder()
            Dim git As New FakeGit(
                Function(uri As Uri, staging As String, token As CancellationToken) As Task
                    Throw New InvalidOperationException("The fork must not be cloned.")
                End Function)
            Dim result As BatchUpdate = Await MakeBatch(git, New List(Of TimeSpan)(), Array.Empty(Of String)(), includeFork:=True).
                RunAsync(Options(temp), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(0, result.Total)
            Assert.Equal(0, result.Processed)
        End Using
    End Function

    <Fact>
    Public Async Function EnabledForkIsClonedAndCounted() As Task
        Using temp As New TemporaryFolder()
            Dim git As New FakeGit(Function(uri As Uri, staging As String, token As CancellationToken) As Task
                                       Directory.CreateDirectory(Path.Combine(staging, ".git"))
                                       Return Task.CompletedTask
                                   End Function)
            Dim batch As CloneBatch = MakeBatch(git, New List(Of TimeSpan)(), {"Original"}, includeFork:=True)
            Dim result As BatchUpdate = Await batch.RunAsync(New CloneOptions("owner", temp.Value, TimeSpan.Zero, True), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(2, result.Total)
            Assert.Equal(2, result.Cloned)
            Assert.True(Directory.Exists(Path.Combine(temp.Value, "Fork", ".git")))
        End Using
    End Function

    <Theory>
    <InlineData(0, 0)>
    <InlineData(1, 0)>
    <InlineData(2, 1)>
    Public Async Function ExistingFoldersNeverTriggerCooldown(downloads As Integer, expectedWaits As Integer) As Task
        Using temp As New TemporaryFolder()
            Dim waits As New List(Of TimeSpan)()
            Dim names As New List(Of String)()
            For index As Integer = 0 To downloads
                Dim existing As String = $"Existing-{index}"
                Directory.CreateDirectory(Path.Combine(temp.Value, existing))
                names.Add(existing)
                If index < downloads Then names.Add($"Download-{index}")
            Next
            Dim calls As Integer = 0
            Dim git As New FakeGit(Function(uri As Uri, staging As String, token As CancellationToken) As Task
                                       Assert.Equal($"/owner/Download-{calls}.git", uri.AbsolutePath)
                                       Assert.Equal(calls, waits.Count)
                                       calls += 1
                                       Directory.CreateDirectory(Path.Combine(staging, ".git"))
                                       Return Task.CompletedTask
                                   End Function)
            Dim batch As CloneBatch = MakeBatch(git, waits, names.ToArray())
            Dim result As BatchUpdate = Await batch.RunAsync(Options(temp, 2), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(expectedWaits, waits.Count)
            Assert.Equal(downloads + 1, result.Skipped)
            Assert.Equal(downloads, result.Cloned)
        End Using
    End Function

    <Fact>
    Public Async Function CancellationWaitsForGitAndRemovesStagingBeforeBatchFinishes() As Task
        Using temp As New TemporaryFolder(), stopping As New CancellationTokenSource()
            Dim started As New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            Dim release As New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
            Dim git As New FakeGit(Async Function(uri As Uri, stage As String, token As CancellationToken) As Task
#If NETCOREAPP Then
                                       Await File.WriteAllTextAsync(Path.Combine(stage, "partial"), "data").ConfigureAwait(False)
#Else
                                       File.WriteAllText(Path.Combine(stage, "partial"), "data")
#End If
                                       started.SetResult(True)
                                       Await release.Task.ConfigureAwait(False)
                                       token.ThrowIfCancellationRequested()
                                   End Function)
            Dim batch As CloneBatch = MakeBatch(git, New List(Of TimeSpan)(), {"Example"})
            Dim running As Task(Of BatchUpdate) = batch.RunAsync(Options(temp), New Recorder(), stopping.Token)
            Await started.Task.ConfigureAwait(False)
            stopping.Cancel()
            Try
                Assert.False(running.IsCompleted)
                Assert.Single(Directory.GetDirectories(temp.Value, ".cloner-*"))
            Finally
                release.TrySetResult(True)
            End Try
            Await Assert.ThrowsAnyAsync(Of OperationCanceledException)(Function() running).ConfigureAwait(False)
            Assert.Empty(Directory.GetFileSystemEntries(temp.Value))
        End Using
    End Function

    ''' <summary>
    ''' Excludes archived repositories without disturbing explicit fork filtering or terminal outcomes.
    ''' </summary>
    ''' <returns>
    ''' A task representing completion of the test or asynchronous operation.
    ''' </returns>
    <Fact>
    Public Async Function ArchiveFilteringAndSelectionRetainIndividualResults() As Task
        Using temp As New TemporaryFolder()
            Dim repositories As New List(Of Repository) From {New Repository("Active", False), New Repository("Archived", False, True), New Repository("Fork", True)}
            Dim catalog As New SelectedRepositoryCatalog(repositories)
            repositories.Clear()
            Dim git As New FakeGit(Function(uri As Uri, staging As String, token As CancellationToken) As Task
                                       Assert.Equal("/owner/Active.git", uri.AbsolutePath)
                                       Directory.CreateDirectory(Path.Combine(staging, ".git"))
                                       Return Task.CompletedTask
                                   End Function)
            Dim batch As New CloneBatch(catalog, git)
            Dim result As BatchUpdate = Await batch.RunAsync(New CloneOptions("owner", temp.Value, TimeSpan.Zero, False, False), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(1, result.Total)
            Assert.Equal(RepositoryOutcome.Cloned, Assert.Single(batch.GetResults()).Outcome)
            Assert.False(Directory.Exists(Path.Combine(temp.Value, "Archived")))
            Assert.False(Directory.Exists(Path.Combine(temp.Value, "Fork")))
        End Using
    End Function

    ''' <summary>
    ''' Verifies that an explicitly empty selection never expands to the entire account.
    ''' </summary>
    ''' <returns>
    ''' A task representing the asynchronous test operation.
    ''' </returns>
    <Fact>
    Public Async Function EmptyExplicitSelectionDoesNotCloneAnything() As Task
        Using temp As New TemporaryFolder()
            Dim git As New FakeGit(Function(uri As Uri, staging As String, token As CancellationToken) As Task
                                       Throw New InvalidOperationException("An empty selection must not clone any repository.")
                                   End Function)
            Dim catalog As New SelectedRepositoryCatalog(Array.Empty(Of Repository)())
            Dim batch As New CloneBatch(catalog, git)
            Dim result As BatchUpdate = Await batch.RunAsync(New CloneOptions("owner", temp.Value, TimeSpan.Zero, True, True), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(0, result.Total)
            Assert.Equal(0, result.Processed)
            Assert.Empty(batch.GetResults())
            Assert.Empty(Directory.GetFileSystemEntries(temp.Value))
        End Using
    End Function

    ''' <summary>
    ''' Verifies that explicit fork and archive selections remain eligible when both categories are included.
    ''' </summary>
    ''' <returns>
    ''' A task representing the asynchronous test operation.
    ''' </returns>
    <Fact>
    Public Async Function ExplicitSelectionClonesOnlyItsRepositories() As Task
        Using temp As New TemporaryFolder()
            Dim names As New List(Of String)()
            Dim catalog As New SelectedRepositoryCatalog({New Repository("ArchivedFork", True, True), New Repository("Active", False)})
            Dim git As New FakeGit(Function(uri As Uri, staging As String, token As CancellationToken) As Task
                                       names.Add(uri.AbsolutePath)
                                       Directory.CreateDirectory(Path.Combine(staging, ".git"))
                                       Return Task.CompletedTask
                                   End Function)
            Dim batch As New CloneBatch(catalog, git)
            Dim result As BatchUpdate = Await batch.RunAsync(New CloneOptions("owner", temp.Value, TimeSpan.Zero, True, True), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(2, result.Cloned)
            Assert.Equal(New String() {"/owner/ArchivedFork.git", "/owner/Active.git"}, names.ToArray())
            Assert.Equal(2, batch.GetResults().Count)
        End Using
    End Function

    ''' <summary>
    ''' Preserves the original copy when a requested update fails and retains it for selective retry.
    ''' </summary>
    ''' <returns>
    ''' A task representing completion of the test or asynchronous operation.
    ''' </returns>
    <Fact>
    Public Async Function UpdateFailureDoesNotDeleteExistingFiles() As Task
        Using temp As New TemporaryFolder()
            Dim existing As String = Path.Combine(temp.Value, "Existing")
            Directory.CreateDirectory(existing)
            Dim sentinel As String = Path.Combine(existing, "sentinel.txt")
#If NETCOREAPP Then
            Await File.WriteAllTextAsync(sentinel, "keep").ConfigureAwait(False)
#Else
            File.WriteAllText(sentinel, "keep")
#End If
            Dim git As New FakeUpdatingGit(True)
            Dim catalog As New SelectedRepositoryCatalog({New Repository("Existing", False)})
            Dim batch As New CloneBatch(catalog, git)
            Dim result As BatchUpdate = Await batch.RunAsync(New CloneOptions("owner", temp.Value, TimeSpan.Zero, existingPolicy:=ExistingRepositoryPolicy.FastForward), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(1, result.Failed)
            Assert.Equal(0, result.Updated)
            Assert.Equal(1, git.Calls)
            Assert.Equal(RepositoryOutcome.Failed, Assert.Single(batch.GetResults()).Outcome)
#If NETCOREAPP Then
            Assert.Equal("keep", Await File.ReadAllTextAsync(sentinel).ConfigureAwait(False))
#Else
            Assert.Equal("keep", File.ReadAllText(sentinel))
#End If
            Assert.Empty(Directory.GetDirectories(temp.Value, ".cloner-*"))
        End Using
    End Function

    ''' <summary>
    ''' Counts explicitly fetched copies independently of clones and skips.
    ''' </summary>
    ''' <returns>
    ''' A task representing completion of the test or asynchronous operation.
    ''' </returns>
    <Fact>
    Public Async Function FetchCountsAnExistingRepositoryOnce() As Task
        Using temp As New TemporaryFolder()
            Directory.CreateDirectory(Path.Combine(temp.Value, "Existing"))
            Dim git As New FakeUpdatingGit(False)
            Dim batch As New CloneBatch(New SelectedRepositoryCatalog({New Repository("Existing", False)}), git)
            Dim result As BatchUpdate = Await batch.RunAsync(New CloneOptions("owner", temp.Value, TimeSpan.Zero, existingPolicy:=ExistingRepositoryPolicy.Fetch), New Recorder(), CancellationToken.None).ConfigureAwait(False)
            Assert.Equal(1, result.Updated)
            Assert.Equal(1, result.Processed)
            Assert.Equal(0, result.Cloned)
            Assert.Equal(0, result.Skipped)
            Assert.Equal(RepositoryOutcome.Updated, Assert.Single(batch.GetResults()).Outcome)
        End Using
    End Function

    ''' <summary>
    ''' Provides a controlled existing-repository client for batch outcome tests.
    ''' </summary>
    Private NotInheritable Class FakeUpdatingGit
        Implements IGitClient, IExistingRepositoryGitClient

        ''' <summary>
        ''' Indicates whether the fake update should throw a synthetic failure.
        ''' </summary>
        Private ReadOnly fail As Boolean

        ''' <summary>
        ''' Gets or sets the number of fake update calls.
        ''' </summary>
        ''' <value>
        ''' The number of fake update calls.
        ''' </value>
        Public Property Calls As Integer

        ''' <summary>
        ''' Initializes a new instance of the <see cref="FakeUpdatingGit"/> class.
        ''' </summary>
        ''' <param name="fail">
        ''' Whether the fake client should report a synthetic update failure.
        ''' </param>
        Public Sub New(fail As Boolean)
            Me.fail = fail
        End Sub

        ''' <summary>
        ''' Completes synthetic executable verification without starting a process.
        ''' </summary>
        ''' <param name="cancellation">
        ''' The cancellation token for the operation.
        ''' </param>
        ''' <returns>
        ''' A task representing Git executable verification.
        ''' </returns>
        Public Function CheckAsync(cancellation As CancellationToken) As Task Implements IGitClient.CheckAsync
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Rejects any attempt to clone over the existing test destination.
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
        ''' <exception cref="InvalidOperationException"></exception>
        Public Function CloneAsync(repositoryUri As Uri, target As String, report As Action(Of GitTransfer), cancellation As CancellationToken) As Task Implements IGitClient.CloneAsync
            Throw New InvalidOperationException("An existing directory must not be cloned over.")
        End Function

        ''' <summary>
        ''' Records an update attempt and optionally raises a synthetic failure.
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
        ''' <exception cref="IOException"></exception>
        Public Function UpdateAsync(repositoryUri As Uri, target As String, policy As ExistingRepositoryPolicy,
                                    report As Action(Of GitTransfer), cancellation As CancellationToken) As Task Implements IExistingRepositoryGitClient.UpdateAsync
            cancellation.ThrowIfCancellationRequested()
            Me.Calls += 1
            If Me.fail Then Throw New IOException("Synthetic update failure.")
            Return Task.CompletedTask
        End Function
    End Class

    Private Shared Function Options(temp As TemporaryFolder, Optional seconds As Integer = 0) As CloneOptions
        Return New CloneOptions("@owner", temp.Value, TimeSpan.FromSeconds(seconds))
    End Function

    Private Shared Function MakeBatch(git As FakeGit, waits As List(Of TimeSpan), names As String(), Optional includeFork As Boolean = False) As CloneBatch
        Dim repos As List(Of Repository) = names.Select(Function(name As String) New Repository(name, False)).ToList()
        If includeFork Then repos.Add(New Repository("Fork", True))
        Return New CloneBatch(New FixedCatalog(repos), git,
            Function(wait As TimeSpan, cancellation As CancellationToken) As Task
                cancellation.ThrowIfCancellationRequested()
                waits.Add(wait)
                Return Task.CompletedTask
            End Function)
    End Function

    Private NotInheritable Class Recorder
        Implements IProgress(Of BatchUpdate)

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="Recorder"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        Public Sub Report(value As BatchUpdate) Implements IProgress(Of BatchUpdate).Report
            Assert.InRange(value.Processed, 0, value.Total)
        End Sub
    End Class

    Private NotInheritable Class FixedCatalog
        Implements IRepositoryCatalog
        Private ReadOnly repos As IReadOnlyList(Of Repository)
        Public Sub New(repos As IReadOnlyList(Of Repository))
            Me.repos = repos
        End Sub
        Public Function GetRepositoriesAsync(owner As String, report As Action(Of String), cancellation As CancellationToken) As Task(Of IReadOnlyList(Of Repository)) Implements IRepositoryCatalog.GetRepositoriesAsync
            Return Task.FromResult(Me.repos)
        End Function
    End Class

    Private NotInheritable Class FakeGit
        Implements IGitClient
        Private ReadOnly clone As Func(Of Uri, String, CancellationToken, Task)
        Public Sub New(clone As Func(Of Uri, String, CancellationToken, Task))
            Me.clone = clone
        End Sub

        ''' <summary>
        ''' Completes synthetic executable verification without starting a process.
        ''' </summary>
        ''' <param name="cancellation">
        ''' The cancellation token for the operation.
        ''' </param>
        ''' <returns>
        ''' A task representing Git executable verification.
        ''' </returns>
        Public Function CheckAsync(cancellation As CancellationToken) As Task Implements IGitClient.CheckAsync
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Rejects any attempt to clone over the existing test destination.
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
        Public Function CloneAsync(repositoryUri As Uri, target As String, report As Action(Of GitTransfer), cancellation As CancellationToken) As Task Implements IGitClient.CloneAsync
            report(New GitTransfer("Receiving objects", 60, "7.20 MiB", "1.00 MiB/s"))
            Return Me.clone(repositoryUri, target, cancellation)
        End Function
    End Class

    Private NotInheritable Class TemporaryFolder
        Implements IDisposable
        Public ReadOnly Value As String = Path.Combine(Path.GetTempPath(), $"git-cloner-tests-{Guid.NewGuid():N}")
        Public Sub New()
            Directory.CreateDirectory(Me.Value)
        End Sub
        Public Sub Dispose() Implements IDisposable.Dispose
            Directory.Delete(Me.Value, recursive:=True)
        End Sub
    End Class
End Class
