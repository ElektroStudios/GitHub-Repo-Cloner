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
    ''' The name of the repository or stored profile, as applicable.
    ''' </param>
    Friend Shared Sub DeleteProfile(name As String)
        ValidateName(name)
        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey($"{Root}\Profiles")
            key.DeleteValue(name, False)
        End Using
    End Sub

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
        If String.IsNullOrWhiteSpace(name) OrElse name.Length > 80 OrElse name.Any(Function(c As Char) Char.IsControl(c)) Then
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

#End Region
