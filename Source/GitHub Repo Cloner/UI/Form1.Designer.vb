Option Strict On
Option Explicit On
Option Infer Off

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits Form

    ''' <summary>
    ''' Disposes components owned by the form and invokes base disposal.
    ''' </summary>
    ''' <param name="disposing">
    ''' <see langword="True"/> to release managed resources as well as unmanaged resources; otherwise, <see langword="False"/>.
    ''' </param>
    <DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing Then
                If Me.components IsNot Nothing Then Me.components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    ''' <summary>
    ''' The container owning the nonvisual components of the main form.
    ''' </summary>
    Private components As System.ComponentModel.IContainer

    ''' <summary>
    ''' Initializes and configures the main form's designer-managed controls and components.
    ''' </summary>
    <DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.CompletionNotification = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.NotificationTimer = New System.Windows.Forms.Timer(Me.components)
        Me.StatisticsLabel = New System.Windows.Forms.Label()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SelectionButton = New System.Windows.Forms.Button()
        Me.AdvancedButton = New System.Windows.Forms.Button()
        Me.ResultsButton = New System.Windows.Forms.Button()
        Me.RetryButton = New System.Windows.Forms.Button()
        Me.ExportLogButton = New System.Windows.Forms.Button()
        Me.TokenButton = New System.Windows.Forms.Button()
        Me.SelectionSummary = New System.Windows.Forms.Label()
        Me.Subtitle = New System.Windows.Forms.Label()
        Me.RepositoryTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.RepositoryButton = New GitHub_Repo_Cloner.UI.IconButton()
        Me.OptionsPanel = New System.Windows.Forms.Panel()
        Me.OwnerLabel = New System.Windows.Forms.Label()
        Me.OwnerInput = New System.Windows.Forms.TextBox()
        Me.DelayLabel = New System.Windows.Forms.Label()
        Me.DelayInputFrame = New GitHub_Repo_Cloner.UI.InputBorderFrame()
        Me.DelayInput = New System.Windows.Forms.NumericUpDown()
        Me.StartButton = New System.Windows.Forms.Button()
        Me.CancelRunButton = New System.Windows.Forms.Button()
        Me.DestinationLabel = New System.Windows.Forms.Label()
        Me.DestinationInput = New System.Windows.Forms.TextBox()
        Me.BrowseButton = New System.Windows.Forms.Button()
        Me.ProgressPanel = New System.Windows.Forms.Panel()
        Me.BatchHeading = New System.Windows.Forms.Label()
        Me.BatchCounter = New System.Windows.Forms.Label()
        Me.TotalCount = New System.Windows.Forms.Label()
        Me.ClonedCount = New System.Windows.Forms.Label()
        Me.SkippedCount = New System.Windows.Forms.Label()
        Me.FailedCount = New System.Windows.Forms.Label()
        Me.BatchBar = New GitHub_Repo_Cloner.UI.ProgressTrack()
        Me.CurrentRepo = New System.Windows.Forms.Label()
        Me.TransferStats = New System.Windows.Forms.Label()
        Me.TransferBar = New GitHub_Repo_Cloner.UI.ProgressTrack()
        Me.ActivityPanel = New System.Windows.Forms.Panel()
        Me.ActivityLabel = New System.Windows.Forms.Label()
        Me.ActivityLog = New System.Windows.Forms.RichTextBox()
        Me.StatusLabel = New System.Windows.Forms.Label()
        Me.UpdateTimer = New System.Windows.Forms.Timer(Me.components)
        Me.OptionsPanel.SuspendLayout()
        Me.DelayInputFrame.SuspendLayout()
        CType(Me.DelayInput, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ProgressPanel.SuspendLayout()
        Me.ActivityPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'TokenButton
        '
        Me.TokenButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TokenButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.TokenButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.TokenButton.ForeColor = System.Drawing.Color.Gainsboro
        Me.TokenButton.Location = New System.Drawing.Point(640, 11)
        Me.TokenButton.Name = "TokenButton"
        Me.TokenButton.Size = New System.Drawing.Size(136, 34)
        Me.TokenButton.TabIndex = 3
        Me.TokenButton.Text = "API token…"
        '
        'SelectionSummary
        '
        Me.SelectionSummary.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.SelectionSummary.TabIndex = 7
        Me.SelectionSummary.Location = New Point(24, 665)
        Me.SelectionSummary.Size = New Size(804, 24)
        Me.SelectionSummary.TextAlign = ContentAlignment.MiddleLeft
        Me.SelectionSummary.AutoEllipsis = True
        Me.SelectionSummary.ForeColor = Color.FromArgb(139, 148, 158)
        Me.SelectionSummary.Text = "Repositories to process: all public repositories"
        Me.SelectionSummary.Name = "SelectionSummary"
        '
        'Subtitle
        '
        Me.Subtitle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Subtitle.AutoEllipsis = True
        Me.Subtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.Subtitle.Location = New System.Drawing.Point(22, 12)
        Me.Subtitle.Name = "Subtitle"
        Me.Subtitle.Size = New System.Drawing.Size(430, 34)
        Me.Subtitle.TabIndex = 5
        Me.Subtitle.Text = "Clone an account’s public repositories."
        Me.Subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'RepositoryButton
        '
        Me.RepositoryButton.AccessibleName = "Open the project on GitHub"
        Me.RepositoryButton.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.RepositoryButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RepositoryButton.BackColor = System.Drawing.Color.Transparent
        Me.RepositoryButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RepositoryButton.Location = New System.Drawing.Point(792, 10)
        Me.RepositoryButton.Name = "RepositoryButton"
        Me.RepositoryButton.Size = New System.Drawing.Size(36, 36)
        Me.RepositoryButton.TabIndex = 4
        Me.RepositoryTip.SetToolTip(Me.RepositoryButton, "Open the project on GitHub")
        '
        'OptionsPanel
        '
        Me.OptionsPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OptionsPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.SelectionButton.Location = New System.Drawing.Point(18, 163)
        Me.SelectionButton.Size = New System.Drawing.Size(205, 34)
        Me.SelectionButton.Name = "SelectionButton"
        Me.SelectionButton.TabIndex = 7
        Me.SelectionButton.Text = "Browse repositories…"
        Me.SelectionButton.UseMnemonic = False
        Me.SelectionButton.FlatStyle = FlatStyle.Flat
        Me.SelectionButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.SelectionButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.SelectionButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.SelectionButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.SelectionButton.UseVisualStyleBackColor = False
        Me.SelectionButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.OptionsPanel.Controls.Add(Me.SelectionButton)
        Me.AdvancedButton.Location = New System.Drawing.Point(230, 163)
        Me.AdvancedButton.Size = New System.Drawing.Size(125, 34)
        Me.AdvancedButton.Name = "AdvancedButton"
        Me.AdvancedButton.TabIndex = 8
        Me.AdvancedButton.Text = "Options…"
        Me.AdvancedButton.UseMnemonic = False
        Me.AdvancedButton.FlatStyle = FlatStyle.Flat
        Me.AdvancedButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.AdvancedButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.AdvancedButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.AdvancedButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.AdvancedButton.UseVisualStyleBackColor = False
        Me.AdvancedButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.OptionsPanel.Controls.Add(Me.AdvancedButton)
        Me.ResultsButton.Location = New System.Drawing.Point(362, 163)
        Me.ResultsButton.Size = New System.Drawing.Size(125, 34)
        Me.ResultsButton.Name = "ResultsButton"
        Me.ResultsButton.TabIndex = 11
        Me.ResultsButton.Text = "Results…"
        Me.ResultsButton.UseMnemonic = False
        Me.ResultsButton.FlatStyle = FlatStyle.Flat
        Me.ResultsButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.ResultsButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.ResultsButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.ResultsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.ResultsButton.UseVisualStyleBackColor = False
        Me.ResultsButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.ResultsButton.Enabled = False
        Me.OptionsPanel.Controls.Add(Me.ResultsButton)
        Me.RetryButton.Location = New System.Drawing.Point(494, 163)
        Me.RetryButton.Size = New System.Drawing.Size(135, 34)
        Me.RetryButton.Name = "RetryButton"
        Me.RetryButton.TabIndex = 12
        Me.RetryButton.Text = "Retry failed"
        Me.RetryButton.UseMnemonic = False
        Me.RetryButton.FlatStyle = FlatStyle.Flat
        Me.RetryButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.RetryButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.RetryButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.RetryButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.RetryButton.UseVisualStyleBackColor = False
        Me.RetryButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.RetryButton.Enabled = False
        Me.OptionsPanel.Controls.Add(Me.RetryButton)
        Me.ExportLogButton.Location = New System.Drawing.Point(636, 163)
        Me.ExportLogButton.Size = New System.Drawing.Size(152, 34)
        Me.ExportLogButton.Name = "ExportLogButton"
        Me.ExportLogButton.TabIndex = 13
        Me.ExportLogButton.Text = "Export log…"
        Me.ExportLogButton.UseMnemonic = False
        Me.ExportLogButton.FlatStyle = FlatStyle.Flat
        Me.ExportLogButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.ExportLogButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.ExportLogButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.ExportLogButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.ExportLogButton.UseVisualStyleBackColor = False
        Me.ExportLogButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.ExportLogButton.Enabled = False
        Me.OptionsPanel.Controls.Add(Me.ExportLogButton)
        Me.OptionsPanel.Controls.Add(Me.OwnerLabel)
        Me.OptionsPanel.Controls.Add(Me.OwnerInput)
        Me.OptionsPanel.Controls.Add(Me.DelayLabel)
        Me.OptionsPanel.Controls.Add(Me.DelayInputFrame)
        Me.OptionsPanel.Controls.Add(Me.StartButton)
        Me.OptionsPanel.Controls.Add(Me.CancelRunButton)
        Me.OptionsPanel.Controls.Add(Me.DestinationLabel)
        Me.OptionsPanel.Controls.Add(Me.DestinationInput)
        Me.OptionsPanel.Controls.Add(Me.BrowseButton)
        Me.OptionsPanel.Location = New System.Drawing.Point(22, 57)
        Me.OptionsPanel.Name = "OptionsPanel"
        Me.OptionsPanel.Size = New System.Drawing.Size(806, 210)
        Me.OptionsPanel.TabIndex = 0
        Me.OptionsPanel.TabStop = False
        '
        'OwnerLabel
        '
        Me.OwnerLabel.AutoEllipsis = True
        Me.OwnerLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.OwnerLabel.Location = New System.Drawing.Point(17, 12)
        Me.OwnerLabel.Name = "OwnerLabel"
        Me.OwnerLabel.Size = New System.Drawing.Size(185, 24)
        Me.OwnerLabel.TabIndex = 0
        Me.OwnerLabel.Text = "GitHub username"
        Me.OwnerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.OwnerLabel.UseMnemonic = False
        '
        'OwnerInput
        '
        Me.OwnerInput.AccessibleName = "GitHub username"
        Me.OwnerInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.OwnerInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.OwnerInput.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.OwnerInput.Location = New System.Drawing.Point(18, 41)
        Me.OwnerInput.Name = "OwnerInput"
        Me.OwnerInput.Size = New System.Drawing.Size(196, 26)
        Me.OwnerInput.TabIndex = 1
        '
        'DelayLabel
        '
        Me.DelayLabel.AutoEllipsis = True
        Me.DelayLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.DelayLabel.Location = New System.Drawing.Point(227, 12)
        Me.DelayLabel.Name = "DelayLabel"
        Me.DelayLabel.Size = New System.Drawing.Size(280, 24)
        Me.DelayLabel.TabIndex = 2
        Me.DelayLabel.Text = "Delay between downloads (in seconds)"
        Me.DelayLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.DelayLabel.UseMnemonic = False
        '
        'DelayInputFrame
        '
        Me.DelayInputFrame.BackColor = System.Drawing.Color.FromArgb(13, 17, 23)
        Me.DelayInputFrame.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DelayInputFrame.Controls.Add(Me.DelayInput)
        Me.DelayInputFrame.Location = New System.Drawing.Point(228, 41)
        Me.DelayInputFrame.Name = "DelayInputFrame"
        Me.DelayInputFrame.Size = New System.Drawing.Size(112, 26)
        Me.DelayInputFrame.TabIndex = 3
        Me.DelayInputFrame.TabStop = False
        '
        'DelayInput
        '
        Me.DelayInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.DelayInput.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DelayInput.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.DelayInput.Location = New System.Drawing.Point(0, 0)
        Me.DelayInput.Maximum = New Decimal(New Integer() {3600, 0, 0, 0})
        Me.DelayInput.Name = "DelayInput"
        Me.DelayInput.Size = New System.Drawing.Size(110, 24)
        Me.DelayInput.TabIndex = 0
        Me.DelayInput.Value = New Decimal(New Integer() {2, 0, 0, 0})
        '
        'StartButton
        '
        Me.StartButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.StartButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.StartButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(65, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(136, Byte), Integer))
        Me.StartButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.StartButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(47, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(121, Byte), Integer))
        Me.StartButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.StartButton.ForeColor = System.Drawing.Color.White
        Me.StartButton.Location = New System.Drawing.Point(508, 35)
        Me.StartButton.Name = "StartButton"
        Me.StartButton.Size = New System.Drawing.Size(152, 40)
        Me.StartButton.TabIndex = 9
        Me.StartButton.Text = "&Start cloning"
        Me.StartButton.UseVisualStyleBackColor = False
        '
        'CancelRunButton
        '
        Me.CancelRunButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CancelRunButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.CancelRunButton.Enabled = False
        Me.CancelRunButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.CancelRunButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(106, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.CancelRunButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.CancelRunButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CancelRunButton.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.CancelRunButton.Location = New System.Drawing.Point(665, 35)
        Me.CancelRunButton.Name = "CancelRunButton"
        Me.CancelRunButton.Size = New System.Drawing.Size(123, 40)
        Me.CancelRunButton.TabIndex = 10
        Me.CancelRunButton.Text = "&Cancel"
        Me.CancelRunButton.UseVisualStyleBackColor = False
        '
        'DestinationLabel
        '
        Me.DestinationLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DestinationLabel.AutoEllipsis = True
        Me.DestinationLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.DestinationLabel.Location = New System.Drawing.Point(17, 89)
        Me.DestinationLabel.Name = "DestinationLabel"
        Me.DestinationLabel.Size = New System.Drawing.Size(642, 24)
        Me.DestinationLabel.TabIndex = 4
        Me.DestinationLabel.Text = "Destination folder"
        Me.DestinationLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.DestinationLabel.UseMnemonic = False
        '
        'DestinationInput
        '
        Me.DestinationInput.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DestinationInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.DestinationInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DestinationInput.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.DestinationInput.Location = New System.Drawing.Point(18, 120)
        Me.DestinationInput.Name = "DestinationInput"
        Me.DestinationInput.Size = New System.Drawing.Size(641, 26)
        Me.DestinationInput.TabIndex = 5
        '
        'BrowseButton
        '
        Me.BrowseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BrowseButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(38, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.BrowseButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.BrowseButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(46, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.BrowseButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.BrowseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BrowseButton.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.BrowseButton.Location = New System.Drawing.Point(665, 114)
        Me.BrowseButton.Name = "BrowseButton"
        Me.BrowseButton.Size = New System.Drawing.Size(123, 36)
        Me.BrowseButton.TabIndex = 6
        Me.BrowseButton.Text = "&Browse…"
        Me.BrowseButton.UseVisualStyleBackColor = False
        '
        'ProgressPanel
        '
        Me.ProgressPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.StatisticsLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.StatisticsLabel.AutoEllipsis = True
        Me.StatisticsLabel.Name = "StatisticsLabel"
        Me.StatisticsLabel.TabIndex = 10
        Me.StatisticsLabel.UseMnemonic = False
        Me.StatisticsLabel.Location = New Point(18, 152)
        Me.StatisticsLabel.Size = New Size(770, 26)
        Me.StatisticsLabel.ForeColor = Color.FromArgb(139, 148, 158)
        Me.StatisticsLabel.Text = "Elapsed —  ·  Reported transfer —  ·  Avg. rate —"
        Me.StatisticsLabel.TextAlign = ContentAlignment.MiddleLeft
        Me.ProgressPanel.Controls.Add(Me.StatisticsLabel)
        Me.NotificationTimer.Interval = 10000
        Me.ProgressPanel.Controls.Add(Me.BatchHeading)
        Me.ProgressPanel.Controls.Add(Me.BatchCounter)
        Me.ProgressPanel.Controls.Add(Me.TotalCount)
        Me.ProgressPanel.Controls.Add(Me.ClonedCount)
        Me.ProgressPanel.Controls.Add(Me.SkippedCount)
        Me.ProgressPanel.Controls.Add(Me.FailedCount)
        Me.ProgressPanel.Controls.Add(Me.BatchBar)
        Me.ProgressPanel.Controls.Add(Me.CurrentRepo)
        Me.ProgressPanel.Controls.Add(Me.TransferStats)
        Me.ProgressPanel.Controls.Add(Me.TransferBar)
        Me.ProgressPanel.Location = New System.Drawing.Point(22, 276)
        Me.ProgressPanel.Name = "ProgressPanel"
        Me.ProgressPanel.Size = New System.Drawing.Size(806, 185)
        Me.ProgressPanel.TabIndex = 1
        Me.ProgressPanel.TabStop = False
        '
        'BatchHeading
        '
        Me.BatchHeading.AutoEllipsis = True
        Me.BatchHeading.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!)
        Me.BatchHeading.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.BatchHeading.Location = New System.Drawing.Point(17, 10)
        Me.BatchHeading.Name = "BatchHeading"
        Me.BatchHeading.Size = New System.Drawing.Size(290, 27)
        Me.BatchHeading.TabIndex = 0
        Me.BatchHeading.Text = "Batch progress"
        Me.BatchHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'BatchCounter
        '
        Me.BatchCounter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BatchCounter.AutoEllipsis = True
        Me.BatchCounter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.BatchCounter.Location = New System.Drawing.Point(479, 10)
        Me.BatchCounter.Name = "BatchCounter"
        Me.BatchCounter.Size = New System.Drawing.Size(309, 27)
        Me.BatchCounter.TabIndex = 1
        Me.BatchCounter.Text = "0 processed"
        Me.BatchCounter.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TotalCount
        '
        Me.TotalCount.AutoEllipsis = True
        Me.TotalCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.TotalCount.Location = New System.Drawing.Point(18, 40)
        Me.TotalCount.Name = "TotalCount"
        Me.TotalCount.Size = New System.Drawing.Size(123, 23)
        Me.TotalCount.TabIndex = 2
        Me.TotalCount.Text = "Total  —"
        Me.TotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ClonedCount
        '
        Me.ClonedCount.AutoEllipsis = True
        Me.ClonedCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.ClonedCount.Location = New System.Drawing.Point(153, 40)
        Me.ClonedCount.Name = "ClonedCount"
        Me.ClonedCount.Size = New System.Drawing.Size(134, 23)
        Me.ClonedCount.TabIndex = 3
        Me.ClonedCount.Text = "Cloned  0"
        Me.ClonedCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'SkippedCount
        '
        Me.SkippedCount.AutoEllipsis = True
        Me.SkippedCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.SkippedCount.Location = New System.Drawing.Point(299, 40)
        Me.SkippedCount.Name = "SkippedCount"
        Me.SkippedCount.Size = New System.Drawing.Size(142, 23)
        Me.SkippedCount.TabIndex = 4
        Me.SkippedCount.Text = "Skipped  0"
        Me.SkippedCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FailedCount
        '
        Me.FailedCount.AutoEllipsis = True
        Me.FailedCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.FailedCount.Location = New System.Drawing.Point(453, 40)
        Me.FailedCount.Name = "FailedCount"
        Me.FailedCount.Size = New System.Drawing.Size(130, 23)
        Me.FailedCount.TabIndex = 5
        Me.FailedCount.Text = "Failed  0"
        Me.FailedCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'BatchBar
        '
        Me.BatchBar.AccessibleName = "Batch completion"
        Me.BatchBar.AccessibleRole = System.Windows.Forms.AccessibleRole.ProgressBar
        Me.BatchBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BatchBar.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.BatchBar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(63, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.BatchBar.Location = New System.Drawing.Point(18, 68)
        Me.BatchBar.Name = "BatchBar"
        Me.BatchBar.Size = New System.Drawing.Size(770, 10)
        Me.BatchBar.TabIndex = 6
        Me.BatchBar.TabStop = False
        '
        'CurrentRepo
        '
        Me.CurrentRepo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CurrentRepo.AutoEllipsis = True
        Me.CurrentRepo.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!)
        Me.CurrentRepo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.CurrentRepo.Location = New System.Drawing.Point(18, 81)
        Me.CurrentRepo.Name = "CurrentRepo"
        Me.CurrentRepo.Size = New System.Drawing.Size(770, 31)
        Me.CurrentRepo.TabIndex = 7
        Me.CurrentRepo.Text = "No active repository"
        Me.CurrentRepo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TransferStats
        '
        Me.TransferStats.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TransferStats.AutoEllipsis = True
        Me.TransferStats.ForeColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.TransferStats.Location = New System.Drawing.Point(18, 111)
        Me.TransferStats.Name = "TransferStats"
        Me.TransferStats.Size = New System.Drawing.Size(770, 25)
        Me.TransferStats.TabIndex = 8
        Me.TransferStats.Text = "Received —  ·  Rate —"
        Me.TransferStats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TransferBar
        '
        Me.TransferBar.AccessibleName = "Git phase progress"
        Me.TransferBar.AccessibleRole = System.Windows.Forms.AccessibleRole.ProgressBar
        Me.TransferBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TransferBar.BackColor = System.Drawing.Color.FromArgb(CType(CType(48, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.TransferBar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(88, Byte), Integer), CType(CType(166, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TransferBar.Location = New System.Drawing.Point(18, 143)
        Me.TransferBar.Name = "TransferBar"
        Me.TransferBar.Size = New System.Drawing.Size(770, 5)
        Me.TransferBar.TabIndex = 9
        Me.TransferBar.TabStop = False
        '
        'ActivityPanel
        '
        Me.ActivityPanel.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ActivityPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.ActivityPanel.Controls.Add(Me.ActivityLabel)
        Me.ActivityPanel.Controls.Add(Me.ActivityLog)
        Me.ActivityPanel.Location = New System.Drawing.Point(22, 470)
        Me.ActivityPanel.Name = "ActivityPanel"
        Me.ActivityPanel.Size = New System.Drawing.Size(806, 168)
        Me.ActivityPanel.TabIndex = 2
        Me.ActivityPanel.TabStop = False
        '
        'ActivityLabel
        '
        Me.ActivityLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ActivityLabel.AutoEllipsis = True
        Me.ActivityLabel.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!)
        Me.ActivityLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ActivityLabel.Location = New System.Drawing.Point(17, 8)
        Me.ActivityLabel.Name = "ActivityLabel"
        Me.ActivityLabel.Size = New System.Drawing.Size(773, 28)
        Me.ActivityLabel.TabIndex = 0
        Me.ActivityLabel.Text = "Activity Log"
        Me.ActivityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ActivityLog
        '
        Me.ActivityLog.AccessibleName = "Activity log"
        Me.ActivityLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ActivityLog.BackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.ActivityLog.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.ActivityLog.DetectUrls = False
        Me.ActivityLog.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.ActivityLog.ForeColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.ActivityLog.Location = New System.Drawing.Point(18, 43)
        Me.ActivityLog.MaxLength = 0
        Me.ActivityLog.Name = "ActivityLog"
        Me.ActivityLog.ReadOnly = True
        Me.ActivityLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.ActivityLog.Size = New System.Drawing.Size(770, 110)
        Me.ActivityLog.TabIndex = 1
        Me.ActivityLog.Text = ""
        '
        'StatusLabel
        '
        Me.StatusLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.StatusLabel.AutoEllipsis = True
        Me.StatusLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(139, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.StatusLabel.Location = New System.Drawing.Point(24, 641)
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(804, 24)
        Me.StatusLabel.TabIndex = 6
        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'UpdateTimer
        '
        Me.UpdateTimer.Interval = 90
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(23, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(850, 697)
        Me.Controls.Add(Me.SelectionSummary)
        Me.Controls.Add(Me.TokenButton)
        Me.Controls.Add(Me.Subtitle)
        Me.Controls.Add(Me.RepositoryButton)
        Me.Controls.Add(Me.OptionsPanel)
        Me.Controls.Add(Me.ProgressPanel)
        Me.Controls.Add(Me.ActivityPanel)
        Me.Controls.Add(Me.StatusLabel)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(866, 723)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "GitHub Repo Cloner 2.0.0"
        Me.OptionsPanel.ResumeLayout(False)
        Me.OptionsPanel.PerformLayout()
        CType(Me.DelayInput, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DelayInputFrame.ResumeLayout(False)
        Me.DelayInputFrame.PerformLayout()
        Me.ProgressPanel.ResumeLayout(False)
        Me.ActivityPanel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    ''' <summary>
    ''' The command that opens the repository selection browser.
    ''' </summary>
    Friend WithEvents SelectionButton As Button

    ''' <summary>
    ''' The command that opens the batch options dialog.
    ''' </summary>
    Friend WithEvents AdvancedButton As Button

    ''' <summary>
    ''' The command that opens the most recent batch results.
    ''' </summary>
    Friend WithEvents ResultsButton As Button

    ''' <summary>
    ''' The command that retries failed repositories from the last batch.
    ''' </summary>
    Friend WithEvents RetryButton As Button

    ''' <summary>
    ''' The command that exports the current activity log.
    ''' </summary>
    Friend WithEvents ExportLogButton As Button

    ''' <summary>
    ''' The label displaying elapsed time and aggregate reported transfer statistics.
    ''' </summary>
    Friend WithEvents StatisticsLabel As Label

    ''' <summary>
    ''' The notification component used to report batch completion.
    ''' </summary>
    Friend WithEvents CompletionNotification As NotifyIcon

    ''' <summary>
    ''' The timer controlling the lifetime of the completion notification.
    ''' </summary>
    Friend WithEvents NotificationTimer As Timer

    ''' <summary>
    ''' The label describing the application's purpose.
    ''' </summary>
    Friend WithEvents Subtitle As Label

    ''' <summary>
    ''' The icon button opening the application's GitHub project.
    ''' </summary>
    Friend WithEvents RepositoryButton As UI.IconButton

    ''' <summary>
    ''' The command that opens the API token editor.
    ''' </summary>
    Friend WithEvents TokenButton As Button

    ''' <summary>
    ''' The label describing the repository selection to be processed.
    ''' </summary>
    Friend WithEvents SelectionSummary As Label

    ''' <summary>
    ''' The tooltip component providing help for the repository shortcut and other assigned controls.
    ''' </summary>
    Friend WithEvents RepositoryTip As ToolTip

    ''' <summary>
    ''' The container for account, destination and batch action controls.
    ''' </summary>
    Friend WithEvents OptionsPanel As Panel

    ''' <summary>
    ''' The caption identifying the GitHub account editor.
    ''' </summary>
    Friend WithEvents OwnerLabel As Label

    ''' <summary>
    ''' The editor for the GitHub user or organization name.
    ''' </summary>
    Friend WithEvents OwnerInput As TextBox

    ''' <summary>
    ''' The caption identifying the destination directory editor.
    ''' </summary>
    Friend WithEvents DestinationLabel As Label

    ''' <summary>
    ''' The editor for the local destination directory.
    ''' </summary>
    Friend WithEvents DestinationInput As TextBox

    ''' <summary>
    ''' The command that opens the destination folder picker.
    ''' </summary>
    Friend WithEvents BrowseButton As Button

    ''' <summary>
    ''' The caption identifying the delay between downloads.
    ''' </summary>
    Friend WithEvents DelayLabel As Label

    ''' <summary>
    ''' The border container hosting the delay editor.
    ''' </summary>
    Friend WithEvents DelayInputFrame As UI.InputBorderFrame

    ''' <summary>
    ''' The numeric editor for the delay between downloads, in seconds.
    ''' </summary>
    Friend WithEvents DelayInput As NumericUpDown

    ''' <summary>
    ''' The command that starts processing the applied repository selection.
    ''' </summary>
    Friend WithEvents StartButton As Button

    ''' <summary>
    ''' The command that requests cancellation of the current batch.
    ''' </summary>
    Friend WithEvents CancelRunButton As Button

    ''' <summary>
    ''' The container for batch progress and transfer statistics.
    ''' </summary>
    Friend WithEvents ProgressPanel As Panel

    ''' <summary>
    ''' The caption identifying the batch progress section.
    ''' </summary>
    Friend WithEvents BatchHeading As Label

    ''' <summary>
    ''' The label displaying processed and total repository counts.
    ''' </summary>
    Friend WithEvents BatchCounter As Label

    ''' <summary>
    ''' The label displaying the total number of repositories in the batch.
    ''' </summary>
    Friend WithEvents TotalCount As Label

    ''' <summary>
    ''' The label displaying the number of new clones.
    ''' </summary>
    Friend WithEvents ClonedCount As Label

    ''' <summary>
    ''' The label displaying the number of skipped repositories.
    ''' </summary>
    Friend WithEvents SkippedCount As Label

    ''' <summary>
    ''' The label displaying the number of failed repositories.
    ''' </summary>
    Friend WithEvents FailedCount As Label

    ''' <summary>
    ''' The progress track representing the processed fraction of the batch.
    ''' </summary>
    Friend WithEvents BatchBar As UI.ProgressTrack

    ''' <summary>
    ''' The label displaying the current repository and Git phase.
    ''' </summary>
    Friend WithEvents CurrentRepo As Label

    ''' <summary>
    ''' The label displaying the current Git-reported transfer size and rate.
    ''' </summary>
    Friend WithEvents TransferStats As Label

    ''' <summary>
    ''' The progress track representing the current Git phase.
    ''' </summary>
    Friend WithEvents TransferBar As UI.ProgressTrack

    ''' <summary>
    ''' The container for the activity log and its caption.
    ''' </summary>
    Friend WithEvents ActivityPanel As Panel

    ''' <summary>
    ''' The caption identifying the activity log.
    ''' </summary>
    Friend WithEvents ActivityLabel As Label

    ''' <summary>
    ''' The read-only text editor displaying timestamped batch messages.
    ''' </summary>
    Friend WithEvents ActivityLog As RichTextBox

    ''' <summary>
    ''' The label displaying the current operation status or diagnostic.
    ''' </summary>
    Friend WithEvents StatusLabel As Label

    ''' <summary>
    ''' The timer that drains pending progress notifications into the UI.
    ''' </summary>
    Friend WithEvents UpdateTimer As Timer
End Class
