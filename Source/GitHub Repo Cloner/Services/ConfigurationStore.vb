#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.IO
Imports System.Xml
Imports System.Xml.Serialization
Imports Microsoft.Win32
Imports GitHub_Repo_Cloner.Core

#End Region

#Region " ConfigurationStore "

''' <summary>
''' Non-secret reusable batch preferences.
''' </summary>
Public NotInheritable Class BatchPreferences

    ''' <summary>
    ''' Initializes a new instance of the <see cref="BatchPreferences"/> class.
    ''' </summary>
    Public Sub New()
    End Sub

    ''' <summary>
    ''' Gets or sets the account name stored in the profile.
    ''' </summary>
    ''' <value>
    ''' The account name stored in the profile.
    ''' </value>
    Public Property Owner As String = String.Empty

    ''' <summary>
    ''' Gets or sets the destination root directory.
    ''' </summary>
    ''' <value>
    ''' The destination root directory.
    ''' </value>
    Public Property Destination As String = String.Empty

    ''' <summary>
    ''' Gets or sets the delay between repository operations, in seconds.
    ''' </summary>
    ''' <value>
    ''' The delay between repository operations, in seconds.
    ''' </value>
    Public Property Delay As Decimal = 2D

    ''' <summary>
    ''' Gets or sets whether forked repositories are eligible.
    ''' </summary>
    ''' <value>
    ''' Whether forked repositories are eligible.
    ''' </value>
    Public Property Forks As Boolean = True

    ''' <summary>
    ''' Gets or sets whether archived repositories are eligible.
    ''' </summary>
    ''' <value>
    ''' Whether archived repositories are eligible.
    ''' </value>
    Public Property Archived As Boolean = True

    ''' <summary>
    ''' Gets or sets the working-copy clone mode.
    ''' </summary>
    ''' <value>
    ''' The working-copy clone mode.
    ''' </value>
    Public Property Mode As CloneMode = CloneMode.Full

    ''' <summary>
    ''' Gets or sets the requested shallow history depth.
    ''' </summary>
    ''' <value>
    ''' The requested shallow history depth.
    ''' </value>
    Public Property Depth As Integer = 1

    ''' <summary>
    ''' Gets or sets the policy for existing repository destinations.
    ''' </summary>
    ''' <value>
    ''' The policy for existing repository destinations.
    ''' </value>
    Public Property Existing As ExistingRepositoryPolicy = ExistingRepositoryPolicy.Skip

    ''' <summary>
    ''' Gets or sets the optional absolute path to the Git executable.
    ''' </summary>
    ''' <value>
    ''' The optional absolute path to the Git executable.
    ''' </value>
    Public Property GitExecutable As String = String.Empty

    ''' <summary>
    ''' Gets or sets whether the last configuration should be restored.
    ''' </summary>
    ''' <value>
    ''' Whether the last configuration should be restored.
    ''' </value>
    Public Property Remember As Boolean = True

    ''' <summary>
    ''' Gets or sets whether completion notifications are requested.
    ''' </summary>
    ''' <value>
    ''' Whether completion notifications are requested.
    ''' </value>
    Public Property Notify As Boolean

    ''' <summary>
    ''' Creates an independent copy of the non-secret configuration.
    ''' </summary>
    ''' <returns>
    ''' A separate configuration instance containing the same values.
    ''' </returns>
    Friend Function Copy() As BatchPreferences
        Return DirectCast(Me.MemberwiseClone(), BatchPreferences)
    End Function
End Class

