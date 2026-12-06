Option Strict On
Option Explicit On
Option Infer Off

Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' Inputs validated before a batch can run.
''' </summary>
Public NotInheritable Class CloneOptions

    ''' <summary>
    ''' The pattern used to validate GitHub account names after removing an optional leading at sign.
    ''' </summary>
    Private Shared ReadOnly OwnerPattern As New Regex("\A[A-Za-z0-9](?:[A-Za-z0-9]|-(?=[A-Za-z0-9])){0,38}\z", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))

    ''' <summary>
    ''' Gets the validated GitHub account name without the optional leading at sign.
    ''' </summary>
    ''' <value>
    ''' The validated GitHub account name.
    ''' </value>
    Public ReadOnly Property Owner As String

    ''' <summary>
    ''' Gets the absolute destination root for local repositories.
    ''' </summary>
    ''' <value>
    ''' The absolute local destination root.
    ''' </value>
    Public ReadOnly Property DirectoryPath As String

    ''' <summary>
    ''' Gets the configured delay between distinct clone attempts.
    ''' </summary>
    ''' <value>
    ''' The delay between actual clone attempts for distinct repositories.
    ''' </value>
    Public ReadOnly Property Delay As TimeSpan

    ''' <summary>
    ''' Gets whether forked repositories are eligible for processing.
    ''' </summary>
    ''' <value>
    ''' Whether forked repositories are eligible.
    ''' </value>
    Public ReadOnly Property IncludeForks As Boolean

    ''' <summary>
    ''' Gets whether archived repositories are eligible.
    ''' </summary>
    ''' <value>
    ''' Whether archived repositories are eligible.
    ''' </value>
    Public ReadOnly Property IncludeArchived As Boolean

    ''' <summary>
    ''' Gets the explicit existing-repository handling policy.
    ''' </summary>
    ''' <value>
    ''' The explicit existing-repository handling policy.
    ''' </value>
    Public ReadOnly Property ExistingPolicy As ExistingRepositoryPolicy

    ''' <summary>
    ''' Initializes a new instance of the <see cref="CloneOptions"/> class.
    ''' </summary>
    ''' <param name="owner">
    ''' The account name being processed.
    ''' </param>
    ''' <param name="directoryPath">
    ''' The root directory for repository destinations.
    ''' </param>
    ''' <param name="delay">
    ''' The delay between actual repository operations.
    ''' </param>
    ''' <param name="includeForks">
    ''' Whether to include forked repositories.
    ''' </param>
    ''' <param name="includeArchived">
    ''' Whether to include archived repositories.
    ''' </param>
    ''' <param name="existingPolicy">
    ''' The requested existing-repository policy.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The supplied owner or destination is invalid.
    ''' </exception>
    ''' <exception cref="ArgumentOutOfRangeException">
    ''' The delay or existing-repository policy is invalid.
    ''' </exception>
    ''' <exception cref="ArgumentNullException">
    ''' The account name is <see langword="Nothing"/>.
    ''' </exception>
    Public Sub New(owner As String, directoryPath As String, delay As TimeSpan, Optional includeForks As Boolean = False, Optional includeArchived As Boolean = True,
                   Optional existingPolicy As ExistingRepositoryPolicy = ExistingRepositoryPolicy.Skip)
        If Not [Enum].IsDefined(GetType(ExistingRepositoryPolicy), existingPolicy) Then Throw New ArgumentOutOfRangeException(NameOf(existingPolicy))
        Me.IncludeForks = includeForks
        Me.IncludeArchived = includeArchived
        Me.ExistingPolicy = existingPolicy
        Me.Owner = NormalizeOwner(owner)
        If String.IsNullOrWhiteSpace(directoryPath) Then Throw New ArgumentException("Enter a destination directory.", NameOf(directoryPath))
        If delay < TimeSpan.Zero OrElse delay > TimeSpan.FromHours(1) Then
            Throw New ArgumentOutOfRangeException(NameOf(delay), "The delay must be between zero and one hour.")
        End If

        Me.DirectoryPath = Path.GetFullPath(directoryPath.Trim())
        Me.Delay = delay
    End Sub

    ''' <summary>
    ''' Validates a GitHub account name and removes its optional leading at sign.
    ''' </summary>
    ''' <param name="owner">
    ''' The account name to validate, optionally prefixed with an at sign.
    ''' </param>
    ''' <returns>
    ''' The validated account name without a leading at sign.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' The account name is <see langword="Nothing"/>.
    ''' </exception>
    ''' <exception cref="ArgumentException">
    ''' The account name does not satisfy the supported GitHub username syntax.
    ''' </exception>
    Friend Shared Function NormalizeOwner(owner As String) As String
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(owner)
#Else
        If owner Is Nothing Then Throw New ArgumentNullException(NameOf(owner))
#End If
        Dim normalized As String = owner
#If NETCOREAPP Then
        If normalized.StartsWith("@"c) Then normalized = normalized.Substring(1)
#Else
        If normalized.StartsWith("@", StringComparison.Ordinal) Then normalized = normalized.Substring(1)
#End If
        If Not OwnerPattern.IsMatch(normalized) Then
            Throw New ArgumentException("Enter a valid GitHub username without spaces. The @ prefix is optional.", NameOf(owner))
        End If
        Return normalized
    End Function

End Class

''' <summary>
''' A public repository listed by GitHub.
''' </summary>
Public NotInheritable Class Repository

    ''' <summary>
    ''' Gets the repository name supplied by the catalog.
    ''' </summary>
    ''' <value>
    ''' The repository name.
    ''' </value>
    Public ReadOnly Property Name As String

    ''' <summary>
    ''' Gets whether the repository is a fork.
    ''' </summary>
    ''' <value>
    ''' Whether the repository is a fork.
    ''' </value>
    Public ReadOnly Property IsFork As Boolean

    ''' <summary>
    ''' Gets whether the repository is archived.
    ''' </summary>
    ''' <value>
    ''' Whether the repository is archived.
    ''' </value>
    Public ReadOnly Property IsArchived As Boolean

    ''' <summary>
    ''' Gets the optional repository description.
    ''' </summary>
    ''' <value>
    ''' The optional repository description.
    ''' </value>
    Public ReadOnly Property Description As String

    ''' <summary>
    ''' Gets the optional primary language.
    ''' </summary>
    ''' <value>
    ''' The optional primary language.
    ''' </value>
    Public ReadOnly Property Language As String

    ''' <summary>
    ''' Gets the repository size published by GitHub, in KiB.
    ''' </summary>
    ''' <value>
    ''' The repository size published by GitHub, in KiB.
    ''' </value>
    Public ReadOnly Property SizeKiB As Long

    ''' <summary>
    ''' Gets the repository stargazer count.
    ''' </summary>
    ''' <value>
    ''' The repository stargazer count.
    ''' </value>
    Public ReadOnly Property Stars As Integer

    ''' <summary>
    ''' Gets the optional last-push timestamp as reported by GitHub.
    ''' </summary>
    ''' <value>
    ''' The optional last-push timestamp as reported by GitHub.
    ''' </value>
    Public ReadOnly Property PushedAt As String

    ''' <summary>
    ''' Initializes a new instance of the <see cref="Repository"/> class.
    ''' </summary>
    ''' <param name="name">
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    ''' <param name="isFork">
    ''' Whether the repository is a fork.
    ''' </param>
    ''' <param name="isArchived">
    ''' Whether the repository is archived.
    ''' </param>
    ''' <param name="description">
    ''' The optional repository description.
    ''' </param>
    ''' <param name="language">
    ''' The optional primary language.
    ''' </param>
    ''' <param name="sizeKiB">
    ''' The published repository size in KiB.
    ''' </param>
    ''' <param name="stars">
    ''' The repository stargazer count.
    ''' </param>
    ''' <param name="pushedAt">
    ''' The optional last-push timestamp.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The repository name is missing.
    ''' </exception>
    Public Sub New(name As String, isFork As Boolean, Optional isArchived As Boolean = False,
                   Optional description As String = Nothing, Optional language As String = Nothing,
                   Optional sizeKiB As Long = 0, Optional stars As Integer = 0, Optional pushedAt As String = Nothing)
        If String.IsNullOrWhiteSpace(name) Then Throw New ArgumentException("A repository name is required.", NameOf(name))
        Me.Name = name
        Me.IsFork = isFork
        Me.IsArchived = isArchived
        Me.Description = If(description, String.Empty)
        Me.Language = If(language, String.Empty)
        Me.SizeKiB = Math.Max(0L, sizeKiB)
        Me.Stars = Math.Max(0, stars)
        Me.PushedAt = If(pushedAt, String.Empty)
    End Sub
End Class

''' <summary>
''' Defines asynchronous discovery of public repositories for a GitHub account.
''' </summary>
Public Interface IRepositoryCatalog

    ''' <summary>
    ''' Discovers repositories for the specified account and reports discovery progress.
    ''' </summary>
    ''' <param name="owner">
    ''' The GitHub user or organization whose repositories are requested.
    ''' </param>
    ''' <param name="report">
    ''' The callback that receives discovery progress messages.
    ''' </param>
    ''' <param name="cancellation">
    ''' The token used to cancel discovery.
    ''' </param>
    ''' <returns>
    ''' A task whose result contains the discovered public repositories.
    ''' </returns>
    Function GetRepositoriesAsync(owner As String, report As Action(Of String), cancellation As CancellationToken) As Task(Of IReadOnlyList(Of Repository))
End Interface

''' <summary>
''' Defines Git installation validation and cancellable cloning operations.
''' </summary>
Public Interface IGitClient

    ''' <summary>
    ''' Verifies that Git is available and can be launched.
    ''' </summary>
    ''' <param name="cancellation">
    ''' The token used to cancel Git validation.
    ''' </param>
    ''' <returns>
    ''' A task representing Git validation.
    ''' </returns>
    Function CheckAsync(cancellation As CancellationToken) As Task

    ''' <summary>
    ''' Clones the specified repository into a caller-provided destination and reports transfer progress.
    ''' </summary>
    ''' <param name="repositoryUri">
    ''' The remote repository URI.
    ''' </param>
    ''' <param name="target">
    ''' The local destination prepared by the caller.
    ''' </param>
    ''' <param name="report">
    ''' The callback that receives Git transfer samples.
    ''' </param>
    ''' <param name="cancellation">
    ''' The token used to cancel the clone.
    ''' </param>
    ''' <returns>
    ''' A task representing the cloning operation.
    ''' </returns>
    Function CloneAsync(repositoryUri As Uri, target As String, report As Action(Of GitTransfer), cancellation As CancellationToken) As Task
End Interface

''' <summary>
''' A reported Git phase and its latest transfer information.
''' </summary>
Public NotInheritable Class GitTransfer

    ''' <summary>
    ''' Gets the Git operation phase reported by the progress parser.
    ''' </summary>
    ''' <value>
    ''' The Git phase name.
    ''' </value>
    Public ReadOnly Property Phase As String

    ''' <summary>
    ''' Gets the reported completion percentage of the current Git phase.
    ''' </summary>
    ''' <value>
    ''' The reported phase completion percentage.
    ''' </value>
    Public ReadOnly Property Percent As Integer

    ''' <summary>
    ''' Gets the Git-reported cumulative transfer size, when available.
    ''' </summary>
    ''' <value>
    ''' The reported size text, or an empty string when unavailable.
    ''' </value>
    Public ReadOnly Property Size As String

    ''' <summary>
    ''' Gets the Git-reported transfer rate, when available.
    ''' </summary>
    ''' <value>
    ''' The reported rate text, or an empty string when unavailable.
    ''' </value>
    Public ReadOnly Property Rate As String

    ''' <summary>
    ''' Initializes a new instance of the <see cref="GitTransfer"/> class.
    ''' </summary>
    ''' <param name="phase">
    ''' The Git phase name.
    ''' </param>
    ''' <param name="percent">
    ''' The reported percentage for that phase.
    ''' </param>
    ''' <param name="size">
    ''' The reported transfer size text.
    ''' </param>
    ''' <param name="rate">
    ''' The reported transfer rate text.
    ''' </param>
    Public Sub New(phase As String, percent As Integer, size As String, rate As String)
        Me.Phase = phase
        Me.Percent = percent
        Me.Size = size
        Me.Rate = rate
    End Sub
End Class

''' <summary>
''' Specifies the severity or outcome associated with a batch progress message.
''' </summary>
Public Enum BatchMessageKind

    ''' <summary>
    ''' An informational progress or diagnostic message.
    ''' </summary>
    Information

    ''' <summary>
    ''' A successful operation or batch completion.
    ''' </summary>
    Success

    ''' <summary>
    ''' A warning or skipped operation that requires no fatal batch termination.
    ''' </summary>
    Warning

    ''' <summary>
    ''' A failed repository operation or error diagnostic.
    ''' </summary>
    Failure
