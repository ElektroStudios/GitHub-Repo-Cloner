#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Globalization
Imports System.IO
Imports System.Net.Http
Imports System.Threading

Imports GitHub_Repo_Cloner.Core
Imports GitHub_Repo_Cloner.UI

#End Region

#Region " RepositoryDialog "

''' <summary>
''' Displays an explicit selection or terminal batch outcomes.
''' </summary>
Friend NotInheritable Class RepositoryDialog

    ''' <summary>
    ''' The validated GitHub account represented by the dialog.
    ''' </summary>
    Private ReadOnly ownerName As String

    ''' <summary>
    ''' The destination root associated with this selection or batch.
    ''' </summary>
    Private ReadOnly root As String

    ''' <summary>
    ''' Case-insensitive set of selected repository names, including hidden filtered rows.
    ''' </summary>
    Private ReadOnly checkedNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' The catalog entries or terminal results displayed by the dialog.
    ''' </summary>
    Private ReadOnly entries As New List(Of Repository)()

    ''' <summary>
    ''' The terminal outcomes indexed by repository name.
    ''' </summary>
    Private ReadOnly results As New Dictionary(Of String, RepositoryResult)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' The cancellation source owned by the catalog dialog.
    ''' </summary>
    Private ReadOnly cancellation As New CancellationTokenSource()

    ''' <summary>
    ''' Indicates whether the dialog is displaying results instead of selection controls.
    ''' </summary>
    Private ReadOnly resultMode As Boolean

    ''' <summary>
    ''' The previous explicit selection, if one exists.
    ''' </summary>
    Private ReadOnly initialSelection As IReadOnlyList(Of Repository)

    ''' <summary>
    ''' Indicates that asynchronous catalog discovery is in progress.
    ''' </summary>
    Private loading As Boolean

    ''' <summary>
    ''' Suppresses item-check notifications during list reconstruction.
    ''' </summary>
    Private rebuilding As Boolean

    ''' <summary>
    ''' Indicates that closure is deferred until catalog cancellation completes.
    ''' </summary>
    Private closePending As Boolean

    ''' <summary>
    ''' Indicates that the initial list is available.
    ''' </summary>
    Private loaded As Boolean

    ''' <summary>
    ''' The last applied fork eligibility filter.
    ''' </summary>
    Private previousForks As Boolean

    ''' <summary>
    ''' The last applied archive eligibility filter.
    ''' </summary>
    Private previousArchived As Boolean

    ''' <summary>
    ''' The sorted column index.
    ''' </summary>
    Private sortColumn As Integer

    ''' <summary>
    ''' Whether the current sort is ascending.
    ''' </summary>
    Private ascending As Boolean = True

    ''' <summary>
    ''' Gets whether forked repositories are included.
    ''' </summary>
    ''' <value>
    ''' Whether forked repositories are eligible for selection.
    ''' </value>
    Friend ReadOnly Property IncludeForks As Boolean
        Get
            Return Me.ForksInput.Checked
        End Get
    End Property

    ''' <summary>
    ''' Gets whether archived repositories are included.
    ''' </summary>
    ''' <value>
    ''' Whether archived repositories are eligible for selection.
    ''' </value>
    Friend ReadOnly Property IncludeArchived As Boolean
        Get
            Return Me.ArchivedInput.Checked
        End Get
    End Property

    ''' <summary>
    ''' Applies the shared dark nonclient appearance.
    ''' </summary>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        WindowsPresentation.ApplyDarkTitleBar(Me.Handle)
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the <see cref="RepositoryDialog"/> class.
    ''' </summary>
    Public Sub New()
        Me.InitializeComponent()
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the <see cref="RepositoryDialog"/> class.
    ''' </summary>
    ''' <param name="options">
    ''' The validated batch options.
    ''' </param>
    ''' <param name="selection">
    ''' The optional explicit subset of repositories.
    ''' </param>
    ''' <param name="outcomes">
    ''' The terminal results to display, or Nothing for selection mode.
    ''' </param>
    Friend Sub New(options As CloneOptions, selection As IReadOnlyList(Of Repository), Optional outcomes As IReadOnlyList(Of RepositoryResult) = Nothing)
        Me.New()
        ButtonGlyphs.Attach(Me.SelectAllButton, "SelectAll")
        ButtonGlyphs.Attach(Me.SelectNoneButton, "ClearAll")
        ButtonGlyphs.Attach(Me.InvertButton, "Invert")
        ButtonGlyphs.Attach(Me.OpenGitHubButton, "ExternalLink")
        ButtonGlyphs.Attach(Me.OpenFolderButton, "Folder")
        ButtonGlyphs.Attach(Me.ApplyButton, "Confirm")
        ButtonGlyphs.Attach(Me.CloseButton, "Cancel")
        Me.CancelButton = Me.CloseButton
        Me.CloseButton.DialogResult = DialogResult.None
        Me.ownerName = options.Owner
        Me.root = options.DirectoryPath
        Me.initialSelection = selection
        Me.ForksInput.Checked = options.IncludeForks
        Me.ArchivedInput.Checked = options.IncludeArchived
        Me.previousForks = Me.ForksInput.Checked
        Me.previousArchived = Me.ArchivedInput.Checked
        Me.ForksInput.Enabled = False
        Me.ArchivedInput.Enabled = False
        Me.CloseButton.Text = "Cancel"
        Me.resultMode = outcomes IsNot Nothing
        If Me.resultMode Then
            Me.Text = "Batch results"
            Me.CloseButton.Text = "Close"
            Me.ForksInput.Visible = False
            Me.ArchivedInput.Visible = False
            Me.SearchLabel.Text = "Search repository name:"
            Me.SearchHelp.Visible = False
            Me.StatusColumn.Text = "Result"
            Me.DescriptionColumn.Text = "Details"
            Me.RepositoryList.CheckBoxes = False
            Me.SelectAllButton.Visible = False
            Me.SelectNoneButton.Visible = False
            Me.InvertButton.Visible = False
            Me.ApplyButton.Visible = False
            For Each outcome As RepositoryResult In outcomes
                Me.entries.Add(outcome.Repository)
                Me.results(outcome.Repository.Name) = outcome
            Next
        End If
        Me.OpenGitHubButton.Enabled = False
        Me.OpenFolderButton.Enabled = False
        Me.ApplyButton.Enabled = False
        Me.SelectAllButton.Enabled = False
        Me.SelectNoneButton.Enabled = False
        Me.InvertButton.Enabled = False
    End Sub

    ''' <summary>
    ''' Returns the checked repositories in catalog order, including hidden filtered entries.
    ''' </summary>
    ''' <returns>
    ''' The read-only list of checked repositories in catalog order.
    ''' </returns>
    Friend Function GetSelection() As IReadOnlyList(Of Repository)
        Return Me.entries.Where(Function(item As Repository) Me.IsEligible(item) AndAlso Me.checkedNames.Contains(item.Name)).ToList().AsReadOnly()
    End Function

    ''' <summary>
    ''' Loads the eligible catalog asynchronously or populates existing batch results.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Async Sub RepositoryDialog_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            If Me.resultMode Then
                Me.loaded = True
                Me.Rebuild()
                Return
            End If
            Me.loading = True
            Me.SummaryLabel.Text = "Reading GitHub repository catalog…"
            Using handler As New HttpClientHandler With {.AllowAutoRedirect = False},
                  client As New HttpClient(handler, disposeHandler:=False) With {.Timeout = TimeSpan.FromSeconds(30), .MaxResponseContentBufferSize = 8 * 1024 * 1024}
                Dim catalog As New GitHubCatalog(client, If(TokenStore.Current.ReadSaved(), Environment.GetEnvironmentVariable("GITHUB_TOKEN")))
                Dim messages As IProgress(Of String) = New Progress(Of String)(Sub(message As String)
                                                                                   If Me.loading AndAlso Not Me.loaded AndAlso Not Me.closePending Then Me.SummaryLabel.Text = message
                                                                               End Sub)
                ' Catalog work runs off the UI thread. All control access below must resume on the UI thread.
                Dim found As IReadOnlyList(Of Repository) = Await Task.Run(Function() catalog.GetRepositoriesAsync(Me.ownerName, Sub(message As String) messages.Report(message), Me.cancellation.Token), Me.cancellation.Token).ConfigureAwait(True)
                Me.cancellation.Token.ThrowIfCancellationRequested()
                Dim prior As HashSet(Of String) = If(Me.initialSelection Is Nothing, Nothing, New HashSet(Of String)(Me.initialSelection.Select(Function(item As Repository) item.Name), StringComparer.OrdinalIgnoreCase))
                For Each item As Repository In found
                    Me.entries.Add(item)
                    If Me.IsEligible(item) AndAlso (prior Is Nothing OrElse prior.Contains(item.Name)) Then Me.checkedNames.Add(item.Name)
                Next
            End Using
            Me.loaded = True
            Me.ForksInput.Enabled = True
            Me.ArchivedInput.Enabled = True
            Me.SelectAllButton.Enabled = True
            Me.SelectNoneButton.Enabled = True
            Me.InvertButton.Enabled = True
            Me.Rebuild()
        Catch ex As OperationCanceledException When Me.cancellation.IsCancellationRequested
            Me.SummaryLabel.Text = "Canceled."
        Catch ex As Exception
            Me.loaded = False
            Me.RepositoryList.Enabled = False
            Me.ApplyButton.Enabled = False
            Me.ForksInput.Enabled = False
            Me.ArchivedInput.Enabled = False
            Me.SelectAllButton.Enabled = False
            Me.SelectNoneButton.Enabled = False
            Me.InvertButton.Enabled = False
            Me.OpenGitHubButton.Enabled = False
            Me.OpenFolderButton.Enabled = False
            Me.loading = False
            Dim operation As String = If(Me.resultMode, "Could not display batch results.", "Could not load the repository catalog.")
            Dim details As String = WindowsPresentation.DescribeException(ex)
            Me.SummaryLabel.Text = operation
            MessageBox.Show(Me, $"{operation}{Environment.NewLine}{Environment.NewLine}{details}",
                            Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.loading = False
            If Me.closePending Then Me.Close()
        End Try
    End Sub

    ''' <summary>
    ''' Cancels catalog discovery and defers closure until the operation finishes.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub RepositoryDialog_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Me.loading Then
            e.Cancel = True
            Me.closePending = True
            Me.cancellation.Cancel()
        End If
    End Sub

    ''' <summary>
    ''' Disposes the catalog cancellation source owned by this dialog.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub RepositoryDialog_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        Me.cancellation.Dispose()
    End Sub

    ''' <summary>
    ''' Reconstructs visible rows without changing the underlying selection.
    ''' </summary>
    Private Sub Rebuild()
        Me.rebuilding = True
        Me.OpenGitHubButton.Enabled = False
        Me.OpenFolderButton.Enabled = False
        Dim selectedName As String = If(Me.RepositoryList.SelectedItems.Count = 1, Me.RepositoryList.SelectedItems(0).Text, Nothing)
        Me.RepositoryList.BeginUpdate()
        Try
            Me.RepositoryList.ListViewItemSorter = Nothing
            Me.RepositoryList.Items.Clear()
            Dim filter As String = Me.SearchInput.Text.Trim()
            For Each item As Repository In Me.entries
                If Not Me.resultMode AndAlso Not Me.IsEligible(item) Then Continue For
