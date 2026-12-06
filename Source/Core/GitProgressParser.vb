Option Strict On
Option Explicit On
Option Infer Off

Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>
''' Reads the progress format produced by Git with the C locale.
''' </summary>
Friend NotInheritable Class GitProgressParser

    ''' <summary>
    ''' The pattern matching recognized Git phase names and completion percentages.
    ''' </summary>
    Private Shared ReadOnly ProgressLine As New Regex(
        "\A\s*(?:remote:\s*)?(?<phase>Receiving objects|Resolving deltas|Updating files|Checking out files|Enumerating objects|Counting objects|Compressing objects):\s*(?<percent>[0-9]{1,3})%",
        RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))

    ''' <summary>
    ''' The pattern matching optional Git transfer size and rate fields.
    ''' </summary>
    Private Shared ReadOnly TransferSize As New Regex(
        ",\s*(?<size>[0-9]+(?:\.[0-9]+)?\s*(?:bytes?|[KMGT]i?B))(?:\s*\|\s*(?<rate>[0-9]+(?:\.[0-9]+)?\s*(?:bytes?|[KMGT]i?B)/s))?",
        RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))

    ''' <summary>
    ''' Prevents a default instance of the <see cref="GitProgressParser"/> class from being created.
    ''' </summary>
    Private Sub New()
    End Sub

    ''' <summary>
    ''' Determines whether a parsed progress sample merits delivery to the consumer.
    ''' </summary>
    ''' <param name="previous">
    ''' The most recently reported sample, or Nothing if no sample has been reported.
    ''' </param>
    ''' <param name="current">
    ''' The newly parsed progress sample.
    ''' </param>
    ''' <param name="elapsedMilliseconds">
    ''' The time in milliseconds since the previous reported sample.
    ''' </param>
    ''' <returns>
    ''' <see langword="True"/> for an initial sample, phase or size availability change, qualifying completion update, or elapsed reporting interval; otherwise, <see langword="False"/>.
    ''' </returns>
    Friend Shared Function ShouldReport(previous As GitTransfer, current As GitTransfer, elapsedMilliseconds As Long) As Boolean
        Return previous Is Nothing OrElse previous.Phase <> current.Phase OrElse
               (previous.Size.Length = 0 AndAlso current.Size.Length > 0) OrElse
               (current.Percent = 100 AndAlso (previous.Percent <> 100 OrElse previous.Size <> current.Size OrElse previous.Rate <> current.Rate)) OrElse
               elapsedMilliseconds >= 125
    End Function

    ''' <summary>
    ''' Parses a Git progress line using invariant numeric formatting.
    ''' </summary>
    ''' <param name="line">
    ''' The Git output line to inspect.
    ''' </param>
    ''' <returns>
    ''' The parsed transfer sample, or <see langword="Nothing"/> if the line is not recognized or its percentage exceeds 100.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' The input line is <see langword="Nothing"/>.
    ''' </exception>
    Friend Shared Function Parse(line As String) As GitTransfer
        Dim progress As Match = ProgressLine.Match(line)
        If Not progress.Success Then Return Nothing
        Dim percent As Integer = Integer.Parse(progress.Groups("percent").Value, CultureInfo.InvariantCulture)
        If percent > 100 Then Return Nothing
        Dim phase As String = progress.Groups("phase").Value
        Dim transfer As Match = TransferSize.Match(line, progress.Length)
        Return New GitTransfer(phase, percent, transfer.Groups("size").Value, transfer.Groups("rate").Value)
    End Function
End Class
