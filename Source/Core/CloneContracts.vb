Option Strict On
Option Explicit On
Option Infer Off

Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>Inputs validated before a batch can run.</summary>
Public NotInheritable Class CloneOptions

    Private Shared ReadOnly OwnerPattern As New Regex("\A[A-Za-z0-9](?:[A-Za-z0-9]|-(?=[A-Za-z0-9])){0,38}\z", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))

    Public ReadOnly Property Owner As String
    Public ReadOnly Property DirectoryPath As String
    Public ReadOnly Property Delay As TimeSpan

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

''' <summary>A public repository listed by GitHub.</summary>
Public NotInheritable Class Repository
    Public ReadOnly Property Name As String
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

Public Interface IRepositoryCatalog
    Function GetRepositoriesAsync(owner As String, report As Action(Of String), cancellation As CancellationToken) As Task(Of IReadOnlyList(Of Repository))
End Interface

Public Interface IGitClient
    Function CheckAsync(cancellation As CancellationToken) As Task
    Function CloneAsync(repositoryUri As Uri, target As String, report As Action(Of GitTransfer), cancellation As CancellationToken) As Task
End Interface

''' <summary>A reported Git phase and its latest transfer information.</summary>
Public NotInheritable Class GitTransfer
    Public ReadOnly Property Phase As String
    Public ReadOnly Property Percent As Integer
    Public ReadOnly Property Size As String
    Public ReadOnly Property Rate As String

    Public Sub New(phase As String, percent As Integer, size As String, rate As String)
        Me.Phase = phase
        Me.Percent = percent
        Me.Size = size
        Me.Rate = rate
    End Sub
End Class

Public Enum BatchMessageKind
    Information
    Success
    Warning
    Failure
End Enum

''' <summary>A snapshot of the batch counts and the current repository.</summary>
Public NotInheritable Class BatchUpdate
    Public ReadOnly Property Total As Integer
    Public ReadOnly Property Cloned As Integer
    Public ReadOnly Property Skipped As Integer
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
    Public ReadOnly Property RepositoryName As String
    Public ReadOnly Property Transfer As GitTransfer
    Public ReadOnly Property Message As String
    Public ReadOnly Property Kind As BatchMessageKind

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

Public NotInheritable Class GitCommandException
    Inherits IOException

    Public ReadOnly Property IsTransient As Boolean
    Public Sub New(message As String, isTransient As Boolean)
        MyBase.New(message)
        Me.IsTransient = isTransient
    End Sub
End Class