#If NETCOREAPP Then
                If filter.Length > 0 AndAlso (Not item.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)) Then
#Else
                If filter.Length > 0 AndAlso item.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 Then
#End If
#If NETCOREAPP Then
                    If Me.resultMode OrElse ((Not item.Description.Contains(filter, StringComparison.OrdinalIgnoreCase)) AndAlso
                        (Not item.Language.Contains(filter, StringComparison.OrdinalIgnoreCase))) Then Continue For
#Else
                    If Me.resultMode OrElse (item.Description.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 AndAlso
                        item.Language.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) Then Continue For
#End If
                End If
                Dim kind As String = If(item.IsFork, If(item.IsArchived, "Archived fork", "Fork"), If(item.IsArchived, "Archived", "Original"))
                Dim status As String = "Not present"
                Dim description As String = item.Description
                If Me.resultMode Then
                    status = Me.results(item.Name).Outcome.ToString()
                    description = Me.results(item.Name).Message
                ElseIf CloneBatch.IsSafeRepositoryName(item.Name) Then
                    Dim localPath As String = Path.Combine(Me.root, item.Name)
                    If Directory.Exists(localPath) Then
                        status = "Folder exists"
                    ElseIf File.Exists(localPath) Then
                        status = "File exists"
                    End If
                End If
                Dim row As New ListViewItem(New String() {item.Name, item.Language, WindowsPresentation.FormatBytes(CDec(item.SizeKiB) * 1024D),
                    item.Stars.ToString("N0"), FormatPushDate(item.PushedAt), kind, status, description}) With {
                    .Tag = item, .Checked = Me.checkedNames.Contains(item.Name), .ToolTipText = description}
                Me.RepositoryList.Items.Add(row)
                If String.Equals(item.Name, selectedName, StringComparison.OrdinalIgnoreCase) Then row.Selected = True
            Next
            Me.RepositoryList.ListViewItemSorter = New RepositoryComparer(Me.sortColumn, Me.ascending)
            Me.RepositoryList.SetSortIndicator(Me.sortColumn, Me.ascending)
        Finally
            Me.RepositoryList.EndUpdate()
            Me.rebuilding = False
        End Try
        Me.UpdateSummary()
        Me.UpdateRowActions()
    End Sub

    ''' <summary>
    ''' Refreshes the selected count and approximate repository size, or the result count.
    ''' </summary>
    Private Sub UpdateSummary()
        If Me.resultMode Then
            Me.SummaryLabel.Text = $"Showing {Me.RepositoryList.Items.Count:N0} of {Me.entries.Count:N0} repository results"
        Else
            Dim size As Decimal = 0D
            Dim eligibleCount As Integer = 0
            For Each item As Repository In Me.entries
                If Not Me.IsEligible(item) Then Continue For
                eligibleCount += 1
                If Me.checkedNames.Contains(item.Name) Then size += CDec(item.SizeKiB) * 1024D
            Next
            Dim countText As String = $"{Me.checkedNames.Count:N0} of {eligibleCount:N0} repositories selected"
            If Me.RepositoryList.Items.Count <> eligibleCount Then countText = $"{countText} · Showing {Me.RepositoryList.Items.Count:N0}"
            Me.SummaryLabel.Text = $"{countText}{Environment.NewLine}Estimated total repository size: {WindowsPresentation.FormatBytes(size)}"
            Me.ApplyButton.Enabled = Me.loaded
        End If
    End Sub

    ''' <summary>
    ''' Updates the persistent selection from a user-driven checkbox change.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub RepositoryList_ItemChecked(sender As Object, e As ItemCheckedEventArgs) Handles RepositoryList.ItemChecked
        If Me.rebuilding OrElse Me.resultMode OrElse Not Me.loaded Then Return
        Dim item As Repository = DirectCast(e.Item.Tag, Repository)
        If e.Item.Checked Then
            Me.checkedNames.Add(item.Name)
        Else
            Me.checkedNames.Remove(item.Name)
        End If
        Me.UpdateSummary()
    End Sub

    ''' <summary>
    ''' Rebuilds the visible repository list using the current search text.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub SearchInput_TextChanged(sender As Object, e As EventArgs) Handles SearchInput.TextChanged
        If Me.loaded Then Me.Rebuild()
    End Sub

    ''' <summary>
    ''' Applies a bulk checkbox command to all eligible repositories.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub SelectionCommand(sender As Object, e As EventArgs) Handles SelectAllButton.Click, SelectNoneButton.Click, InvertButton.Click
        If Not Me.loaded OrElse Me.resultMode Then Return
        For Each item As Repository In Me.entries
            If Not Me.IsEligible(item) Then Continue For
            If sender Is Me.SelectNoneButton OrElse (sender Is Me.InvertButton AndAlso Me.checkedNames.Contains(item.Name)) Then
                Me.checkedNames.Remove(item.Name)
            Else
                Me.checkedNames.Add(item.Name)
            End If
        Next
        Me.rebuilding = True
        Me.RepositoryList.BeginUpdate()
        Try
            For Each row As ListViewItem In Me.RepositoryList.Items
                row.Checked = Me.checkedNames.Contains(DirectCast(row.Tag, Repository).Name)
            Next
        Finally
            Me.RepositoryList.EndUpdate()
            Me.rebuilding = False
        End Try
        Me.UpdateSummary()
    End Sub

    ''' <summary>
    ''' Enables row actions when a safe repository is selected.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub RepositoryList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RepositoryList.SelectedIndexChanged
        If Not Me.rebuilding Then Me.UpdateRowActions()
    End Sub

    ''' <summary>
    ''' Updates available actions for the current row without changing its selection.
    ''' </summary>
    Private Sub UpdateRowActions()
        Me.OpenGitHubButton.Enabled = False
        Me.OpenFolderButton.Enabled = False
        If Me.RepositoryList.SelectedItems.Count <> 1 Then Return
        Dim item As Repository = DirectCast(Me.RepositoryList.SelectedItems(0).Tag, Repository)
        If Not CloneBatch.IsSafeRepositoryName(item.Name) Then Return
        Me.OpenGitHubButton.Enabled = True
        Me.OpenFolderButton.Enabled = Directory.Exists(Path.Combine(Me.root, item.Name))
    End Sub

    ''' <summary>
    ''' Opens the selected repository URL or existing local directory through the Windows shell.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub OpenSelected(sender As Object, e As EventArgs) Handles OpenGitHubButton.Click, OpenFolderButton.Click
        If Me.RepositoryList.SelectedItems.Count <> 1 Then Return
        Dim item As Repository = DirectCast(Me.RepositoryList.SelectedItems(0).Tag, Repository)
        If Not CloneBatch.IsSafeRepositoryName(item.Name) Then Return
        Dim destination As String = If(sender Is Me.OpenGitHubButton, $"https://github.com/{Me.ownerName}/{Uri.EscapeDataString(item.Name)}", Path.Combine(Me.root, item.Name))
        Try
            If sender Is Me.OpenFolderButton AndAlso Not Directory.Exists(destination) Then
                Me.OpenFolderButton.Enabled = False
                MessageBox.Show(Me, $"The local folder for '{item.Name}' does not exist or is unavailable.{Environment.NewLine}{Environment.NewLine}Expected location:{Environment.NewLine}{destination}",
                                "Cannot open local folder", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Using process As Process = Process.Start(New ProcessStartInfo(destination) With {.UseShellExecute = True})
            End Using
        Catch ex As Exception
            Dim action As String = If(sender Is Me.OpenFolderButton, "open the local folder", "open the repository on GitHub")
            MessageBox.Show(Me, $"Could not {action} for '{item.Name}'.{Environment.NewLine}{Environment.NewLine}{ex.Message}",
                            "Cannot open repository", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Accepts the explicit selection, including an empty selection.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub ApplyButton_Click(sender As Object, e As EventArgs) Handles ApplyButton.Click
        If Me.loaded Then Me.DialogResult = DialogResult.OK
    End Sub

    ''' <summary>
    ''' Requests closure of the repository dialog.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

    ''' <summary>
    ''' Determines whether a repository matches the current category options.
    ''' </summary>
    ''' <param name="item">
    ''' The repository to evaluate.
    ''' </param>
    ''' <returns>
    ''' True when both category filters permit the repository.
    ''' </returns>
    Private Function IsEligible(item As Repository) As Boolean
        Return (Me.ForksInput.Checked OrElse Not item.IsFork) AndAlso (Me.ArchivedInput.Checked OrElse Not item.IsArchived)
    End Function

    ''' <summary>
    ''' Updates category eligibility without resetting unrelated checked repositories.
    ''' </summary>
    ''' <param name="sender">
    ''' The changed category checkbox.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub CategoryChanged(sender As Object, e As EventArgs) Handles ForksInput.CheckedChanged, ArchivedInput.CheckedChanged
        If Not Me.loaded OrElse Me.resultMode Then Return
        For Each item As Repository In Me.entries
            Dim wasEligible As Boolean = (Me.previousForks OrElse Not item.IsFork) AndAlso (Me.previousArchived OrElse Not item.IsArchived)
            If Not Me.IsEligible(item) Then
                Me.checkedNames.Remove(item.Name)
            ElseIf Not wasEligible Then
                Me.checkedNames.Add(item.Name)
            End If
        Next
        Me.previousForks = Me.ForksInput.Checked
        Me.previousArchived = Me.ArchivedInput.Checked
        Me.Rebuild()
    End Sub

    ''' <summary>
    ''' Parses a GitHub timestamp for chronological sorting.
    ''' </summary>
    ''' <param name="value">
    ''' The API timestamp.
    ''' </param>
    ''' <returns>
    ''' The parsed instant, or Nothing when unavailable.
    ''' </returns>
    Private Shared Function ParsePushDate(value As String) As DateTimeOffset?
        Dim parsed As DateTimeOffset
        If DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, parsed) Then Return parsed
        Return Nothing
    End Function

    ''' <summary>
    ''' Formats the last push as a readable date and local time.
    ''' </summary>
    ''' <param name="value">
    ''' The API timestamp.
    ''' </param>
    ''' <returns>
    ''' The local date and time, or a dash when unavailable.
    ''' </returns>
    Private Shared Function FormatPushDate(value As String) As String
        Dim parsed As DateTimeOffset? = ParsePushDate(value)
        Return If(parsed.HasValue, parsed.GetValueOrDefault().ToLocalTime().ToString("dd MMM yyyy, HH:mm", CultureInfo.GetCultureInfo("en-US")), "—")
    End Function

    ''' <summary>
    ''' Sorts the clicked column and reverses the order on a repeated click.
    ''' </summary>
    ''' <param name="sender">
    ''' The repository list.
    ''' </param>
    ''' <param name="e">
    ''' The clicked column.
    ''' </param>
    Private Sub RepositoryList_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles RepositoryList.ColumnClick
        If Me.sortColumn = e.Column Then
            Me.ascending = Not Me.ascending
        Else
            Me.sortColumn = e.Column
            Me.ascending = True
        End If
        Me.RepositoryList.BeginUpdate()
        Try
            Me.RepositoryList.ListViewItemSorter = New RepositoryComparer(Me.sortColumn, Me.ascending)
            Me.RepositoryList.SetSortIndicator(Me.sortColumn, Me.ascending)
        Finally
            Me.RepositoryList.EndUpdate()
        End Try
    End Sub

    ''' <summary>
    ''' Sorts text naturally and numeric and temporal columns by their underlying values.
    ''' </summary>
    Private NotInheritable Class RepositoryComparer
        Implements System.Collections.IComparer

        ''' <summary>
        ''' The active column.
        ''' </summary>
        Private ReadOnly column As Integer

        ''' <summary>
        ''' The requested ascending order.
        ''' </summary>
        Private ReadOnly ascending As Boolean

        ''' <summary>
        ''' Initializes a new instance of the <see cref="RepositoryComparer"/> class.
        ''' </summary>
        ''' <param name="column">
        ''' The column index.
        ''' </param>
        ''' <param name="ascending">
        ''' Whether to sort ascending.
        ''' </param>
        Public Sub New(column As Integer, ascending As Boolean)
            Me.column = column
            Me.ascending = ascending
        End Sub

        ''' <summary>
        ''' Compares two repository rows.
        ''' </summary>
        ''' <param name="x">
        ''' The first row.
        ''' </param>
        ''' <param name="y">
        ''' The second row.
        ''' </param>
        ''' <returns>
        ''' A negative, zero or positive comparison result.
        ''' </returns>
        Public Function Compare(x As Object, y As Object) As Integer Implements System.Collections.IComparer.Compare
            Dim left As ListViewItem = DirectCast(x, ListViewItem)
            Dim right As ListViewItem = DirectCast(y, ListViewItem)
            Dim first As Repository = DirectCast(left.Tag, Repository)
            Dim second As Repository = DirectCast(right.Tag, Repository)
            Dim comparison As Integer
            Select Case Me.column
                Case 2
                    comparison = first.SizeKiB.CompareTo(second.SizeKiB)
                Case 3
                    comparison = first.Stars.CompareTo(second.Stars)
                Case 4
                    comparison = Nullable.Compare(Of DateTimeOffset)(RepositoryDialog.ParsePushDate(first.PushedAt), RepositoryDialog.ParsePushDate(second.PushedAt))
                Case Else
                    comparison = WindowsPresentation.StrCmpLogicalW(left.SubItems(Me.column).Text, right.SubItems(Me.column).Text)
            End Select
            If comparison = 0 Then comparison = WindowsPresentation.StrCmpLogicalW(first.Name, second.Name)
            If comparison = 0 Then comparison = StringComparer.Ordinal.Compare(first.Name, second.Name)
            Return If(Me.ascending, Math.Sign(comparison), -Math.Sign(comparison))
        End Function
    End Class
End Class

#End Region