''' <summary>
''' Stores local preferences and named profiles separately from credentials.
''' </summary>
Friend NotInheritable Class ConfigurationStore

    ''' <summary>
    ''' The current-user registry key containing non-secret preferences.
    ''' </summary>
    Private Const Root As String = "Software\ElektroStudios\GitHub Repo Cloner\Configuration"

    ''' <summary>
    ''' The XML serializer for the non-secret profile schema.
    ''' </summary>
    Private Shared ReadOnly Serializer As New XmlSerializer(GetType(BatchPreferences))

    ''' <summary>
    ''' Prevents a default instance of the <see cref="ConfigurationStore"/> class from being created.
    ''' </summary>
    Private Sub New()
    End Sub

    ''' <summary>
    ''' Reads the persisted remember preference independently of the last configuration.
    ''' </summary>
    ''' <returns>
    ''' True if last-configuration persistence is enabled; otherwise, False.
    ''' </returns>
    Friend Shared Function IsRememberEnabled() As Boolean
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(Root)
            If key Is Nothing Then Return True
            Dim raw As Object = key.GetValue("Remember", 1)
            Return Convert.ToInt32(raw, Globalization.CultureInfo.InvariantCulture) <> 0
        End Using
    End Function

    ''' <summary>
    ''' Reads the saved last configuration, if one exists.
    ''' </summary>
    ''' <returns>
    ''' The stored configuration, or Nothing when it does not exist.
    ''' </returns>
    Friend Shared Function ReadLast() As BatchPreferences
        Return ReadValue(Root, "Last")
    End Function

    ''' <summary>
    ''' Persists the remember preference and saves or removes the last configuration accordingly.
    ''' </summary>
    ''' <param name="value">
    ''' The non-secret preference object to read from or persist.
    ''' </param>
    Friend Shared Sub SaveLast(value As BatchPreferences)
        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(Root)
            key.SetValue("Remember", If(value.Remember, 1, 0), RegistryValueKind.DWord)
        End Using
        If value.Remember Then
            WriteValue(Root, "Last", value)
        Else
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(Root)
                key.DeleteValue("Last", False)
            End Using
        End If
    End Sub

    ''' <summary>
    ''' Enumerates stored profile names in case-insensitive order.
    ''' </summary>
    ''' <returns>
    ''' The stored profile names.
    ''' </returns>
    Friend Shared Function ProfileNames() As String()
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey($"{Root}\Profiles")
            If key Is Nothing Then Return Array.Empty(Of String)()
            Dim names As String() = key.GetValueNames()
            Array.Sort(names, StringComparer.OrdinalIgnoreCase)
            Return names
        End Using
    End Function

    ''' <summary>
    ''' Reads the named profile from current-user storage.
    ''' </summary>
    ''' <param name="name">
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    ''' <returns>
    ''' The named preference object, or Nothing when it does not exist.
    ''' </returns>
    Friend Shared Function ReadProfile(name As String) As BatchPreferences
        Return ReadValue($"{Root}\Profiles", name)
    End Function

    ''' <summary>
    ''' Reads all currently saved profiles for a detached editing session.
    ''' </summary>
    ''' <returns>
    ''' A case-insensitive dictionary of stored profile configurations.
    ''' </returns>
    '''
    ''' <exception cref="InvalidOperationException">
    ''' A listed profile disappeared before it could be read.
    ''' </exception>
    Friend Shared Function ReadProfiles() As Dictionary(Of String, BatchPreferences)
        Dim result As New Dictionary(Of String, BatchPreferences)(StringComparer.OrdinalIgnoreCase)
        For Each name As String In ProfileNames()
            Dim value As BatchPreferences = ReadProfile(name)
            If value Is Nothing Then Throw New InvalidOperationException($"The saved profile '{name}' no longer exists.")
            result.Add(name, value)
        Next
        Return result
    End Function

    ''' <summary>
    ''' Validates the profile name and persists its non-secret settings.
    ''' </summary>
    ''' <param name="name">
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    ''' <param name="value">
    ''' The non-secret preference object to read from or persist.
    ''' </param>
    Friend Shared Sub SaveProfile(name As String, value As BatchPreferences)
        ValidateName(name)
        WriteValue($"{Root}\Profiles", name, value)
    End Sub

    ''' <summary>
    ''' Removes only the specified saved profile.
    ''' </summary>
    ''' <param name="name">
    ''' The name of the saved profile to delete.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The name is invalid or the saved profile no longer exists in the profile key.
    ''' </exception>
    ''' <exception cref="InvalidOperationException">
    ''' The profile key no longer exists.
    ''' </exception>
    Friend Shared Sub DeleteProfile(name As String)
        ValidateName(name)
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey($"{Root}\Profiles", writable:=True)
            If key Is Nothing Then Throw New InvalidOperationException("The saved profile no longer exists.")
            key.DeleteValue(name, throwOnMissingValue:=True)
        End Using
    End Sub

    ''' <summary>
    ''' Determines whether a normalized profile name meets the storage requirements.
    ''' </summary>
    ''' <param name="name">
    ''' The profile name after trimming surrounding whitespace.
    ''' </param>
    ''' <returns>
    ''' <see langword="True"/> if the name is valid; otherwise, <see langword="False"/>.
    ''' </returns>
    Friend Shared Function IsValidProfileName(name As String) As Boolean
        If String.IsNullOrWhiteSpace(name) OrElse name.Length > 80 Then Return False
        For Each character As Char In name
            If Char.IsControl(character) Then Return False
        Next
        Return True
    End Function

    ''' <summary>
    ''' Finds an exact, case-insensitive match in the saved profile names.
    ''' </summary>
    ''' <param name="names">
    ''' The available saved profile names.
    ''' </param>
    ''' <param name="name">
    ''' The normalized profile name to resolve.
    ''' </param>
    ''' <returns>
    ''' The stored name, preserving its original spelling, or <see langword="Nothing"/> if no valid match exists.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' <paramref name="names"/> is <see langword="Nothing"/>.
    ''' </exception>
    Friend Shared Function FindProfileName(names As IEnumerable(Of String), name As String) As String
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(names)
#Else
        If names Is Nothing Then Throw New ArgumentNullException(NameOf(names))
