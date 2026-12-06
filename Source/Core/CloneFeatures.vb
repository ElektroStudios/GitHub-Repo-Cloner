#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Threading
Imports System.Threading.Tasks

#End Region

#Region " CloneFeatures "

''' <summary>
''' Supported working-copy clone modes.
''' </summary>
Public Enum CloneMode

    ''' <summary>
    ''' Clones a conventional working copy with its available history.
    ''' </summary>
    Full

    ''' <summary>
    ''' Clones a working copy with limited history depth.
    ''' </summary>
    Shallow

    ''' <summary>
    ''' Clones a working copy with deferred blob retrieval.
    ''' </summary>
    [Partial]
End Enum

''' <summary>
''' Optional policy for existing local repositories.
''' </summary>
Public Enum ExistingRepositoryPolicy

    ''' <summary>
    ''' Leaves an existing destination unchanged.
    ''' </summary>
    Skip

    ''' <summary>
    ''' Refreshes remote-tracking references without updating working files.
    ''' </summary>
    Fetch

    ''' <summary>
    ''' Applies a verified fast-forward to the checked-out branch.
    ''' </summary>
    FastForward
End Enum

''' <summary>
''' Terminal outcome of one repository operation.
''' </summary>
Public Enum RepositoryOutcome

    ''' <summary>
    ''' A new working copy was published successfully.
    ''' </summary>
    Cloned

    ''' <summary>
    ''' The existing destination was left unchanged.
    ''' </summary>
    Skipped

    ''' <summary>
    ''' The repository operation failed.
    ''' </summary>
    Failed

    ''' <summary>
    ''' The requested existing-repository operation completed successfully.
    ''' </summary>
    Updated
End Enum

''' <summary>
''' Individual result retained for inspection and selective retries.
''' </summary>
Public NotInheritable Class RepositoryResult

    ''' <summary>
    ''' The repository associated with this terminal result.
    ''' </summary>
    ''' <value>
    ''' The repository associated with this terminal result.
    ''' </value>
    Public ReadOnly Property Repository As Repository

    ''' <summary>
    ''' The terminal classification of the repository operation.
    ''' </summary>
    ''' <value>
    ''' The terminal classification of the repository operation.
    ''' </value>
    Public ReadOnly Property Outcome As RepositoryOutcome

    ''' <summary>
    ''' The terminal diagnostic recorded by the batch.
    ''' </summary>
    ''' <value>
    ''' The terminal diagnostic recorded by the batch.
    ''' </value>
    Public ReadOnly Property Message As String

    ''' <summary>
    ''' Initializes a new instance of the <see cref="RepositoryResult"/> class.
    ''' </summary>
    ''' <param name="repository">
    ''' The repository associated with the result.
    ''' </param>
    ''' <param name="outcome">
    ''' The terminal classification of the operation.
    ''' </param>
    ''' <param name="message">
    ''' The diagnostic or status message.
    ''' </param>
    '''
    ''' <exception cref="ComponentModel.InvalidEnumArgumentException">
    ''' The supplied repository outcome is not a defined enum value.
    ''' </exception>
    Public Sub New(repository As Repository, outcome As RepositoryOutcome, message As String)
        If Not [Enum].IsDefined(GetType(RepositoryOutcome), outcome) Then
            Throw New ComponentModel.InvalidEnumArgumentException(NameOf(outcome), outcome, GetType(RepositoryOutcome))
        End If

        Me.Repository = repository
        Me.Outcome = outcome
        Me.Message = message
    End Sub
End Class

''' <summary>
''' Optional extension for explicitly requested existing-repository operations.
''' </summary>
Public Interface IExistingRepositoryGitClient

    ''' <summary>
    ''' Performs the explicitly requested update on an existing verified working copy.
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
    Function UpdateAsync(repositoryUri As Uri, target As String, policy As ExistingRepositoryPolicy,
                         report As Action(Of GitTransfer), cancellation As CancellationToken) As Task
End Interface

''' <summary>
''' Catalog backed by an explicit, immutable selection rather than another API request.
''' </summary>
Public NotInheritable Class SelectedRepositoryCatalog
    Implements IRepositoryCatalog

    ''' <summary>
    ''' The immutable copy of the explicitly selected repository sequence.
    ''' </summary>
    Private ReadOnly repositories As IReadOnlyList(Of Repository)

    ''' <summary>
    ''' Initializes a new instance of the <see cref="SelectedRepositoryCatalog"/> class.
    ''' </summary>
    ''' <param name="repositories">
    ''' The repositories to retain in the explicit selection.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' The supplied explicit repository sequence is Nothing.
    ''' </exception>
    Public Sub New(repositories As IEnumerable(Of Repository))
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(repositories)
#Else
        If repositories Is Nothing Then Throw New ArgumentNullException(NameOf(repositories))
#End If
        Me.repositories = New List(Of Repository)(repositories).AsReadOnly()
    End Sub

    ''' <summary>
    ''' Returns the explicit repository selection without issuing a discovery request.
    ''' </summary>
    ''' <param name="owner">
    ''' The account name being processed.
    ''' </param>
    ''' <param name="report">
    ''' The callback that receives progress or diagnostic updates.
    ''' </param>
    ''' <param name="cancellation">
    ''' The cancellation token for the operation.
    ''' </param>
    ''' <returns>
    ''' A task whose result is the read-only repository list.
    ''' </returns>
    Public Function GetRepositoriesAsync(owner As String, report As Action(Of String), cancellation As CancellationToken) As Task(Of IReadOnlyList(Of Repository)) Implements IRepositoryCatalog.GetRepositoriesAsync
        If cancellation.IsCancellationRequested Then Return Task.FromCanceled(Of IReadOnlyList(Of Repository))(cancellation)
        Return Task.FromResult(Me.repositories)
    End Function
End Class

#End Region
