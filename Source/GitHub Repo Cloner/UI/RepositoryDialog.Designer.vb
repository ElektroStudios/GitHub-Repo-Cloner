Option Strict On
Option Explicit On
Option Infer Off

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RepositoryDialog
    Inherits Form

    ''' <summary>
    ''' Initializes and configures the repository browser and results dialog's designer-managed controls.
    ''' </summary>
    <DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.SuspendLayout()
        Me.SearchLabel = New Label()
        Me.SearchHelp = New Label()
        Me.SearchInput = New TextBox()
        Me.RepositoryList = New UI.RepositoryListView()
        Me.NameColumn = New ColumnHeader()
        Me.LanguageColumn = New ColumnHeader()
        Me.SizeColumn = New ColumnHeader()
        Me.StarsColumn = New ColumnHeader()
        Me.PushColumn = New ColumnHeader()
        Me.TypeColumn = New ColumnHeader()
        Me.StatusColumn = New ColumnHeader()
        Me.DescriptionColumn = New ColumnHeader()
        Me.ForksInput = New UI.ForkCheckBox()
        Me.ArchivedInput = New UI.ForkCheckBox()
        Me.SelectAllButton = New Button()
        Me.SelectNoneButton = New Button()
        Me.InvertButton = New Button()
        Me.OpenGitHubButton = New Button()
        Me.OpenFolderButton = New Button()
        Me.SummaryLabel = New Label()
        Me.ApplyButton = New Button()
        Me.CloseButton = New Button()
        Me.SearchLabel.Name = "SearchLabel"
        Me.SearchLabel.TabIndex = 0
        Me.SearchLabel.Location = New Point(16, 14)
        Me.SearchLabel.Size = New Size(275, 26)
        Me.SearchLabel.Text = "Search name, language or description:"
        Me.Controls.Add(Me.SearchLabel)
        Me.SearchInput.Name = "SearchInput"
        Me.SearchInput.TabIndex = 1
        Me.SearchInput.Location = New Point(297, 14)
        Me.SearchInput.Size = New Size(767, 28)
        Me.SearchInput.BackColor = Color.FromArgb(13, 17, 23)
        Me.SearchInput.BorderStyle = BorderStyle.FixedSingle
        Me.SearchInput.ForeColor = Color.FromArgb(230, 237, 243)
        Me.Controls.Add(Me.SearchInput)
        Me.ForksInput.Name = "ForksInput"
        Me.ForksInput.Location = New Point(16, 48)
        Me.ForksInput.Size = New Size(175, 30)
        Me.ForksInput.Text = "Include forks"
        Me.ForksInput.Checked = True
        Me.ForksInput.TabIndex = 2
        Me.Controls.Add(Me.ForksInput)
        Me.ArchivedInput.Name = "ArchivedInput"
        Me.ArchivedInput.Location = New Point(205, 48)
        Me.ArchivedInput.Size = New Size(265, 30)
        Me.ArchivedInput.Text = "Include archived repositories"
        Me.ArchivedInput.Checked = True
        Me.ArchivedInput.TabIndex = 3
        Me.Controls.Add(Me.ArchivedInput)
        Me.SearchHelp.Name = "SearchHelp"
        Me.SearchHelp.TabIndex = 4
        Me.SearchHelp.Location = New Point(480, 48)
        Me.SearchHelp.Size = New Size(584, 30)
        Me.SearchHelp.TextAlign = ContentAlignment.MiddleRight
        Me.SearchHelp.ForeColor = Color.FromArgb(139, 148, 158)
        Me.SearchHelp.Text = "Search only filters the list; selection commands apply to all included repositories."
        Me.Controls.Add(Me.SearchHelp)
        Me.RepositoryList.Name = "RepositoryList"
        Me.RepositoryList.TabIndex = 5
        Me.RepositoryList.Location = New Point(16, 86)
        Me.RepositoryList.Size = New Size(1048, 345)
        Me.RepositoryList.BackColor = Color.FromArgb(13, 17, 23)
        Me.RepositoryList.BorderStyle = BorderStyle.FixedSingle
        Me.RepositoryList.HeaderStyle = ColumnHeaderStyle.Clickable
        Me.RepositoryList.ForeColor = Color.FromArgb(230, 237, 243)
        Me.RepositoryList.View = View.Details
        Me.RepositoryList.FullRowSelect = True
        Me.RepositoryList.HideSelection = False
        Me.RepositoryList.MultiSelect = False
        Me.RepositoryList.CheckBoxes = True
        Me.RepositoryList.ShowItemToolTips = True
        Me.NameColumn.Text = "Repository"
        Me.NameColumn.Width = 190
        Me.LanguageColumn.Text = "Language"
        Me.LanguageColumn.Width = 105
        Me.SizeColumn.Text = "Size"
        Me.SizeColumn.Width = 92
        Me.StarsColumn.Text = "Stars"
        Me.StarsColumn.Width = 65
        Me.PushColumn.Text = "Last push (local)"
        Me.PushColumn.Width = 160
        Me.TypeColumn.Text = "Type"
        Me.TypeColumn.Width = 115
        Me.StatusColumn.Text = "Local destination"
        Me.StatusColumn.Width = 125
        Me.DescriptionColumn.Text = "Description"
        Me.DescriptionColumn.Width = 195
        Me.RepositoryList.Columns.AddRange(New ColumnHeader() {Me.NameColumn, Me.LanguageColumn, Me.SizeColumn, Me.StarsColumn, Me.PushColumn, Me.TypeColumn, Me.StatusColumn, Me.DescriptionColumn})
        Me.Controls.Add(Me.RepositoryList)
        Me.SelectAllButton.Name = "SelectAllButton"
        Me.SelectAllButton.TabIndex = 6
        Me.SelectAllButton.Location = New Point(16, 442)
        Me.SelectAllButton.Size = New Size(115, 34)
        Me.SelectAllButton.Text = "Select all"
        Me.SelectAllButton.FlatStyle = FlatStyle.Flat
        Me.SelectAllButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.SelectAllButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.SelectAllButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.SelectAllButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.SelectAllButton.UseVisualStyleBackColor = False
        Me.SelectAllButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.SelectAllButton.UseMnemonic = False
        Me.Controls.Add(Me.SelectAllButton)
        Me.SelectNoneButton.Name = "SelectNoneButton"
        Me.SelectNoneButton.TabIndex = 7
        Me.SelectNoneButton.Location = New Point(138, 442)
        Me.SelectNoneButton.Size = New Size(115, 34)
        Me.SelectNoneButton.Text = "Clear all"
        Me.SelectNoneButton.FlatStyle = FlatStyle.Flat
        Me.SelectNoneButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.SelectNoneButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.SelectNoneButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.SelectNoneButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.SelectNoneButton.UseVisualStyleBackColor = False
        Me.SelectNoneButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.SelectNoneButton.UseMnemonic = False
        Me.Controls.Add(Me.SelectNoneButton)
        Me.InvertButton.Name = "InvertButton"
        Me.InvertButton.TabIndex = 8
        Me.InvertButton.Location = New Point(260, 442)
        Me.InvertButton.Size = New Size(145, 34)
        Me.InvertButton.Text = "Invert selection"
        Me.InvertButton.FlatStyle = FlatStyle.Flat
        Me.InvertButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.InvertButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.InvertButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.InvertButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.InvertButton.UseVisualStyleBackColor = False
        Me.InvertButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.InvertButton.UseMnemonic = False
        Me.Controls.Add(Me.InvertButton)
        Me.OpenGitHubButton.Name = "OpenGitHubButton"
        Me.OpenGitHubButton.TabIndex = 9
        Me.OpenGitHubButton.Location = New Point(419, 442)
        Me.OpenGitHubButton.Size = New Size(180, 34)
        Me.OpenGitHubButton.Text = "Open on GitHub"
        Me.OpenGitHubButton.FlatStyle = FlatStyle.Flat
        Me.OpenGitHubButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.OpenGitHubButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.OpenGitHubButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.OpenGitHubButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.OpenGitHubButton.UseVisualStyleBackColor = False
        Me.OpenGitHubButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.OpenGitHubButton.UseMnemonic = False
        Me.Controls.Add(Me.OpenGitHubButton)
        Me.OpenFolderButton.Name = "OpenFolderButton"
        Me.OpenFolderButton.TabIndex = 10
        Me.OpenFolderButton.Location = New Point(607, 442)
        Me.OpenFolderButton.Size = New Size(180, 34)
        Me.OpenFolderButton.Text = "Open local folder"
        Me.OpenFolderButton.FlatStyle = FlatStyle.Flat
        Me.OpenFolderButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.OpenFolderButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.OpenFolderButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.OpenFolderButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.OpenFolderButton.UseVisualStyleBackColor = False
        Me.OpenFolderButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.OpenFolderButton.UseMnemonic = False
        Me.Controls.Add(Me.OpenFolderButton)
        Me.SummaryLabel.Name = "SummaryLabel"
        Me.SummaryLabel.TabIndex = 11
        Me.SummaryLabel.Location = New Point(16, 490)
        Me.SummaryLabel.Size = New Size(750, 52)
        Me.SummaryLabel.AutoEllipsis = True
        Me.Controls.Add(Me.SummaryLabel)
        Me.ApplyButton.Name = "ApplyButton"
        Me.ApplyButton.TabIndex = 12
        Me.ApplyButton.Location = New Point(788, 498)
        Me.ApplyButton.Size = New Size(165, 36)
        Me.ApplyButton.Text = "Confirm selection"
        Me.ApplyButton.FlatStyle = FlatStyle.Flat
        Me.ApplyButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.ApplyButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.ApplyButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.ApplyButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.ApplyButton.UseVisualStyleBackColor = False
        Me.ApplyButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.ApplyButton.UseMnemonic = False
        Me.Controls.Add(Me.ApplyButton)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.TabIndex = 13
        Me.CloseButton.Location = New Point(964, 498)
        Me.CloseButton.Size = New Size(100, 36)
        Me.CloseButton.Text = "Close"
        Me.CloseButton.FlatStyle = FlatStyle.Flat
        Me.CloseButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.CloseButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.CloseButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.CloseButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.CloseButton.UseVisualStyleBackColor = False
        Me.CloseButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.CloseButton.UseMnemonic = False
        Me.Controls.Add(Me.CloseButton)
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.ClientSize = New Size(1080, 550)
        Me.BackColor = Color.FromArgb(13, 17, 23)
        Me.ForeColor = Color.FromArgb(230, 237, 243)
        Me.Font = New Font("Segoe UI", 10.0!)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.ShowInTaskbar = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.Text = "Repositories"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    ''' <summary>
    ''' The label explaining the effect of searching on the repository selection.
    ''' </summary>
    Friend WithEvents SearchHelp As Label

    ''' <summary>
    ''' The caption identifying the fields searched in the current dialog mode.
    ''' </summary>
    Friend WithEvents SearchLabel As Label

    ''' <summary>
    ''' The editor containing the repository search text.
    ''' </summary>
    Friend WithEvents SearchInput As TextBox

    ''' <summary>
    ''' The list displaying repository metadata or terminal batch outcomes.
    ''' </summary>
    Friend WithEvents RepositoryList As UI.RepositoryListView

    ''' <summary>
    ''' The column displaying repository names.
    ''' </summary>
    Friend WithEvents NameColumn As ColumnHeader

    ''' <summary>
    ''' The column displaying the primary programming language.
    ''' </summary>
    Friend WithEvents LanguageColumn As ColumnHeader

    ''' <summary>
    ''' The column displaying the repository size reported by GitHub.
    ''' </summary>
    Friend WithEvents SizeColumn As ColumnHeader

    ''' <summary>
    ''' The column displaying the repository star count.
    ''' </summary>
    Friend WithEvents StarsColumn As ColumnHeader

    ''' <summary>
    ''' The column displaying the most recent push timestamp in local time.
    ''' </summary>
    Friend WithEvents PushColumn As ColumnHeader

    ''' <summary>
    ''' The column identifying original, forked or archived repositories.
    ''' </summary>
    Friend WithEvents TypeColumn As ColumnHeader

    ''' <summary>
    ''' The column displaying local destination availability or the batch outcome.
    ''' </summary>
    Friend WithEvents StatusColumn As ColumnHeader

    ''' <summary>
    ''' The column displaying repository descriptions or outcome details.
    ''' </summary>
    Friend WithEvents DescriptionColumn As ColumnHeader

    ''' <summary>
    ''' The checkbox controlling eligibility of forked repositories.
    ''' </summary>
    Friend WithEvents ForksInput As UI.ForkCheckBox

    ''' <summary>
    ''' The checkbox controlling eligibility of archived repositories.
    ''' </summary>
    Friend WithEvents ArchivedInput As UI.ForkCheckBox

    ''' <summary>
    ''' The command that selects every eligible repository.
    ''' </summary>
    Friend WithEvents SelectAllButton As Button

    ''' <summary>
    ''' The command that clears the selection.
    ''' </summary>
    Friend WithEvents SelectNoneButton As Button

    ''' <summary>
    ''' The command that reverses the selection of eligible repositories.
    ''' </summary>
    Friend WithEvents InvertButton As Button

    ''' <summary>
    ''' The command that opens the highlighted repository on GitHub.
    ''' </summary>
    Friend WithEvents OpenGitHubButton As Button

    ''' <summary>
    ''' The command that opens the highlighted repository's local directory.
    ''' </summary>
    Friend WithEvents OpenFolderButton As Button

    ''' <summary>
    ''' The label displaying selection, search or catalog progress information.
    ''' </summary>
    Friend WithEvents SummaryLabel As Label

    ''' <summary>
    ''' The command that accepts the current repository selection.
    ''' </summary>
    Friend WithEvents ApplyButton As Button

    ''' <summary>
    ''' The command that cancels selection or closes the results dialog.
    ''' </summary>
    Friend WithEvents CloseButton As Button
End Class