End Enum

''' <summary>
''' A snapshot of the batch counts and the current repository.
''' </summary>
Public NotInheritable Class BatchUpdate

    ''' <summary>
    ''' Gets the number of repositories selected for processing.
    ''' </summary>
    ''' <value>
    ''' The total number of selected repositories.
    ''' </value>
    Public ReadOnly Property Total As Integer

    ''' <summary>
    ''' Gets the number of successful new clones.
    ''' </summary>
    ''' <value>
    ''' The number of successfully cloned repositories.
    ''' </value>
    Public ReadOnly Property Cloned As Integer

    ''' <summary>
    ''' Gets the number of skipped destinations.
    ''' </summary>
    ''' <value>
    ''' The number of skipped repositories.
    ''' </value>
    Public ReadOnly Property Skipped As Integer

    ''' <summary>
    ''' Gets the number of failed repository operations.
    ''' </summary>
    ''' <value>
    ''' The number of failed repositories.
    ''' </value>
    Public ReadOnly Property Failed As Integer

    ''' <summary>
    ''' Gets the count of successful explicitly requested existing-repository operations.
    ''' </summary>
    ''' <value>
    ''' The count of successful explicitly requested existing-repository operations.
    ''' </value>
    Public ReadOnly Property Updated As Integer

    ''' <summary>
    ''' Gets the sum of cloned, updated, skipped and failed repositories.
    ''' </summary>
    ''' <value>
    ''' The sum of cloned, updated, skipped and failed repositories.
    ''' </value>
    Public ReadOnly Property Processed As Integer
        Get
            Return Me.Cloned + Me.Skipped + Me.Failed + Me.Updated
        End Get
    End Property

    ''' <summary>
    ''' Gets the name of the repository associated with this update, when available.
    ''' </summary>
    ''' <value>
    ''' The associated repository name, or <see langword="Nothing"/> if no repository is active.
    ''' </value>
    Public ReadOnly Property RepositoryName As String

    ''' <summary>
    ''' Gets the latest Git transfer sample associated with this update, when available.
    ''' </summary>
    ''' <value>
    ''' The associated transfer sample, or <see langword="Nothing"/> if unavailable.
    ''' </value>
    Public ReadOnly Property Transfer As GitTransfer

    ''' <summary>
    ''' Gets the diagnostic or progress message associated with this update, when available.
    ''' </summary>
    ''' <value>
    ''' The associated message, or <see langword="Nothing"/> for an update without a message.
    ''' </value>
    Public ReadOnly Property Message As String

    ''' <summary>
    ''' Gets the classification of the progress message.
    ''' </summary>
    ''' <value>
    ''' The classification of the message.
    ''' </value>
    Public ReadOnly Property Kind As BatchMessageKind

    ''' <summary>
    ''' Initializes a new instance of the <see cref="BatchUpdate"/> class.
    ''' </summary>
    ''' <param name="total">
    ''' The number of repositories selected for processing.
    ''' </param>
    ''' <param name="cloned">
    ''' The number successfully cloned.
    ''' </param>
    ''' <param name="skipped">
    ''' The number skipped.
    ''' </param>
    ''' <param name="failed">
    ''' The number that failed.
    ''' </param>
    ''' <param name="repositoryName">
    ''' The associated repository name, or Nothing if none is active.
    ''' </param>
    ''' <param name="transfer">
    ''' The associated transfer sample, or Nothing if none is available.
    ''' </param>
    ''' <param name="message">
    ''' The message to report, or Nothing for a transfer-only update.
    ''' </param>
    ''' <param name="kind">
    ''' The classification of the message.
    ''' </param>
    ''' <param name="updated">
    ''' The number of successful existing-repository operations.
    ''' </param>
    Friend Sub New(total As Integer, cloned As Integer, skipped As Integer, failed As Integer,
                   repositoryName As String, transfer As GitTransfer, message As String, kind As BatchMessageKind, Optional updated As Integer = 0)
        Me.Updated = updated
        Me.Total = total
        Me.Cloned = cloned
        Me.Skipped = skipped
        Me.Failed = failed
        Me.RepositoryName = repositoryName
        Me.Transfer = transfer
        Me.Message = message
        Me.Kind = kind
    End Sub
End Class

''' <summary>
''' Represents a failed Git command and indicates whether retrying may be appropriate.
''' </summary>
Public NotInheritable Class GitCommandException
    Inherits IOException

    ''' <summary>
    ''' Gets whether the failure was classified as transient.
    ''' </summary>
    ''' <value>
    ''' Whether the failure was classified as transient.
    ''' </value>
    Public ReadOnly Property IsTransient As Boolean

    ''' <summary>
    ''' Initializes a new instance of the <see cref="GitCommandException"/> class.
    ''' </summary>
    ''' <param name="message">
    ''' The diagnostic describing the Git failure.
    ''' </param>
    ''' <param name="isTransient">
    ''' Whether the failure is considered eligible for a retry.
    ''' </param>
    Public Sub New(message As String, isTransient As Boolean)
        MyBase.New(message)
        Me.IsTransient = isTransient
    End Sub
End Class
