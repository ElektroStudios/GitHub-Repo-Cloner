Option Strict On
Option Explicit On
Option Infer Off

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BatchOptionsDialog
    Inherits Form

    ''' <summary>
    ''' Initializes and configures the batch options dialog's designer-managed controls.
    ''' </summary>
    <DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.SuspendLayout()
        Me.ModeLabel = New Label()
        Me.ModeInputFrame = New UI.InputBorderFrame()
        Me.ModeInput = New ComboBox()
        Me.DepthLabel = New Label()
        Me.DepthInputFrame = New UI.InputBorderFrame()
        Me.DepthInput = New NumericUpDown()
        Me.ExistingLabel = New Label()
        Me.ExistingInputFrame = New UI.InputBorderFrame()
        Me.ExistingInput = New ComboBox()
        Me.ModeHelp = New Label()
        Me.ExistingHelp = New Label()
        Me.RememberInput = New UI.ForkCheckBox()
        Me.NotifyInput = New UI.ForkCheckBox()
        Me.GitLabel = New Label()
        Me.GitInput = New TextBox()
        Me.PickGitButton = New Button()
        Me.ProfileLabel = New Label()
        Me.ProfileInputFrame = New UI.InputBorderFrame()
        Me.ProfileInput = New ComboBox()
        Me.LoadProfileButton = New Button()
        Me.SaveProfileButton = New Button()
        Me.DeleteProfileButton = New Button()
        Me.ProfileSummary = New Label()
        Me.OkayButton = New Button()
        Me.DismissButton = New Button()
        Me.ModeLabel.Name = "ModeLabel"
        Me.ModeLabel.TabIndex = 0
        Me.ModeLabel.Location = New Point(16, 16)
        Me.ModeLabel.Size = New Size(220, 25)
        Me.ModeLabel.Text = "Clone mode"
        Me.Controls.Add(Me.ModeLabel)
        Me.ModeInputFrame.SuspendLayout()
        Me.ModeInputFrame.Name = "ModeInputFrame"
        Me.ModeInputFrame.BackColor = Color.FromArgb(13, 17, 23)
        Me.ModeInputFrame.BorderStyle = BorderStyle.FixedSingle
        Me.ModeInputFrame.Location = New Point(16, 44)
        Me.ModeInputFrame.Size = New Size(340, 30)
        Me.ModeInputFrame.TabIndex = 1
        Me.ModeInputFrame.TabStop = False
        Me.ModeInput.Name = "ModeInput"
        Me.ModeInput.TabIndex = 0
        Me.ModeInput.Location = New Point(-1, -1)
        Me.ModeInput.Size = New Size(340, 30)
        Me.ModeInput.BackColor = Color.FromArgb(13, 17, 23)
        Me.ModeInput.ForeColor = Color.FromArgb(230, 237, 243)
        Me.ModeInput.FlatStyle = FlatStyle.Flat
        Me.ModeInput.DropDownStyle = ComboBoxStyle.DropDownList
        Me.ModeInput.Items.AddRange(New Object() {"Full history (standard clone)", "Recent commits only (shallow clone)", "Download older file contents on demand"})
        Me.ModeInputFrame.Controls.Add(Me.ModeInput)
        Me.Controls.Add(Me.ModeInputFrame)
        Me.ModeInputFrame.ResumeLayout(False)
        Me.DepthLabel.Name = "DepthLabel"
        Me.DepthLabel.TabIndex = 2
        Me.DepthLabel.Location = New Point(382, 16)
        Me.DepthLabel.Size = New Size(150, 25)
        Me.DepthLabel.Text = "History depth"
        Me.Controls.Add(Me.DepthLabel)
        Me.DepthInputFrame.SuspendLayout()
        Me.DepthInputFrame.Name = "DepthInputFrame"
        Me.DepthInputFrame.BackColor = Color.FromArgb(13, 17, 23)
        Me.DepthInputFrame.BorderStyle = BorderStyle.FixedSingle
        Me.DepthInputFrame.Location = New Point(382, 44)
        Me.DepthInputFrame.Size = New Size(150, 30)
        Me.DepthInputFrame.TabIndex = 3
        Me.DepthInputFrame.TabStop = False
        Me.DepthInput.Name = "DepthInput"
        Me.DepthInput.TabIndex = 0
        Me.DepthInput.Location = New Point(0, 0)
        Me.DepthInput.Size = New Size(148, 28)
        Me.DepthInput.BackColor = Color.FromArgb(13, 17, 23)
        Me.DepthInput.ForeColor = Color.FromArgb(230, 237, 243)
        Me.DepthInput.BorderStyle = BorderStyle.None
        Me.DepthInput.Minimum = 1
        Me.DepthInput.Maximum = 1000000
        Me.DepthInput.Value = 1
        Me.DepthInputFrame.Controls.Add(Me.DepthInput)
        Me.Controls.Add(Me.DepthInputFrame)
        Me.DepthInputFrame.ResumeLayout(False)
        Me.ModeHelp.Name = "ModeHelp"
        Me.ModeHelp.TabIndex = 4
        Me.ModeHelp.Location = New Point(16, 78)
        Me.ModeHelp.Size = New Size(516, 58)
        Me.ModeHelp.ForeColor = Color.FromArgb(139, 148, 158)
        Me.Controls.Add(Me.ModeHelp)
        Me.ExistingLabel.Name = "ExistingLabel"
        Me.ExistingLabel.TabIndex = 5
        Me.ExistingLabel.Location = New Point(16, 141)
        Me.ExistingLabel.Size = New Size(400, 25)
        Me.ExistingLabel.Text = "Existing repositories"
        Me.Controls.Add(Me.ExistingLabel)
        Me.ExistingInputFrame.SuspendLayout()
        Me.ExistingInputFrame.Name = "ExistingInputFrame"
        Me.ExistingInputFrame.BackColor = Color.FromArgb(13, 17, 23)
        Me.ExistingInputFrame.BorderStyle = BorderStyle.FixedSingle
        Me.ExistingInputFrame.Location = New Point(16, 169)
        Me.ExistingInputFrame.Size = New Size(516, 30)
        Me.ExistingInputFrame.TabIndex = 6
        Me.ExistingInputFrame.TabStop = False
        Me.ExistingInput.Name = "ExistingInput"
        Me.ExistingInput.TabIndex = 0
        Me.ExistingInput.Location = New Point(-1, -1)
        Me.ExistingInput.Size = New Size(516, 30)
        Me.ExistingInput.BackColor = Color.FromArgb(13, 17, 23)
        Me.ExistingInput.ForeColor = Color.FromArgb(230, 237, 243)
        Me.ExistingInput.FlatStyle = FlatStyle.Flat
        Me.ExistingInput.DropDownStyle = ComboBoxStyle.DropDownList
        Me.ExistingInput.Items.AddRange(New Object() {"Skip existing copies (recommended)", "Fetch remote changes only", "Update local files safely (fast-forward)"})
        Me.ExistingInputFrame.Controls.Add(Me.ExistingInput)
        Me.Controls.Add(Me.ExistingInputFrame)
        Me.ExistingInputFrame.ResumeLayout(False)
        Me.ExistingHelp.Name = "ExistingHelp"
        Me.ExistingHelp.TabIndex = 7
        Me.ExistingHelp.Location = New Point(16, 203)
        Me.ExistingHelp.Size = New Size(516, 58)
        Me.ExistingHelp.ForeColor = Color.FromArgb(139, 148, 158)
        Me.Controls.Add(Me.ExistingHelp)
        Me.RememberInput.Name = "RememberInput"
        Me.RememberInput.TabIndex = 8
        Me.RememberInput.Location = New Point(16, 265)
        Me.RememberInput.Size = New Size(516, 28)
        Me.RememberInput.Text = "Remember last configuration"
        Me.Controls.Add(Me.RememberInput)
        Me.NotifyInput.Name = "NotifyInput"
        Me.NotifyInput.TabIndex = 9
        Me.NotifyInput.Location = New Point(16, 298)
        Me.NotifyInput.Size = New Size(516, 28)
        Me.NotifyInput.Text = "Notify when finished"
        Me.Controls.Add(Me.NotifyInput)
        Me.GitLabel.Name = "GitLabel"
        Me.GitLabel.TabIndex = 10
        Me.GitLabel.Location = New Point(16, 337)
        Me.GitLabel.Size = New Size(516, 25)
        Me.GitLabel.Text = "Git executable (leave blank to detect automatically)"
        Me.Controls.Add(Me.GitLabel)
        Me.GitInput.Name = "GitInput"
        Me.GitInput.TabIndex = 11
        Me.GitInput.Location = New Point(16, 365)
        Me.GitInput.Size = New Size(405, 28)
        Me.GitInput.BackColor = Color.FromArgb(13, 17, 23)
        Me.GitInput.ForeColor = Color.FromArgb(230, 237, 243)
        Me.GitInput.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(Me.GitInput)
        Me.PickGitButton.Name = "PickGitButton"
        Me.PickGitButton.TabIndex = 12
        Me.PickGitButton.Location = New Point(427, 362)
        Me.PickGitButton.Size = New Size(105, 33)
        Me.PickGitButton.Text = "Browse…"
        Me.PickGitButton.FlatStyle = FlatStyle.Flat
        Me.PickGitButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.PickGitButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.PickGitButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.PickGitButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.PickGitButton.UseVisualStyleBackColor = False
        Me.PickGitButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.PickGitButton.UseMnemonic = False
        Me.Controls.Add(Me.PickGitButton)
        Me.ProfileLabel.Name = "ProfileLabel"
        Me.ProfileLabel.TabIndex = 13
        Me.ProfileLabel.Location = New Point(16, 412)
        Me.ProfileLabel.Size = New Size(516, 25)
        Me.ProfileLabel.Text = "Profile name (enter a new name or select a saved profile)"
        Me.Controls.Add(Me.ProfileLabel)
        Me.ProfileInputFrame.SuspendLayout()
        Me.ProfileInputFrame.Name = "ProfileInputFrame"
        Me.ProfileInputFrame.BackColor = Color.FromArgb(13, 17, 23)
        Me.ProfileInputFrame.BorderStyle = BorderStyle.FixedSingle
        Me.ProfileInputFrame.Location = New Point(16, 441)
        Me.ProfileInputFrame.Size = New Size(516, 30)
        Me.ProfileInputFrame.TabIndex = 14
        Me.ProfileInputFrame.TabStop = False
        Me.ProfileInput.Name = "ProfileInput"
        Me.ProfileInput.TabIndex = 0
        Me.ProfileInput.Location = New Point(-1, -1)
        Me.ProfileInput.Size = New Size(516, 30)
        Me.ProfileInput.BackColor = Color.FromArgb(13, 17, 23)
        Me.ProfileInput.ForeColor = Color.FromArgb(230, 237, 243)
        Me.ProfileInput.FlatStyle = FlatStyle.Flat
        Me.ProfileInput.DropDownStyle = ComboBoxStyle.DropDown
        Me.ProfileInputFrame.Controls.Add(Me.ProfileInput)
        Me.Controls.Add(Me.ProfileInputFrame)
        Me.ProfileInputFrame.ResumeLayout(False)
        Me.LoadProfileButton.Name = "LoadProfileButton"
        Me.LoadProfileButton.TabIndex = 15
        Me.LoadProfileButton.Location = New Point(16, 479)
        Me.LoadProfileButton.Size = New Size(164, 34)
        Me.LoadProfileButton.Text = "Load"
        Me.LoadProfileButton.Enabled = False
        Me.LoadProfileButton.FlatStyle = FlatStyle.Flat
        Me.LoadProfileButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.LoadProfileButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.LoadProfileButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.LoadProfileButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.LoadProfileButton.UseVisualStyleBackColor = False
        Me.LoadProfileButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.LoadProfileButton.UseMnemonic = False
        Me.Controls.Add(Me.LoadProfileButton)
        Me.SaveProfileButton.Name = "SaveProfileButton"
        Me.SaveProfileButton.TabIndex = 16
        Me.SaveProfileButton.Location = New Point(192, 479)
        Me.SaveProfileButton.Size = New Size(164, 34)
        Me.SaveProfileButton.Text = "Save"
        Me.SaveProfileButton.Enabled = False
        Me.SaveProfileButton.FlatStyle = FlatStyle.Flat
        Me.SaveProfileButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.SaveProfileButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.SaveProfileButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.SaveProfileButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.SaveProfileButton.UseVisualStyleBackColor = False
        Me.SaveProfileButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.SaveProfileButton.UseMnemonic = False
        Me.Controls.Add(Me.SaveProfileButton)
        Me.DeleteProfileButton.Name = "DeleteProfileButton"
        Me.DeleteProfileButton.TabIndex = 17
        Me.DeleteProfileButton.Location = New Point(368, 479)
        Me.DeleteProfileButton.Size = New Size(164, 34)
        Me.DeleteProfileButton.Text = "Delete"
        Me.DeleteProfileButton.Enabled = False
        Me.DeleteProfileButton.FlatStyle = FlatStyle.Flat
        Me.DeleteProfileButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.DeleteProfileButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.DeleteProfileButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.DeleteProfileButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.DeleteProfileButton.UseVisualStyleBackColor = False
        Me.DeleteProfileButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.DeleteProfileButton.UseMnemonic = False
        Me.Controls.Add(Me.DeleteProfileButton)
        Me.ProfileSummary.Name = "ProfileSummary"
        Me.ProfileSummary.TabIndex = 18
        Me.ProfileSummary.Location = New Point(16, 524)
        Me.ProfileSummary.Size = New Size(516, 60)
        Me.ProfileSummary.AutoEllipsis = True
        Me.Controls.Add(Me.ProfileSummary)
        Me.OkayButton.Name = "OkayButton"
        Me.OkayButton.TabIndex = 19
        Me.OkayButton.Location = New Point(330, 591)
        Me.OkayButton.Size = New Size(98, 36)
        Me.OkayButton.Text = "OK"
        Me.OkayButton.FlatStyle = FlatStyle.Flat
        Me.OkayButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.OkayButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.OkayButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.OkayButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.OkayButton.UseVisualStyleBackColor = False
        Me.OkayButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.OkayButton.UseMnemonic = False
        Me.Controls.Add(Me.OkayButton)
        Me.DismissButton.Name = "DismissButton"
        Me.DismissButton.TabIndex = 20
        Me.DismissButton.Location = New Point(434, 591)
        Me.DismissButton.Size = New Size(98, 36)
        Me.DismissButton.Text = "Cancel"
        Me.DismissButton.FlatStyle = FlatStyle.Flat
        Me.DismissButton.BackColor = Color.FromArgb(33, 38, 45)
        Me.DismissButton.ForeColor = Color.FromArgb(230, 237, 243)
        Me.DismissButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 46, 51)
        Me.DismissButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 54, 61)
        Me.DismissButton.UseVisualStyleBackColor = False
        Me.DismissButton.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61)
        Me.DismissButton.UseMnemonic = False
        Me.DismissButton.DialogResult = DialogResult.Cancel
        Me.Controls.Add(Me.DismissButton)
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.ClientSize = New Size(548, 639)
        Me.BackColor = Color.FromArgb(13, 17, 23)
        Me.ForeColor = Color.FromArgb(230, 237, 243)
        Me.Font = New Font("Segoe UI", 10.0!)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.ShowInTaskbar = False
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.Text = "Batch options"
        Me.ResumeLayout(False)
        Me.PerformLayout()
        Me.ModeInputFrame.PerformLayout()
        Me.DepthInputFrame.PerformLayout()
        Me.ExistingInputFrame.PerformLayout()
        Me.ProfileInputFrame.PerformLayout()
    End Sub

    ''' <summary>
    ''' The caption identifying the clone mode selector.
    ''' </summary>
    Friend WithEvents ModeLabel As Label

    ''' <summary>
    ''' The border container hosting the clone mode selector.
    ''' </summary>
    Friend WithEvents ModeInputFrame As UI.InputBorderFrame

    ''' <summary>
    ''' The selector for the Git clone mode.
    ''' </summary>
    Friend WithEvents ModeInput As ComboBox

    ''' <summary>
    ''' The caption identifying the shallow clone history depth.
    ''' </summary>
    Friend WithEvents DepthLabel As Label

    ''' <summary>
    ''' The border container hosting the history depth editor.
    ''' </summary>
    Friend WithEvents DepthInputFrame As UI.InputBorderFrame

    ''' <summary>
    ''' The numeric editor for shallow clone depth.
    ''' </summary>
    Friend WithEvents DepthInput As NumericUpDown

    ''' <summary>
    ''' The caption identifying the existing-repository policy selector.
    ''' </summary>
    Friend WithEvents ExistingLabel As Label

    ''' <summary>
    ''' The border container hosting the existing-repository policy selector.
    ''' </summary>
    Friend WithEvents ExistingInputFrame As UI.InputBorderFrame

    ''' <summary>
    ''' The selector determining how existing local repositories are handled.
    ''' </summary>
    Friend WithEvents ExistingInput As ComboBox

    ''' <summary>
    ''' The label explaining the selected clone mode.
    ''' </summary>
    Friend WithEvents ModeHelp As Label

    ''' <summary>
    ''' The label explaining the selected existing-repository policy.
    ''' </summary>
    Friend WithEvents ExistingHelp As Label

    ''' <summary>
    ''' The checkbox controlling restoration of the last configuration.
    ''' </summary>
    Friend WithEvents RememberInput As UI.ForkCheckBox

    ''' <summary>
    ''' The checkbox controlling optional batch completion notifications.
    ''' </summary>
    Friend WithEvents NotifyInput As UI.ForkCheckBox

    ''' <summary>
    ''' The caption identifying the custom Git executable editor.
    ''' </summary>
    Friend WithEvents GitLabel As Label

    ''' <summary>
    ''' The editor for an optional custom Git executable path.
    ''' </summary>
    Friend WithEvents GitInput As TextBox

    ''' <summary>
    ''' The command that opens the Git executable file picker.
    ''' </summary>
    Friend WithEvents PickGitButton As Button

    ''' <summary>
    ''' The caption explaining how to enter or select a profile name.
    ''' </summary>
    Friend WithEvents ProfileLabel As Label

    ''' <summary>
    ''' The border container hosting the profile name editor.
    ''' </summary>
    Friend WithEvents ProfileInputFrame As UI.InputBorderFrame

    ''' <summary>
    ''' The editable selector for saved profile names.
    ''' </summary>
    Friend WithEvents ProfileInput As ComboBox

    ''' <summary>
    ''' The command that loads a selected profile into the pending configuration.
    ''' </summary>
    Friend WithEvents LoadProfileButton As Button

    ''' <summary>
    ''' The command that adds or replaces a pending profile.
    ''' </summary>
    Friend WithEvents SaveProfileButton As Button

    ''' <summary>
    ''' The command that removes a pending profile.
    ''' </summary>
    Friend WithEvents DeleteProfileButton As Button

    ''' <summary>
    ''' The label explaining the current profile editing state.
    ''' </summary>
    Friend WithEvents ProfileSummary As Label

    ''' <summary>
    ''' The command that accepts the pending options and profile changes.
    ''' </summary>
    Friend WithEvents OkayButton As Button

    ''' <summary>
    ''' The command that cancels the pending changes.
    ''' </summary>
    Friend WithEvents DismissButton As Button
End Class
