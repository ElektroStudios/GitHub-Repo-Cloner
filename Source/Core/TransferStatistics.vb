#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Globalization
Imports System.Text.RegularExpressions

#End Region

#Region " TransferStatistics "

''' <summary>
''' Accumulates the reported transfer sizes without counting repeated Git progress samples.
''' </summary>
Public NotInheritable Class TransferStatistics

    ''' <summary>
    ''' Recognizes the numeric transfer sizes and units reported by Git.
    ''' </summary>
    Private Shared ReadOnly SizePattern As New Regex("\A(?<value>[0-9]+(?:\.[0-9]+)?)\s*(?<unit>bytes?|[KMGT]i?B)\z", RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30))

    ''' <summary>
    ''' The sum of completed reported receive sample groups.
    ''' </summary>
    Private completed As Double

    ''' <summary>
    ''' The greatest observed cumulative size in the active sample group.
    ''' </summary>
    Private latest As Double

    ''' <summary>
    ''' Indicates whether Git has supplied at least one usable transfer size.
    ''' </summary>
    Private known As Boolean

    ''' <summary>
    ''' The percentage of the last usable receiving-objects sample.
    ''' </summary>
    Private lastPercent As Integer = -1

    ''' <summary>
    ''' Initializes a new instance of the <see cref="TransferStatistics"/> class.
    ''' </summary>
    Public Sub New()
    End Sub

    ''' <summary>
    ''' Clears all transfer samples for a new batch.
    ''' </summary>
    Public Sub Reset()
        Me.completed = 0
        Me.latest = 0
        Me.known = False
        Me.lastPercent = -1
    End Sub

    ''' <summary>
    ''' Commits the current receive sample group and prepares for the next one.
    ''' </summary>
    Public Sub EndTransfer()
        Me.completed += Me.latest
        Me.latest = 0
        Me.lastPercent = -1
    End Sub

    ''' <summary>
    ''' Records a receiving-objects sample without summing repeated cumulative sizes.
    ''' </summary>
    ''' <param name="transfer">
    ''' The current Git progress sample.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' The transfer sample is Nothing.
    ''' </exception>
    Public Sub Observe(transfer As GitTransfer)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(transfer)
#Else
        If transfer Is Nothing Then Throw New ArgumentNullException(NameOf(transfer))
#End If
        If Not String.Equals(transfer.Phase, "Receiving objects", StringComparison.Ordinal) Then Return
        Dim bytes As Double
        If Not TryReadBytes(transfer.Size, bytes) Then Return
        ' A new receive phase may occur within a partial clone. A percentage reset starts a new sample group.
        If Me.lastPercent = 100 AndAlso transfer.Percent < 100 Then Me.EndTransfer()
        Me.latest = Math.Max(Me.latest, bytes)
        Me.known = True
        Me.lastPercent = transfer.Percent
    End Sub

    ''' <summary>
    ''' Gets the approximate total number of bytes reported by Git, or no value if no usable samples exist.
    ''' </summary>
    ''' <value>
    ''' The approximate total number of bytes reported by Git, or no value if no usable samples exist.
    ''' </value>
    Public ReadOnly Property ReportedBytes As Double?
        Get
            If Not Me.known Then Return Nothing
            Return Me.completed + Me.latest
        End Get
    End Property

    ''' <summary>
    ''' Parses a Git-reported size in invariant culture and converts its unit to bytes.
    ''' </summary>
    ''' <param name="text">
    ''' The text to parse or display.
    ''' </param>
    ''' <param name="bytes">
    ''' Receives the converted byte count when parsing succeeds.
    ''' </param>
    ''' <returns>
    ''' True if the text is a supported finite size; otherwise, False.
    ''' </returns>
    Friend Shared Function TryReadBytes(text As String, ByRef bytes As Double) As Boolean
        bytes = 0
        If String.IsNullOrEmpty(text) Then Return False
        Dim match As Match = SizePattern.Match(text)
        Dim value As Double
        If Not match.Success OrElse Not Double.TryParse(match.Groups("value").Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, value) Then Return False
        Dim unit As String = match.Groups("unit").Value.ToUpperInvariant()
        Dim power As Integer
        Select Case unit(0)
            Case "K"c : power = 1
            Case "M"c : power = 2
            Case "G"c : power = 3
            Case "T"c : power = 4
            Case Else : power = 0
        End Select
#If NETCOREAPP Then
        bytes = value * Math.Pow(If(unit.Contains("I", StringComparison.Ordinal), 1024, 1000), power)
#Else
        bytes = value * Math.Pow(If(unit.IndexOf("I", StringComparison.Ordinal) >= 0, 1024, 1000), power)
#End If
        Return Not Double.IsInfinity(bytes) AndAlso Not Double.IsNaN(bytes)
    End Function
End Class

#End Region
