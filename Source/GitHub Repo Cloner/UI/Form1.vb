Option Strict On
Option Explicit On
Option Infer Off

Imports System.IO
Imports System.Net.Http
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading
Imports GitHub_Repo_Cloner.Core
Imports GitHub_Repo_Cloner.UI

''' <summary>
''' The batch clone controls and the live activity dashboard.
''' </summary>
Public Class Form1

    ''' <summary>
    ''' The foreground color used for ordinary status messages.
    ''' </summary>
    Private Shared ReadOnly DefaultStatus As Color = Color.FromArgb(139, 148, 158)

    ''' <summary>
    ''' The foreground color used for successful batch completion.
    ''' </summary>
    Private Shared ReadOnly SuccessStatus As Color = Color.FromArgb(63, 185, 80)

    ''' <summary>
    ''' The foreground color used for warnings and cancellation.
    ''' </summary>
    Private Shared ReadOnly WarningStatus As Color = Color.FromArgb(210, 153, 34)

    ''' <summary>
    ''' The foreground color used for errors.
    ''' </summary>
    Private Shared ReadOnly FailureStatus As Color = Color.FromArgb(248, 81, 73)

    ''' <summary>
    ''' The URL of the application's GitHub project.
    ''' </summary>
    Private Const RepositoryUrl As String = "https://github.com/ElektroStudios/GitHub-Repo-Cloner"

    ''' <summary>
    ''' The cancellation source owned by the active batch, or Nothing while idle.
    ''' </summary>
    Private activeCancellation As CancellationTokenSource

    ''' <summary>
    ''' The progress buffer associated with the active batch, or Nothing while idle.
    ''' </summary>
    Private progress As ProgressBuffer

    ''' <summary>
    ''' The task representing the current batch, or Nothing while idle.
    ''' </summary>
    Private activeRun As Task

    ''' <summary>
    ''' Indicates whether a cancellation confirmation is already being displayed.
    ''' </summary>
    Private stopPromptOpen As Boolean

    ''' <summary>
    ''' Indicates whether the main window should close after the active batch finishes cleanup.
    ''' </summary>
    Private closeRequested As Boolean

    ''' <summary>
    ''' The current repository name tracked by the progress display.
    ''' </summary>
    Private repository As String

    ''' <summary>
    ''' The current Git phase tracked by the progress display.
    ''' </summary>
    Private phase As String

    ''' <summary>
    ''' The latest reported percentage of the current Git phase.
    ''' </summary>
    Private percent As Integer

    ''' <summary>
    ''' The latest nonempty Git-reported transfer size for the current attempt.
    ''' </summary>
    Private receivedSize As String

    ''' <summary>
    ''' The latest nonempty Git-reported transfer rate for the current attempt.
    ''' </summary>
    Private rate As String

    ''' <summary>
    ''' The current non-secret batch preferences.
    ''' </summary>
    Private preferences As New BatchPreferences()

    ''' <summary>
    ''' The applied repository selection; Nothing represents the initial selection of every eligible repository.
    ''' </summary>
    Private selectedRepositories As IReadOnlyList(Of Repository)

    ''' <summary>
    ''' The validated account associated with the explicit selection.
    ''' </summary>
    Private selectionOwner As String

    ''' <summary>
    ''' The terminal outcomes retained from the most recent batch.
    ''' </summary>
    Private lastResults As IReadOnlyList(Of RepositoryResult)

    ''' <summary>
    ''' The validated account, destination and filters of the most recent batch.
    ''' </summary>
    Private lastOptions As CloneOptions

    ''' <summary>
    ''' The configuration snapshot used by the most recent batch and its failed-only retry.
    ''' </summary>
    Private lastPreferences As BatchPreferences

    ''' <summary>
    ''' Measures elapsed time for the current batch.
    ''' </summary>
    Private ReadOnly elapsed As New Stopwatch()

    ''' <summary>
    ''' Accumulates Git-reported receive samples for the current batch.
    ''' </summary>
    Private ReadOnly statistics As New TransferStatistics()

    ''' <summary>
    ''' Draws a subtle border around the main dashboard sections using the existing button border color.
    ''' </summary>
    ''' <param name="sender">
    ''' The panel being painted.
    ''' </param>
    ''' <param name="e">
    ''' The current paint event data.
    ''' </param>
    Private Sub DashboardPanel_Paint(sender As Object, e As PaintEventArgs) Handles OptionsPanel.Paint, ProgressPanel.Paint, ActivityPanel.Paint
        Dim panel As Panel = DirectCast(sender, Panel)
        Dim bounds As Rectangle = panel.ClientRectangle
        If bounds.Width > 0 AndAlso bounds.Height > 0 Then
            ControlPaint.DrawBorder(e.Graphics, bounds, Me.BrowseButton.FlatAppearance.BorderColor, ButtonBorderStyle.Solid)
        End If
    End Sub

    ''' <summary>
    ''' Invalidates dashboard section borders after their bounds change.
    ''' </summary>
    ''' <param name="sender">
    ''' The resized panel.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub DashboardPanel_SizeChanged(sender As Object, e As EventArgs) Handles OptionsPanel.SizeChanged, ProgressPanel.SizeChanged, ActivityPanel.SizeChanged
        DirectCast(sender, Panel).Invalidate()
    End Sub

    ''' <summary>
    ''' Initializes the dashboard, GitHub icon, default destination, preferences and notification icon.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    '''
    ''' <exception cref="InvalidOperationException">
    ''' The embedded GitHub project icon cannot be found.
    ''' </exception>
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = $"GitHub Repo Cloner {My.Application.Info.Version.ToString(3)}"
        ButtonGlyphs.Attach(Me.TokenButton, "Key")
        ButtonGlyphs.Attach(Me.SelectionButton, "Repositories")
        ButtonGlyphs.Attach(Me.AdvancedButton, "Options")
        ButtonGlyphs.Attach(Me.ResultsButton, "Results")
        ButtonGlyphs.Attach(Me.RetryButton, "Retry")
        ButtonGlyphs.Attach(Me.ExportLogButton, "Export")
        ButtonGlyphs.Attach(Me.BrowseButton, "Folder")
        ButtonGlyphs.Attach(Me.StartButton, "Clone")
        ButtonGlyphs.Attach(Me.CancelRunButton, "Stop")

        Using source As Stream = GetType(Form1).Assembly.GetManifestResourceStream("GitHub_Repo_Cloner.GitHub_Invertocat_White.png")
            If source Is Nothing Then Throw New InvalidOperationException("The GitHub project icon is missing.")
            Using original As Image = Image.FromStream(source)
                Me.RepositoryButton.SetIcon(original)
            End Using
        End Using

        Dim documents As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments, Environment.SpecialFolderOption.DoNotVerify)
        If documents.Length = 0 Then
            Dim profile As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.DoNotVerify)
            If profile.Length > 0 Then documents = Path.Combine(profile, "Documents")
        End If
        If documents.Length > 0 Then Me.DestinationInput.Text = Path.Combine(documents, "GitHub")

        Me.CompletionNotification.Icon = Me.Icon
        Me.CompletionNotification.Text = "GitHub Repo Cloner"
        Try
            Me.preferences.Remember = ConfigurationStore.IsRememberEnabled()
            If Me.preferences.Remember Then
                Dim saved As BatchPreferences = ConfigurationStore.ReadLast()
                If saved IsNot Nothing Then Me.ApplyPreferences(saved)
            End If
        Catch ex As Exception
            Me.SetStatus($"Could not restore settings: {ex.Message}", WarningStatus)
        End Try

        Me.UpdateSelectionSummary()
    End Sub

    ''' <summary>
    ''' Applies the dark title bar whenever the native window is created.
    ''' </summary>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        WindowsPresentation.ApplyDarkTitleBar(Me.Handle)
    End Sub

    ''' <summary>
    ''' Requests the native dark visual style whenever the activity log creates its window handle.
    ''' </summary>
    ''' <param name="sender">
    ''' The activity log control.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub ActivityLog_HandleCreated(sender As Object, e As EventArgs) Handles ActivityLog.HandleCreated
        WindowsPresentation.RequestDarkScrollBarTheme(DirectCast(sender, RichTextBox).Handle)
    End Sub

    ''' <summary>
    ''' Sends a Unicode Windows message synchronously to a native window.
    ''' </summary>
    ''' <param name="window">
    ''' The native window handle receiving the message.
    ''' </param>
    ''' <param name="message">
    ''' The Windows message identifier.
    ''' </param>
    ''' <param name="wParam">
    ''' The pointer-sized message-specific first parameter.
    ''' </param>
    ''' <param name="text">
    ''' The Unicode string passed as the message-specific second parameter.
    ''' </param>
    ''' <returns>
    ''' The native message result, whose meaning depends on the message identifier.
    ''' </returns>
    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(window As IntPtr, message As Integer, wParam As IntPtr, text As String) As IntPtr
    End Function

    ''' <summary>
    ''' Sets the native cue banner when the username editor creates or recreates its window handle.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data supplied by WinForms.
    ''' </param>
    Private Sub OwnerInput_HandleCreated(sender As Object, e As EventArgs) Handles OwnerInput.HandleCreated
        Const SetCueBanner As Integer = &H1501
        SendMessage(Me.OwnerInput.Handle, SetCueBanner, New IntPtr(1), "@Username")
    End Sub

    ''' <summary>
    ''' Opens the application's GitHub project in the default browser and reports launch errors.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data supplied by WinForms.
    ''' </param>
    Private Sub RepositoryButton_Click(sender As Object, e As EventArgs) Handles RepositoryButton.Click
        Try
            Using browser As Process = Process.Start(New ProcessStartInfo(RepositoryUrl) With {.UseShellExecute = True})
            End Using
        Catch ex As Exception When TypeOf ex Is System.ComponentModel.Win32Exception OrElse TypeOf ex Is InvalidOperationException
            MessageBox.Show(Me, $"Could not open the GitHub repository: {ex.Message}", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Displays a folder picker and applies the selected destination if confirmed.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data supplied by WinForms.
    ''' </param>
    Private Sub BrowseButton_Click(sender As Object, e As EventArgs) Handles BrowseButton.Click
        Using picker As New Ookii.Dialogs.WinForms.VistaFolderBrowserDialog With {.UseDescriptionForTitle = True, .Description = "Choose the root folder for cloned repositories.", .SelectedPath = If(Directory.Exists(Me.DestinationInput.Text), Me.DestinationInput.Text, String.Empty)}
            If picker.ShowDialog(Me) = DialogResult.OK Then Me.DestinationInput.Text = picker.SelectedPath
        End Using
    End Sub

    ''' <summary>
    ''' Displays the API token editor as an owned modal dialog.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data supplied by WinForms.
    ''' </param>
    Private Sub TokenButton_Click(sender As Object, e As EventArgs) Handles TokenButton.Click
        Using editor As New TokenDialog()
            editor.Icon = Me.Icon
            editor.ShowDialog(Me)
        End Using
    End Sub

    ''' <summary>
    ''' Creates a detached snapshot of the current non-secret input values.
    ''' </summary>
    ''' <returns>
    ''' A detached configuration object.
    ''' </returns>
    Private Function CapturePreferences() As BatchPreferences
        Return New BatchPreferences With {.Owner = Me.OwnerInput.Text, .Destination = Me.DestinationInput.Text,
            .Delay = Me.DelayInput.Value, .Forks = Me.preferences.Forks, .Archived = Me.preferences.Archived,
            .Mode = Me.preferences.Mode, .Depth = Me.preferences.Depth, .Existing = Me.preferences.Existing,
            .GitExecutable = Me.preferences.GitExecutable, .Remember = Me.preferences.Remember, .Notify = Me.preferences.Notify}
    End Function

    ''' <summary>
    ''' Applies a configuration to the main input controls and invalidates the old repository selection.
    ''' </summary>
    ''' <param name="value">
    ''' The non-secret preference object to read from or persist.
    ''' </param>
    Private Sub ApplyPreferences(value As BatchPreferences)
        Me.preferences = value
        Me.OwnerInput.Text = value.Owner
        Me.DestinationInput.Text = value.Destination
        Me.DelayInput.Value = Math.Max(Me.DelayInput.Minimum, Math.Min(Me.DelayInput.Maximum, value.Delay))
        Me.InvalidateSelection()
    End Sub

    ''' <summary>
    ''' Resets the selection for a different account to all eligible repositories.
    ''' </summary>
    Private Sub InvalidateSelection()
        Me.selectedRepositories = Nothing
        Me.selectionOwner = Nothing
        Me.StartButton.Text = "Start cloning"
        Me.SelectionButton.Text = "Browse repositories…"
        Me.UpdateSelectionSummary()
    End Sub

    ''' <summary>
    ''' Invalidates the selected subset when the account changes.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub OwnerChanged(sender As Object, e As EventArgs) Handles OwnerInput.TextChanged
        If Me.selectionOwner IsNot Nothing AndAlso String.Equals(Me.selectionOwner, Me.OwnerInput.Text.TrimStart("@"c), StringComparison.OrdinalIgnoreCase) Then Return
        Me.InvalidateSelection()
    End Sub

    ''' <summary>
    ''' Edits batch options without altering an explicit selection for the same account.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub AdvancedButton_Click(sender As Object, e As EventArgs) Handles AdvancedButton.Click
        Try
            Using dialog As New BatchOptionsDialog(Me.CapturePreferences())
                dialog.Icon = Me.Icon
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    dialog.CommitProfiles()
                    Dim value As BatchPreferences = dialog.SelectedPreferences
                    Dim previousSelection As IReadOnlyList(Of Repository) = Me.selectedRepositories
                    Dim previousOwner As String = Me.selectionOwner
                    Dim preserveSelection As Boolean = previousSelection IsNot Nothing AndAlso
                        String.Equals(previousOwner, If(value.Owner, String.Empty).TrimStart("@"c), StringComparison.OrdinalIgnoreCase)
                    If preserveSelection Then
                        value.Forks = Me.preferences.Forks
                        value.Archived = Me.preferences.Archived
                    End If
                    Me.ApplyPreferences(value)
                    If preserveSelection Then Me.SetSelection(previousOwner, previousSelection)
                    Me.SavePreferences()
                End If
            End Using
        Catch ex As Exception
            Dim details As String = WindowsPresentation.DescribeException(ex)
            Me.SetStatus($"Could not apply batch options: {details}", FailureStatus)
            MessageBox.Show(Me, $"Could not open or apply batch options.{Environment.NewLine}{Environment.NewLine}{details}",
                            "Batch options error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Associates an explicit repository subset with its validated account.
    ''' </summary>
    ''' <param name="owner">
    ''' The account name being processed.
    ''' </param>
    ''' <param name="repositories">
    ''' The repositories to retain in the explicit selection.
    ''' </param>
    Private Sub SetSelection(owner As String, repositories As IReadOnlyList(Of Repository))
        Me.selectedRepositories = repositories
        Me.selectionOwner = owner
        Me.StartButton.Text = "Start cloning"
        Me.UpdateSelectionSummary()
    End Sub

    ''' <summary>
    ''' Opens the repository browser to edit the current selection directly.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub SelectionButton_Click(sender As Object, e As EventArgs) Handles SelectionButton.Click
        Try
            Dim options As CloneOptions = CreateOptions(Me.CapturePreferences())
            Using dialog As New RepositoryDialog(options, Me.selectedRepositories)
                dialog.Icon = Me.Icon
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    Me.preferences.Forks = dialog.IncludeForks
                    Me.preferences.Archived = dialog.IncludeArchived
                    Me.SetSelection(options.Owner, dialog.GetSelection())
                    Me.SavePreferences()
                End If
            End Using
        Catch ex As Exception
            Dim details As String = WindowsPresentation.DescribeException(ex)
            Me.SetStatus($"Could not open the repository browser: {details}", FailureStatus)
            MessageBox.Show(Me, $"Could not open the repository browser.{Environment.NewLine}{Environment.NewLine}{details}",
                            "Repository browser error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Displays the current selection and prevents cloning an empty selection.
    ''' </summary>
    Private Sub UpdateSelectionSummary()
        If Me.selectedRepositories IsNot Nothing Then
            Me.SelectionSummary.Text = $"{Me.selectedRepositories.Count:N0} repositories selected for processing"
        ElseIf Me.preferences.Forks AndAlso Me.preferences.Archived Then
            Me.SelectionSummary.Text = "Repositories to process: all public repositories"
        ElseIf Not Me.preferences.Forks AndAlso Not Me.preferences.Archived Then
            Me.SelectionSummary.Text = "Repositories to process: public repositories excluding forks and archived repositories"
        ElseIf Not Me.preferences.Forks Then
            Me.SelectionSummary.Text = "Repositories to process: all public repositories except forks"
        Else
            Me.SelectionSummary.Text = "Repositories to process: all public repositories except archived repositories"
        End If
        Me.RepositoryTip.SetToolTip(Me.SelectionSummary, "Open Browse repositories to change the selection, including forks and archived repositories.")
        Me.StartButton.Enabled = Me.activeCancellation Is Nothing AndAlso (Me.selectedRepositories Is Nothing OrElse Me.selectedRepositories.Count > 0)
    End Sub

    ''' <summary>
    ''' Creates the validated core options from a configuration snapshot.
    ''' </summary>
    ''' <param name="value">
    ''' The non-secret preference object to read from or persist.
    ''' </param>
    ''' <returns>
    ''' The validated clone options.
    ''' </returns>
    Private Shared Function CreateOptions(value As BatchPreferences) As CloneOptions
        Return New CloneOptions(value.Owner, value.Destination, TimeSpan.FromSeconds(CDbl(value.Delay)), value.Forks, value.Archived, value.Existing)
    End Function

    ''' <summary>
    ''' Persists the current non-secret settings according to the remember preference.
    ''' </summary>
    Private Sub SavePreferences()
        Try
            ConfigurationStore.SaveLast(Me.CapturePreferences())
        Catch ex As Exception
            Me.SetStatus($"Could not save settings: {ex.Message}", WarningStatus)
        End Try
    End Sub

    ''' <summary>
    ''' Saves settings and hides the completion notification when the form closes.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Me.SavePreferences()
        Me.NotificationTimer.Stop()
        Me.CompletionNotification.Visible = False
    End Sub

    ''' <summary>
    ''' Hides the transient notification icon after its display interval.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub NotificationTimer_Tick(sender As Object, e As EventArgs) Handles NotificationTimer.Tick
        Me.NotificationTimer.Stop()
        Me.CompletionNotification.Visible = False
    End Sub

    ''' <summary>
    ''' Opens the terminal results using the actual last batch context.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub ResultsButton_Click(sender As Object, e As EventArgs) Handles ResultsButton.Click
        If Me.lastResults Is Nothing OrElse Me.lastOptions Is Nothing Then Return
        Try
            Using dialog As New RepositoryDialog(Me.lastOptions, Nothing, Me.lastResults)
                dialog.Icon = Me.Icon
                dialog.ShowDialog(Me)
            End Using
        Catch ex As Exception
            Dim details As String = WindowsPresentation.DescribeException(ex)
            Me.SetStatus($"Could not open batch results: {details}", FailureStatus)
            MessageBox.Show(Me, $"Could not open batch results.{Environment.NewLine}{Environment.NewLine}{details}",
                            "Batch results error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Starts a sequential retry of only the previous failed repositories using their original options.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Async Sub RetryButton_Click(sender As Object, e As EventArgs) Handles RetryButton.Click
        If Me.activeRun IsNot Nothing OrElse Me.lastResults Is Nothing OrElse Me.lastOptions Is Nothing OrElse Me.lastPreferences Is Nothing Then Return
        Dim failed As IReadOnlyList(Of Repository) = Me.lastResults.Where(Function(item As RepositoryResult) item.Outcome = RepositoryOutcome.Failed).
            Select(Function(item As RepositoryResult) item.Repository).ToList().AsReadOnly()
        If failed.Count = 0 Then Return
        If MessageBox.Show(Me, $"Retry {failed.Count} failed repositories from {Me.lastOptions.Owner} in {Me.lastOptions.DirectoryPath}?", Me.Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Try
            Me.activeRun = Me.RunBatchAsync(Me.lastPreferences, failed)
            Await Me.activeRun.ConfigureAwait(True)
        Finally
            Me.activeRun = Nothing
        End Try
    End Sub

    ''' <summary>
    ''' Exports the visible activity log to a user-selected UTF-8 text file.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub ExportLogButton_Click(sender As Object, e As EventArgs) Handles ExportLogButton.Click
        Using dialog As New SaveFileDialog With {.Filter = "Text files (*.txt)|*.txt", .DefaultExt = "txt", .AddExtension = True,
                                                .FileName = $"clone-log-{Date.Now:yyyyMMdd-HHmmss}.txt", .RestoreDirectory = True}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                File.WriteAllText(dialog.FileName, Me.ActivityLog.Text, New UTF8Encoding(True))
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Me.SetStatus(ex.Message, WarningStatus)
            End Try
        End Using
    End Sub

    ''' <summary>
    ''' Starts a new batch using the current configuration and optional explicit selection.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Async Sub StartButton_Click(sender As Object, e As EventArgs) Handles StartButton.Click
        If Me.activeRun IsNot Nothing OrElse Me.closeRequested OrElse (Me.selectedRepositories IsNot Nothing AndAlso Me.selectedRepositories.Count = 0) Then Return
        Try
            Dim settings As BatchPreferences = Me.CapturePreferences()
            Me.activeRun = Me.RunBatchAsync(settings, Me.selectedRepositories)
            Await Me.activeRun.ConfigureAwait(True)
        Finally
            Me.activeRun = Nothing
        End Try
    End Sub

    ''' <summary>
    ''' Runs the requested batch, preserves individual outcomes and reports completion or cancellation.
    ''' </summary>
    ''' <param name="settings">
    ''' The non-secret batch configuration snapshot.
    ''' </param>
    ''' <param name="selection">
    ''' The applied repository selection, or Nothing to select all eligible repositories during discovery.
    ''' </param>
    ''' <returns>
    ''' A task representing the batch lifecycle, including final UI cleanup.
    ''' </returns>
    Private Async Function RunBatchAsync(settings As BatchPreferences, selection As IReadOnlyList(Of Repository)) As Task
        Dim options As CloneOptions
        Try
            options = CreateOptions(settings)
        Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is IOException OrElse TypeOf ex Is NotSupportedException
            Me.SetStatus(ex.Message, WarningStatus)
            Return
        End Try

        If options.ExistingPolicy <> ExistingRepositoryPolicy.Skip Then
            Dim question As String = If(options.ExistingPolicy = ExistingRepositoryPolicy.Fetch,
                "Download remote changes for existing repositories without changing their checked-out files?",
                "Update existing local repositories when a safe fast-forward is possible? Tracked files may change or be removed by upstream commits. Local changes will not be discarded.")
            If MessageBox.Show(Me, question, Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        End If
        If String.Equals(settings.Destination, Me.DestinationInput.Text, StringComparison.Ordinal) Then Me.DestinationInput.Text = options.DirectoryPath
        settings.Destination = options.DirectoryPath
        Me.lastOptions = options
        Me.lastPreferences = settings
        Me.lastResults = Nothing
        Me.SavePreferences()
        Me.elapsed.Restart()
        Me.statistics.Reset()
        Me.RefreshStatistics()
        Me.activeCancellation = New CancellationTokenSource()
        Dim cancellation As CancellationToken = Me.activeCancellation.Token
        Dim updates As New ProgressBuffer()
        Me.progress = updates
        Me.SetRunning(True)
        Me.ActivityLog.Clear()
        Me.ClearProgress()
        Me.SetStatus("Starting batch…", DefaultStatus)
        Me.UpdateTimer.Start()

        Try
            Dim finalMessage As String
            Dim finalColor As Color
            Dim finalLog As String = Nothing
            Dim batch As CloneBatch = Nothing
            Try
                Using handler As New HttpClientHandler With {.AllowAutoRedirect = False},
                      client As New HttpClient(handler, disposeHandler:=False) With {
                          .Timeout = TimeSpan.FromSeconds(30), .MaxResponseContentBufferSize = 8 * 1024 * 1024}
                    Dim catalog As IRepositoryCatalog = If(selection Is Nothing,
                        New GitHubCatalog(client, If(TokenStore.Current.ReadSaved(), Environment.GetEnvironmentVariable("GITHUB_TOKEN"))),
                        DirectCast(New SelectedRepositoryCatalog(selection), IRepositoryCatalog))
                    batch = New CloneBatch(catalog, New GitClient(settings.Mode, settings.Depth, settings.GitExecutable))
                    ' The batch runs off the UI thread; its continuation must return to the dashboard's UI thread.
                    Dim result As BatchUpdate = Await Task.Run(Function() batch.RunAsync(options, updates, cancellation), cancellation).ConfigureAwait(True)
                    finalMessage = If(result.Total = 0, "No repositories to clone.",
                        $"Finished  ·  {result.Cloned} cloned  ·  {result.Updated} updated  ·  {result.Skipped} skipped  ·  {result.Failed} failed")
                    finalColor = If(result.Failed > 0, WarningStatus, SuccessStatus)
                End Using
            Catch ex As OperationCanceledException When cancellation.IsCancellationRequested
                finalMessage = ex.Message
                finalLog = finalMessage
                finalColor = WarningStatus
            Catch ex As Exception
                finalMessage = ex.Message
                finalLog = $"Error: {finalMessage}"
                finalColor = FailureStatus
            Finally
                If batch IsNot Nothing Then Me.lastResults = batch.GetResults()
            End Try

            While Me.FlushProgress()
                Await Task.Yield()
            End While
            Me.ClearTransfer()
            If finalLog IsNot Nothing Then Me.AppendActivity(finalLog)
            Me.elapsed.Stop()
            Me.RefreshStatistics()
            Me.AppendActivity(Me.StatisticsLabel.Text)
            Me.SetStatus(finalMessage, finalColor)
            If settings.Notify AndAlso Not Me.closeRequested Then
                Me.CompletionNotification.Visible = True
                Me.CompletionNotification.ShowBalloonTip(5000, "GitHub Repo Cloner", finalMessage, If(finalColor = SuccessStatus, ToolTipIcon.Info, ToolTipIcon.Warning))
                Me.NotificationTimer.Stop()
                Me.NotificationTimer.Start()
            End If
        Finally
            Me.elapsed.Stop()
            Me.Text = $"GitHub Repo Cloner {My.Application.Info.Version.ToString(3)}"
            Me.UpdateTimer.Stop()
            Me.activeCancellation.Dispose()
            Me.activeCancellation = Nothing
            Me.progress = Nothing
            If Not Me.closeRequested Then Me.SetRunning(False)
        End Try
    End Function

    ''' <summary>
    ''' Requests confirmation before canceling the active batch.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data supplied by WinForms.
    ''' </param>
    Private Sub CancelRunButton_Click(sender As Object, e As EventArgs) Handles CancelRunButton.Click
        If Me.activeCancellation Is Nothing OrElse Me.activeCancellation.IsCancellationRequested OrElse Me.stopPromptOpen Then Return
        If Me.ConfirmStop(False) Then Me.RequestCancellation()
    End Sub

    ''' <summary>
    ''' Defers window closure until the active batch has been canceled and cleaned up.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data supplied by WinForms.
    ''' </param>
    Private Async Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim pending As Task = Me.activeRun
        If Me.stopPromptOpen Then
            e.Cancel = True
            Return
        End If
        If pending Is Nothing OrElse pending.IsCompleted Then Return
        e.Cancel = True
        If Me.closeRequested Then Return
        If e.CloseReason = CloseReason.UserClosing AndAlso Not Me.ConfirmStop(True) Then Return
        Me.closeRequested = True
        Me.RequestCancellation()
        Await pending.ConfigureAwait(True)
        Me.BeginInvoke(New Action(AddressOf Me.Close))
    End Sub

    ''' <summary>
    ''' Displays a warning asking whether to stop the active batch.
    ''' </summary>
    ''' <param name="exitAfterStop">
    ''' Whether the confirmation also asks to exit after cleanup.
    ''' </param>
    ''' <returns>
    ''' <see langword="True"/> if the user confirms the request; otherwise, <see langword="False"/>.
    ''' </returns>
    Private Function ConfirmStop(exitAfterStop As Boolean) As Boolean
        Dim question As String = "Stop the current batch now?"
        If exitAfterStop Then
            question = If(Me.activeCancellation IsNot Nothing AndAlso Me.activeCancellation.IsCancellationRequested,
                          "Cancellation is already in progress. Exit after cleanup?",
                          "Stop the current batch now and exit?")
        End If
        Me.stopPromptOpen = True
        Try
            Return MessageBox.Show(Me, question, Me.Text, MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.Yes
        Finally
            Me.stopPromptOpen = False
        End Try
    End Function

    ''' <summary>
    ''' Disables the cancellation command, updates the status, and signals the active cancellation source.
    ''' </summary>
    Private Sub RequestCancellation()
        If Me.activeCancellation Is Nothing Then Return
        Me.CancelRunButton.Enabled = False
        Me.SetStatus(If(Me.closeRequested, "Stopping and cleaning up before closing…", "Stopping and cleaning up…"), WarningStatus)
        If Not Me.activeCancellation.IsCancellationRequested Then Me.activeCancellation.Cancel()
    End Sub

    ''' <summary>
    ''' Enables or disables configuration, batch and result commands for the current lifecycle state.
    ''' </summary>
    ''' <param name="running">
    ''' Whether a batch is currently running.
    ''' </param>
    Private Sub SetRunning(running As Boolean)
        Me.TokenButton.Enabled = Not running
        Me.OwnerInput.Enabled = Not running
        Me.DestinationInput.Enabled = Not running
        Me.DelayInput.Enabled = Not running
        Me.BrowseButton.Enabled = Not running
        Me.StartButton.Enabled = Not running AndAlso (Me.selectedRepositories Is Nothing OrElse Me.selectedRepositories.Count > 0)
        Me.CancelRunButton.Enabled = running
        Me.SelectionButton.Enabled = Not running
        Me.AdvancedButton.Enabled = Not running
        Me.ResultsButton.Enabled = Not running AndAlso Me.lastResults IsNot Nothing AndAlso Me.lastResults.Count > 0
        Me.RetryButton.Enabled = Not running AndAlso Me.lastResults IsNot Nothing AndAlso Me.lastResults.Any(Function(item As RepositoryResult) item.Outcome = RepositoryOutcome.Failed)
        Me.ExportLogButton.Enabled = Not running AndAlso Me.ActivityLog.TextLength > 0
    End Sub

    ''' <summary>
    ''' Updates the Start and Cancel button colors to reflect their enabled state.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data supplied by WinForms.
    ''' </param>
    Private Sub ActionButton_EnabledChanged(sender As Object, e As EventArgs) Handles StartButton.EnabledChanged, CancelRunButton.EnabledChanged
        Dim button As Button = DirectCast(sender, Button)
        If Not button.Enabled Then
            button.BackColor = Color.FromArgb(33, 38, 45)
            button.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        ElseIf button Is Me.StartButton Then
            button.BackColor = Color.FromArgb(38, 69, 102)
            button.FlatAppearance.BorderColor = Color.FromArgb(65, 100, 136)
        Else
            button.BackColor = Color.FromArgb(119, 53, 57)
            button.FlatAppearance.BorderColor = Color.IndianRed
        End If
    End Sub

    ''' <summary>
    ''' Drains queued progress and refreshes the aggregate statistics.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub UpdateTimer_Tick(sender As Object, e As EventArgs) Handles UpdateTimer.Tick
        Me.FlushProgress()
        Me.RefreshStatistics()
    End Sub

    ''' <summary>
    ''' Displays elapsed time, best-effort reported bytes and average reported rate without inventing unknown sizes.
    ''' </summary>
    Private Sub RefreshStatistics()
        Dim received As Double? = Me.statistics.ReportedBytes
        Dim size As String = If(received.HasValue, WindowsPresentation.FormatBytes(CDec(received.GetValueOrDefault())), "—")
        Dim average As String = If(received.HasValue AndAlso Me.elapsed.Elapsed.TotalSeconds > 0,
            $"{WindowsPresentation.FormatBytes(CDec(received.GetValueOrDefault() / Math.Max(0.001R, Me.elapsed.Elapsed.TotalSeconds)))}/s", "—")
        Dim text As String = $"Elapsed {CInt(Math.Floor(Me.elapsed.Elapsed.TotalHours)):00}:{Me.elapsed.Elapsed:mm\:ss}  ·  Reported {size}  ·  Avg. {average}"
        If Not String.Equals(Me.StatisticsLabel.Text, text, StringComparison.Ordinal) Then Me.StatisticsLabel.Text = text
    End Sub

    ''' <summary>
    ''' Applies queued progress and cumulative transfer samples to the UI on its owning thread.
    ''' </summary>
    ''' <returns>
    ''' True if further progress entries remain queued; otherwise, False.
    ''' </returns>
    Private Function FlushProgress() As Boolean
        Dim update As BatchUpdate = Nothing
        Dim latest As BatchUpdate = Nothing
        Dim activity As New StringBuilder()
        Dim latestMessage As String = Nothing
        For index As Integer = 1 To 300
            If Not Me.progress.TryDequeue(update) Then Exit For
            latest = update
            If Me.repository <> update.RepositoryName OrElse
               (update.Message IsNot Nothing AndAlso (update.Message.StartsWith("Cloning ", StringComparison.Ordinal) OrElse update.Message.StartsWith("Updating ", StringComparison.Ordinal))) Then
                Me.statistics.EndTransfer()
                Me.repository = update.RepositoryName
                Me.phase = Nothing
                Me.percent = 0
                Me.receivedSize = Nothing
                Me.rate = Nothing
            End If
            If update.Transfer IsNot Nothing Then
                Me.statistics.Observe(update.Transfer)
                Me.phase = update.Transfer.Phase
                Me.percent = update.Transfer.Percent
                If update.Transfer.Size.Length > 0 Then Me.receivedSize = update.Transfer.Size
                If update.Transfer.Rate.Length > 0 Then Me.rate = update.Transfer.Rate
            End If
            If update.Message IsNot Nothing Then
                Dim tag As String
                Select Case update.Kind
                    Case BatchMessageKind.Success : tag = " OK "
                    Case BatchMessageKind.Warning : tag = "WARN"
                    Case BatchMessageKind.Failure : tag = "FAIL"
                    Case Else : tag = "INFO"
                End Select
                activity.AppendLine($"{Date.Now:HH:mm:ss}  {tag}  {update.Message}")
                latestMessage = update.Message
            End If
        Next

        If latest Is Nothing Then Return False
        If latestMessage IsNot Nothing AndAlso Not Me.activeCancellation.IsCancellationRequested Then
            Me.SetStatus(latestMessage, DefaultStatus)
        End If
        If activity.Length > 0 Then
            Me.ActivityLog.AppendText(activity.ToString())
            Me.ActivityLog.ScrollToCaret()
        End If
        Me.TotalCount.Text = $"Total  {latest.Total:N0}"
        Me.ClonedCount.Text = $"Cloned  {latest.Cloned:N0}"
        Me.SkippedCount.Text = $"Skipped  {latest.Skipped:N0}"
        Me.FailedCount.Text = $"Failed  {latest.Failed:N0}"
        Me.BatchCounter.Text = $"{latest.Processed:N0} / {latest.Total:N0} processed · {latest.Updated:N0} updated"
        Me.BatchBar.UpdateProgress(latest.Processed, latest.Total)

        If Me.repository Is Nothing OrElse latest.Processed = latest.Total Then
            Me.ClearTransfer()
        Else
            Me.CurrentRepo.Text = If(Me.phase Is Nothing, Me.repository, $"{Me.repository}  ·  {Me.phase} {Me.percent}%")
            Me.TransferStats.Text = $"Received {If(Me.receivedSize, "—")}  ·  Rate {If(Me.rate, "—")}"
            Me.TransferBar.UpdateProgress(Me.percent, 100)
        End If
        Return Me.progress.HasPending
    End Function

    ''' <summary>
    ''' Resets the batch counters, progress bar and current transfer display.
    ''' </summary>
    Private Sub ClearProgress()
        Me.TotalCount.Text = "Total  —"
        Me.ClonedCount.Text = "Cloned  0"
        Me.SkippedCount.Text = "Skipped  0"
        Me.FailedCount.Text = "Failed  0"
        Me.BatchCounter.Text = "0 processed"
        Me.BatchBar.UpdateProgress(0, 1)
        Me.ClearTransfer()
    End Sub

    ''' <summary>
    ''' Clears the current repository and transfer statistics from the progress display.
    ''' </summary>
    Private Sub ClearTransfer()
        Me.repository = Nothing
        Me.phase = Nothing
        Me.percent = 0
        Me.receivedSize = Nothing
        Me.rate = Nothing
        Me.CurrentRepo.Text = "No active repository"
        Me.TransferStats.Text = "Received —  ·  Rate —"
        Me.TransferBar.UpdateProgress(0, 100)
    End Sub

    ''' <summary>
    ''' Appends a timestamped message to the activity log and scrolls to the caret.
    ''' </summary>
    ''' <param name="message">
    ''' The activity message to append.
    ''' </param>
    Private Sub AppendActivity(message As String)
        Me.ActivityLog.AppendText($"{Date.Now:HH:mm:ss}  {message}{Environment.NewLine}")
        Me.ActivityLog.ScrollToCaret()
    End Sub

    ''' <summary>
    ''' Updates the main status label with a message and its foreground color.
    ''' </summary>
    ''' <param name="message">
    ''' The text displayed in the status label.
    ''' </param>
    ''' <param name="color">
    ''' The foreground color of the status message.
    ''' </param>
    Private Sub SetStatus(message As String, color As Color)
        Me.StatusLabel.Text = message
        Me.StatusLabel.ForeColor = color
    End Sub

End Class
