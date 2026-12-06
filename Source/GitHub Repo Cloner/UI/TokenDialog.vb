Option Strict On
Option Explicit On
Option Infer Off

Imports GitHub_Repo_Cloner.UI

''' <summary>Edits the locally saved token without displaying an existing credential.</summary>
Friend NotInheritable Class TokenDialog
    Inherits Form
    Private ReadOnly input As New TextBox()
    Private ReadOnly hint As New Label()
    Private ReadOnly saveButton As Button

    Public Sub New()
        Me.Text = "GitHub API token"
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.AutoScaleDimensions = New SizeF(96, 96)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(22, 27, 34)
        Me.ForeColor = Color.Gainsboro
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ClientSize = New Size(436, 158)
        Me.hint.SetBounds(16, 10, 404, 46)
        Me.input.SetBounds(16, 62, 404, 28)
        Me.input.AccessibleName = "New GitHub personal access token"
        Me.input.BackColor = Color.FromArgb(13, 17, 23)
        Me.input.ForeColor = Me.ForeColor
        Me.input.UseSystemPasswordChar = True
        Me.Controls.AddRange({Me.hint, Me.input})
        Dim removeButton As Button = Me.MakeButton("Remove saved token", 16, 192)
        Me.saveButton = Me.MakeButton("Save", 240, 86)
        Dim dismiss As Button = Me.MakeButton("Cancel", 334, 86)
        ButtonGlyphs.Attach(removeButton, "Delete")
        ButtonGlyphs.Attach(Me.saveButton, "Save")
        ButtonGlyphs.Attach(dismiss, "Cancel")
        dismiss.DialogResult = DialogResult.Cancel
        Me.AcceptButton = Me.saveButton
        Me.CancelButton = dismiss
        Me.saveButton.Enabled = False
        Me.ActiveControl = Me.input
        AddHandler Me.input.TextChanged, Sub() Me.saveButton.Enabled = Me.input.TextLength > 0
        AddHandler Me.saveButton.Click, Sub() Me.UpdateToken(False)
        AddHandler removeButton.Click, Sub() Me.UpdateToken(True)
        Try
            Dim saved As Boolean = TokenStore.Current.HasSaved()
            removeButton.Enabled = saved
            Me.hint.Text = If(saved, "A token is saved. Enter a new token to replace it.", If(String.IsNullOrEmpty(Environment.GetEnvironmentVariable("GITHUB_TOKEN")), "Optional. Paste a personal access token for repository discovery.", "Using GITHUB_TOKEN from Windows. Saving a token here overrides it."))
        Catch ex As Exception
            Me.hint.Text = "The saved token could not be read. You can replace or remove it."
        End Try
    End Sub

    Private Function MakeButton(caption As String, x As Integer, width As Integer) As Button
        Dim button As New Button With {.Text = caption, .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(33, 38, 45)}
        button.FlatAppearance.BorderColor = Color.FromArgb(69, 78, 89)
        button.SetBounds(x, 108, width, 34)
        Me.Controls.Add(button)
        Return button
    End Function

    Private Sub UpdateToken(remove As Boolean)
        Try
            If remove Then
                TokenStore.Current.Remove()
            Else
                TokenStore.Current.Save(Me.input.Text)
            End If
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try
        Me.input.Clear()
        Me.DialogResult = DialogResult.OK
    End Sub
End Class
