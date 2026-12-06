#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#If NET48 Then

''' <summary>
''' Verifies profile name validation and exact saved-name matching without accessing the registry.
''' </summary>
Public NotInheritable Class ProfileNameTests

    ''' <summary>
    ''' Initializes a new instance of the <see cref="ProfileNameTests"/> class.
    ''' </summary>
    Public Sub New()
    End Sub

    ''' <summary>
    ''' Checks valid names and rejects empty, whitespace-only, overly long or control-containing names.
    ''' </summary>
    <Fact>
    Public Sub NameValidationMatchesStorageRequirements()
        Assert.False(ConfigurationStore.IsValidProfileName(Nothing))
        Assert.False(ConfigurationStore.IsValidProfileName(String.Empty))
        Assert.False(ConfigurationStore.IsValidProfileName("   "))
        Assert.False(ConfigurationStore.IsValidProfileName(New String("a"c, 81)))
        Assert.False(ConfigurationStore.IsValidProfileName("Name" & ChrW(9)))
        Assert.True(ConfigurationStore.IsValidProfileName("My profile"))
        Assert.True(ConfigurationStore.IsValidProfileName(New String("a"c, 80)))
    End Sub

    ''' <summary>
    ''' Checks that only an exact saved name, regardless of case, enables existing-profile actions.
    ''' </summary>
    <Fact>
    Public Sub ExistingProfileMatchIsExactAndCaseInsensitive()
        Dim names As String() = {"My profile", "Other profile"}
        Assert.Null(ConfigurationStore.FindProfileName(Array.Empty(Of String)(), "My profile"))
        Assert.Null(ConfigurationStore.FindProfileName(names, String.Empty))
        Assert.Null(ConfigurationStore.FindProfileName(names, "My"))
        Assert.Null(ConfigurationStore.FindProfileName(names, "New profile"))
        Assert.Equal("My profile", ConfigurationStore.FindProfileName(names, "my PROFILE"))
    End Sub

    ''' <summary>
    ''' Verifies that staged profile operations and edits to loaded options leave the original snapshots untouched.
    ''' </summary>
    <Fact>
    Public Sub DiscardedSessionDoesNotMutateOriginalProfiles()
        Dim original As New Dictionary(Of String, BatchPreferences) From {{"Existing", New BatchPreferences With {.Owner = "original"}}}
        Dim session As New ProfileEditSession(original)
        Assert.False(session.HasActions)
        Dim loaded As BatchPreferences = session.Load("existing")
        loaded.Owner = "changed"
        Assert.True(session.HasActions)
        Assert.Equal("original", session.Load("Existing").Owner)
        session.Save("New", loaded)
        loaded.Owner = "later edit"
        Assert.Equal("changed", session.Load("New").Owner)
        session.Delete("Existing")
        Assert.Equal(New String() {"New"}, session.Names())
        Assert.Single(original)
        Assert.Equal("original", original("Existing").Owner)
    End Sub

    ''' <summary>
    ''' Verifies that acceptance persists final edits only and does not rewrite untouched or loaded-only profiles.
    ''' </summary>
    <Fact>
    Public Sub CommitPersistsOnlyFinalStagedChanges()
        Dim original As New Dictionary(Of String, BatchPreferences) From {
            {"Existing", New BatchPreferences With {.Owner = "old"}},
            {"Remove", New BatchPreferences()}, {"Untouched", New BatchPreferences()}}
        Dim session As New ProfileEditSession(original)
        Dim saved As New Dictionary(Of String, BatchPreferences)(StringComparer.OrdinalIgnoreCase)
        Dim deleted As New List(Of String)()
        Dim loaded As BatchPreferences = session.Load("Untouched")
        loaded.Owner = "not saved"
        session.Save("existing", New BatchPreferences With {.Owner = "updated"})
        session.Save("New", New BatchPreferences With {.Owner = "new"})
        session.Save("Temporary", New BatchPreferences())
        session.Delete("temporary")
        session.Delete("Remove")
        Assert.Empty(saved)
        Assert.Empty(deleted)
        session.Commit(Sub(name As String, value As BatchPreferences) saved.Add(name, value), AddressOf deleted.Add)
        Assert.Equal(2, saved.Count)
        Assert.Equal("updated", saved("Existing").Owner)
        Assert.Equal("new", saved("New").Owner)
        Assert.Equal(New String() {"Remove"}, deleted.ToArray())
    End Sub

    ''' <summary>
    ''' Verifies that loading a profile alone requests a discard warning without persisting any profile edits.
    ''' </summary>
    <Fact>
    Public Sub LoadingAloneDoesNotWriteProfiles()
        Dim session As New ProfileEditSession(New Dictionary(Of String, BatchPreferences) From {{"Existing", New BatchPreferences()}})
        Dim loaded As BatchPreferences = session.Load("Existing")
        Assert.True(session.HasActions)
        Dim writes As Integer = 0
        session.Commit(Sub(name As String, value As BatchPreferences) writes += 1,
                       Sub(name As String) writes += 1)
        Assert.Equal(0, writes)
    End Sub

End Class

#End If