#End If
        If Not IsValidProfileName(name) Then Return Nothing
        For Each savedName As String In names
            If String.Equals(savedName, name, StringComparison.OrdinalIgnoreCase) Then Return savedName
        Next
        Return Nothing
    End Function

    ''' <summary>
    ''' Rejects empty, overly long or control-character-containing profile names.
    ''' </summary>
    ''' <param name="name">
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The profile name is empty, too long or contains a control character.
    ''' </exception>
    Private Shared Sub ValidateName(name As String)
        If Not IsValidProfileName(name) Then
            Throw New ArgumentException("Enter a profile name of 1–80 characters without control characters.")
        End If
    End Sub

    ''' <summary>
    ''' Reads a serialized preference object from the specified registry value.
    ''' </summary>
    ''' <param name="path">
    ''' The registry key or filesystem path, as appropriate.
    ''' </param>
    ''' <param name="name">
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    ''' <returns>
    ''' The deserialized preferences, or Nothing if the value is absent.
    ''' </returns>
    Private Shared Function ReadValue(path As String, name As String) As BatchPreferences
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(path)
            If key Is Nothing Then Return Nothing
            Dim raw As Object = key.GetValue(name, Nothing)
            If raw Is Nothing Then Return Nothing
            Using reader As New StringReader(DirectCast(raw, String)),
                  xml As XmlReader = XmlReader.Create(reader, New XmlReaderSettings With {.DtdProcessing = DtdProcessing.Prohibit, .XmlResolver = Nothing, .MaxCharactersInDocument = 65536})
                Return DirectCast(Serializer.Deserialize(xml), BatchPreferences)
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Serializes a non-secret preference object into the specified registry value.
    ''' </summary>
    ''' <param name="path">
    ''' The registry key or filesystem path, as appropriate.
    ''' </param>
    ''' <param name="name">
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    ''' <param name="value">
    ''' The non-secret preference object to read from or persist.
    ''' </param>
    Private Shared Sub WriteValue(path As String, name As String, value As BatchPreferences)
        Using writer As New StringWriter(Globalization.CultureInfo.InvariantCulture)
            Serializer.Serialize(writer, value)
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(path)
                key.SetValue(name, writer.ToString(), RegistryValueKind.String)
            End Using
        End Using
    End Sub
End Class

''' <summary>
''' Holds independent profile snapshots and stages edits until explicitly committed.
''' </summary>
Friend NotInheritable Class ProfileEditSession

    ''' <summary>
    ''' The editable profile snapshots, indexed without regard to case.
    ''' </summary>
    Private ReadOnly profiles As New Dictionary(Of String, BatchPreferences)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' Names present when editing began.
    ''' </summary>
    Private ReadOnly originalNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' Names affected by a staged save or deletion.
    ''' </summary>
    Private ReadOnly changedNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>
    ''' Indicates whether a profile was loaded, saved or deleted during this session.
    ''' </summary>
    Private hasActionsField As Boolean

    ''' <summary>
    ''' Initializes a new instance of the <see cref="ProfileEditSession"/> class from independent copies of the saved profiles.
    ''' </summary>
    ''' <param name="savedProfiles">
    ''' The profile names and configuration snapshots available at dialog opening.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' <paramref name="savedProfiles"/> is <see langword="Nothing"/>.
    ''' </exception>
    Friend Sub New(savedProfiles As IDictionary(Of String, BatchPreferences))
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(savedProfiles)
#Else
        If savedProfiles Is Nothing Then Throw New ArgumentNullException(NameOf(savedProfiles))
#End If
        For Each entry As KeyValuePair(Of String, BatchPreferences) In savedProfiles
            Me.profiles.Add(entry.Key, entry.Value.Copy())
            Me.originalNames.Add(entry.Key)
        Next
    End Sub

    ''' <summary>
    ''' Gets whether a successful profile action has occurred.
    ''' </summary>
    ''' <value>
    ''' Whether closing without confirmation would discard profile-related work.
    ''' </value>
    Friend ReadOnly Property HasActions As Boolean
        Get
            Return Me.hasActionsField
        End Get
    End Property

    ''' <summary>
    ''' Returns the currently available profile names in case-insensitive order.
    ''' </summary>
    ''' <returns>
    ''' A detached array of profile names.
    ''' </returns>
    Friend Function Names() As String()
        Dim result(Me.profiles.Count - 1) As String
        Me.profiles.Keys.CopyTo(result, 0)
        Array.Sort(result, StringComparer.OrdinalIgnoreCase)
        Return result
    End Function

    ''' <summary>
    ''' Loads a detached copy of an existing profile without writing storage.
    ''' </summary>
    ''' <param name="name">
    ''' The existing profile name.
    ''' </param>
    ''' <returns>
    ''' An independent configuration that can be edited without changing the saved snapshot.
    ''' </returns>
    Friend Function Load(name As String) As BatchPreferences
        Dim result As BatchPreferences = Me.profiles(name).Copy()
        Me.hasActionsField = True
        Return result
    End Function

    ''' <summary>
    ''' Stages a new or replacement profile without writing storage.
    ''' </summary>
    ''' <param name="name">
    ''' The valid profile name to save.
    ''' </param>
    '''
    ''' <param name="value">
    ''' The configuration to copy into the staged profile.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The profile name is invalid.
    ''' </exception>
    ''' <exception cref="ArgumentNullException">
    ''' <paramref name="value"/> is <see langword="Nothing"/>.
    ''' </exception>
    Friend Sub Save(name As String, value As BatchPreferences)
        If Not ConfigurationStore.IsValidProfileName(name) Then Throw New ArgumentException("Enter a valid profile name.", NameOf(name))
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(value)
#Else
        If value Is Nothing Then Throw New ArgumentNullException(NameOf(value))
#End If
        Me.profiles(name) = value.Copy()
        Me.changedNames.Add(name)
        Me.hasActionsField = True
    End Sub

    ''' <summary>
    ''' Stages deletion of an existing profile without writing storage.
    ''' </summary>
    ''' <param name="name">
    ''' The existing profile name to remove.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The specified profile does not exist in this session.
    ''' </exception>
    Friend Sub Delete(name As String)
        If Not Me.profiles.Remove(name) Then Throw New ArgumentException("The selected profile does not exist.", NameOf(name))
        Me.changedNames.Add(name)
        Me.hasActionsField = True
    End Sub

    ''' <summary>
    ''' Persists only the final staged additions, replacements and deletions.
    ''' </summary>
    ''' <param name="saveProfile">
    ''' The callback that persists a named configuration.
    ''' </param>
    '''
    ''' <param name="deleteProfile">
    ''' The callback that removes a stored profile.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' Either persistence callback is <see langword="Nothing"/>.
    ''' </exception>
    Friend Sub Commit(saveProfile As Action(Of String, BatchPreferences), deleteProfile As Action(Of String))
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(saveProfile)
        ArgumentNullException.ThrowIfNull(deleteProfile)
#Else
        If saveProfile Is Nothing Then Throw New ArgumentNullException(NameOf(saveProfile))
        If deleteProfile Is Nothing Then Throw New ArgumentNullException(NameOf(deleteProfile))
#End If
        Dim names(Me.changedNames.Count - 1) As String
        Me.changedNames.CopyTo(names)
        Array.Sort(names, StringComparer.OrdinalIgnoreCase)
        For Each name As String In names
            Dim value As BatchPreferences = Nothing
            If Me.profiles.TryGetValue(name, value) Then
                Dim actualName As String = ConfigurationStore.FindProfileName(Me.profiles.Keys, name)
                saveProfile(actualName, value.Copy())
            End If
        Next
        For Each name As String In names
            If Me.originalNames.Contains(name) AndAlso Not Me.profiles.ContainsKey(name) Then deleteProfile(name)
        Next
        Me.changedNames.Clear()
    End Sub
End Class

#End Region
