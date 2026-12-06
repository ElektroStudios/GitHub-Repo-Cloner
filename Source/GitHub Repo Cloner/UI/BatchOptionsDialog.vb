#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports GitHub_Repo_Cloner.Core
Imports GitHub_Repo_Cloner.UI

#End Region

#Region " BatchOptionsDialog "

''' <summary>
''' Edits batch behavior and named non-secret profiles.
''' </summary>
Friend NotInheritable Class BatchOptionsDialog

    ''' <summary>
    ''' The editable copy of the batch configuration.
    ''' </summary>
    Private preferences As BatchPreferences

    ''' <summary>
    ''' Initializes a new instance of the <see cref="BatchOptionsDialog"/> class.
    ''' </summary>
    Public Sub New()
        Me.InitializeComponent()
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the <see cref="BatchOptionsDialog"/> class.
    ''' </summary>
    ''' <param name="value">
    ''' The non-secret preference object to read from or persist.
    ''' </param>
    Friend Sub New(value As BatchPreferences)
        Me.New()
        Me.preferences = value
        Me.AcceptButton = Me.OkayButton
        Me.CancelButton = Me.DismissButton
        Me.ShowPreferences()
        Me.RefreshNames()
    End Sub

    ''' <summary>
    ''' Gets the configuration selected in this dialog.
    ''' </summary>
    ''' <value>
    ''' The configuration selected in this dialog.
    ''' </value>
    Friend ReadOnly Property SelectedPreferences As BatchPreferences
        Get
            Return Me.preferences
        End Get
    End Property

    ''' <summary>
    ''' Populates the option controls and profile context from the current configuration.
    ''' </summary>
    Private Sub ShowPreferences()
        Me.ModeInput.SelectedIndex = CInt(Me.preferences.Mode)
        Me.DepthInput.Value = Math.Max(Me.DepthInput.Minimum, Math.Min(Me.DepthInput.Maximum, CDec(Me.preferences.Depth)))
        Me.ExistingInput.SelectedIndex = CInt(Me.preferences.Existing)
        Me.RememberInput.Checked = Me.preferences.Remember
        Me.NotifyInput.Checked = Me.preferences.Notify
        Me.GitInput.Text = Me.preferences.GitExecutable
        Me.ProfileSummary.Text = $"Account: {Me.preferences.Owner}{Environment.NewLine}Destination: {Me.preferences.Destination}"
    End Sub

    ''' <summary>
    ''' Copies current option control values into the editable configuration.
    ''' </summary>
    Private Sub ReadPreferences()
        Me.preferences.Mode = CType(Me.ModeInput.SelectedIndex, CloneMode)
        Me.preferences.Depth = CInt(Me.DepthInput.Value)
        Me.preferences.Existing = CType(Me.ExistingInput.SelectedIndex, ExistingRepositoryPolicy)
        Me.preferences.Remember = Me.RememberInput.Checked
        Me.preferences.Notify = Me.NotifyInput.Checked
        Me.preferences.GitExecutable = Me.GitInput.Text.Trim()
    End Sub

    ''' <summary>
    ''' Reloads saved profile names without losing the text in the profile field.
    ''' </summary>
    Private Sub RefreshNames()
        Dim name As String = Me.ProfileInput.Text
        Me.ProfileInput.Items.Clear()
        Me.ProfileInput.Items.AddRange(ConfigurationStore.ProfileNames())
        Me.ProfileInput.Text = name
    End Sub

    ''' <summary>
    ''' Enables shallow depth only when the shallow clone mode is selected.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub ModeInput_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ModeInput.SelectedIndexChanged
        Me.DepthInput.Enabled = Me.ModeInput.SelectedIndex = CInt(CloneMode.Shallow)
        Select Case Me.ModeInput.SelectedIndex
            Case CInt(CloneMode.Full)
                Me.ModeHelp.Text = "Download the repository and its complete available Git history. Best for normal development."
            Case CInt(CloneMode.Shallow)
                Me.ModeHelp.Text = "Download only recent history of the default branch. History depth limits how far back Git retrieves commits."
            Case CInt(CloneMode.Partial)
                Me.ModeHelp.Text = "Download the history and current files. Older file contents are downloaded when Git needs them (partial clone)."
        End Select
    End Sub

    ''' <summary>Explains the selected policy for existing local repositories.</summary>
    ''' <param name="sender">The policy selector.</param>
    ''' <param name="e">The event data.</param>
    Private Sub ExistingInput_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ExistingInput.SelectedIndexChanged
        Select Case Me.ExistingInput.SelectedIndex
            Case CInt(ExistingRepositoryPolicy.Skip)
                Me.ExistingHelp.Text = "Leave existing files and folders untouched. Only missing repositories are cloned."
            Case CInt(ExistingRepositoryPolicy.Fetch)
                Me.ExistingHelp.Text = "Download new remote commits and references without changing the checked-out files."
            Case CInt(ExistingRepositoryPolicy.FastForward)
                Me.ExistingHelp.Text = "Update checked-out files only when the local branch can advance safely without merging or discarding local changes."
        End Select
    End Sub

    ''' <summary>Applies the shared dark nonclient appearance.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        WindowsPresentation.ApplyDarkTitleBar(Me.Handle)
    End Sub

    ''' <summary>
    ''' Lets the user select an explicit Git executable.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub PickGitButton_Click(sender As Object, e As EventArgs) Handles PickGitButton.Click
        Using picker As New OpenFileDialog With {.Filter = "Git executable (git.exe)|git.exe", .CheckFileExists = True, .RestoreDirectory = True}
            If picker.ShowDialog(Me) = DialogResult.OK Then Me.GitInput.Text = picker.FileName
        End Using
    End Sub

    ''' <summary>
    ''' Accepts the current options and closes the dialog.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub OkayButton_Click(sender As Object, e As EventArgs) Handles OkayButton.Click
        Me.ReadPreferences()
        Me.DialogResult = DialogResult.OK
    End Sub

    ''' <summary>
    ''' Loads the selected profile into the editable configuration.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub LoadProfileButton_Click(sender As Object, e As EventArgs) Handles LoadProfileButton.Click
        Try
            Dim loaded As BatchPreferences = ConfigurationStore.ReadProfile(Me.ProfileInput.Text.Trim())
            If loaded Is Nothing Then Throw New InvalidOperationException("Select an existing profile.")
            Me.preferences = loaded
            Me.ShowPreferences()
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Saves the current configuration as a named profile after replacement confirmation when needed.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub SaveProfileButton_Click(sender As Object, e As EventArgs) Handles SaveProfileButton.Click
        Try
            Dim name As String = Me.ProfileInput.Text.Trim()
            If Me.ProfileInput.Items.Cast(Of String)().Any(Function(item As String) String.Equals(item, name, StringComparison.OrdinalIgnoreCase)) AndAlso
                MessageBox.Show(Me, "Replace this profile?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            Me.ReadPreferences()
            Dim validated As New CloneOptions(Me.preferences.Owner, Me.preferences.Destination, TimeSpan.FromSeconds(CDbl(Me.preferences.Delay)), Me.preferences.Forks, Me.preferences.Archived, Me.preferences.Existing)
            Me.preferences.Owner = validated.Owner
            Me.preferences.Destination = validated.DirectoryPath
            ConfigurationStore.SaveProfile(name, Me.preferences)
            Me.RefreshNames()
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Deletes the named profile after explicit confirmation.
    ''' </summary>
    ''' <param name="sender">
    ''' The object that raised the event.
    ''' </param>
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub DeleteProfileButton_Click(sender As Object, e As EventArgs) Handles DeleteProfileButton.Click
        If MessageBox.Show(Me, "Delete this saved profile?", Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Try
            ConfigurationStore.DeleteProfile(Me.ProfileInput.Text.Trim())
            Me.RefreshNames()
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
End Class

#End Region
