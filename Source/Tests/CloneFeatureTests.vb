#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Threading
Imports System.Threading.Tasks
Imports GitHub_Repo_Cloner.Core

#End Region

#Region " CloneFeatureTests "

''' <summary>
''' Regression coverage for clone modes and non-duplicated transfer statistics.
''' </summary>
Public NotInheritable Class CloneFeatureTests

#Region " Constructors "

    ''' <summary>
    ''' Initializes a new instance of the <see cref="CloneFeatureTests"/> class.
    ''' </summary>
    Public Sub New()
    End Sub

#End Region

    ''' <summary>
    ''' Checks that supported modes generate only their documented clone flags.
    ''' </summary>
    ''' <param name="mode">
    ''' The selected clone mode.
    ''' </param>
    ''' <param name="depth">
    ''' The requested shallow clone depth.
    ''' </param>
    ''' <param name="expected">
    ''' The expected parsed value or argument string.
    ''' </param>
    <Theory>
    <InlineData(CloneMode.Full, 1, "")>
    <InlineData(CloneMode.Shallow, 7, "--depth 7 ")>
    <InlineData(CloneMode.Partial, 1, "--filter=blob:none ")>
    Public Sub ModeArgumentsDoNotIntroduceUnsupportedCloneModes(mode As CloneMode, depth As Integer, expected As String)
        Assert.Equal(expected, GitClient.ModeArguments(mode, depth))
    End Sub

    ''' <summary>
    ''' Rejects unsupported modes and invalid shallow depth before running Git.
    ''' </summary>
    <Fact>
    Public Sub InvalidModesAndDepthAreRejected()
        Assert.Throws(Of ArgumentOutOfRangeException)(Function() New GitClient(CType(99, CloneMode)))
        Assert.Throws(Of ArgumentOutOfRangeException)(Function() New GitClient(CloneMode.Shallow, 0))
    End Sub

    ''' <summary>
    ''' Checks cancellation of explicit catalog retrieval.
    ''' </summary>
    ''' <returns>
    ''' A task representing completion of the test or asynchronous operation.
    ''' </returns>
    <Fact>
    Public Async Function ExplicitSelectionHonorsCancellation() As Task
        Using source As New CancellationTokenSource()
            source.Cancel()
            Dim catalog As New SelectedRepositoryCatalog({New Repository("Repo", False)})
            Await Assert.ThrowsAnyAsync(Of OperationCanceledException)(
                Function() catalog.GetRepositoriesAsync("owner", Sub(message As String) Return, source.Token)).ConfigureAwait(False)
        End Using
    End Function

    ''' <summary>
    ''' Checks that repeated progress reports and unrelated phases do not inflate transfer totals.
    ''' </summary>
    <Fact>
    Public Sub TransferTotalsDoNotSumRepeatedProgressSamples()
        Dim statistics As New TransferStatistics()
        Assert.False(statistics.ReportedBytes.HasValue)
        statistics.Observe(New GitTransfer("Receiving objects", 20, "1.00 MiB", ""))
        statistics.Observe(New GitTransfer("Receiving objects", 100, "2.00 MiB", ""))
        statistics.Observe(New GitTransfer("Receiving objects", 100, "2.00 MiB", ""))
        statistics.Observe(New GitTransfer("Resolving deltas", 100, "2.00 MiB", ""))
        statistics.EndTransfer()
        statistics.Observe(New GitTransfer("Receiving objects", 100, "512 KiB", ""))
        Assert.Equal(2621440R, statistics.ReportedBytes.GetValueOrDefault())
        statistics.Reset()
        Assert.False(statistics.ReportedBytes.HasValue)
    End Sub

    ''' <summary>
    ''' Checks conversion of Git-reported decimal and binary units to bytes.
    ''' </summary>
    ''' <param name="text">
    ''' The text to parse or display.
    ''' </param>
    ''' <param name="expected">
    ''' The expected parsed value or argument string.
    ''' </param>
    <Theory>
    <InlineData("1.5 MiB", 1572864R)>
    <InlineData("1.5 MB", 1500000R)>
    <InlineData("12 bytes", 12R)>
    Public Sub ParsesGitSizeUnitsWithoutCultureDependentConversion(text As String, expected As Double)
        Dim bytes As Double
        Assert.True(TransferStatistics.TryReadBytes(text, bytes))
        Assert.Equal(expected, bytes)
    End Sub
End Class

#End Region
