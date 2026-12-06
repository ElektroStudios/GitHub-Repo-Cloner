Option Strict On
Option Explicit On
Option Infer Off

Imports Microsoft.Win32
Imports System.Security.Cryptography
Imports System.Text
Imports GitHub_Repo_Cloner.Core

''' <summary>
''' Stores the optional API credential in the current user's registry hive.
''' </summary>
Friend NotInheritable Class TokenStore

    ''' <summary>
    ''' The token store associated with the application's current-user registry key.
    ''' </summary>
    Friend Shared ReadOnly Current As New TokenStore( "Software\ElektroStudios\GitHub Repo Cloner")

    ''' <summary>
    ''' The registry value name used for the encrypted API token.
    ''' </summary>
    Private Const ValueName As String = "ApiToken"

    ''' <summary>
    ''' The registry subkey path relative to the current user's hive.
    ''' </summary>
    Private ReadOnly keyPath As String

    ''' <summary>
    ''' Initializes a new instance of the <see cref="TokenStore"/> class.
    ''' </summary>
    ''' <param name="keyPath">
    ''' The nonempty registry subkey path relative to the current user's hive.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The registry subkey path is empty or whitespace.
    ''' </exception>
    Friend Sub New(keyPath As String)
        If String.IsNullOrWhiteSpace(keyPath) Then Throw New ArgumentException("A registry key path is required.", NameOf(keyPath))
        Me.keyPath = keyPath
    End Sub

    ''' <summary>
    ''' Determines whether the registry contains a saved token value without decrypting it.
    ''' </summary>
    ''' <returns>
    ''' <see langword="True"/> if the token value exists; otherwise, <see langword="False"/>.
    ''' </returns>
    Friend Function HasSaved() As Boolean
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(Me.keyPath)
            Return key IsNot Nothing AndAlso Array.IndexOf(key.GetValueNames(), ValueName) >= 0
        End Using
    End Function

    ''' <summary>
    ''' Reads, decrypts and validates the locally stored API token using current-user DPAPI.
    ''' </summary>
    ''' <returns>
    ''' The decrypted and validated token, or <see langword="Nothing"/> if no saved token exists.
    ''' </returns>
    '''
    ''' <exception cref="InvalidOperationException">
    ''' The saved value is not binary or Windows cannot decrypt it.
    ''' </exception>
    ''' <exception cref="ArgumentException">
    ''' The decrypted token does not satisfy the accepted token syntax.
    ''' </exception>
    Friend Function ReadSaved() As String
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(Me.KeyPath)
            If key Is Nothing Then Return Nothing
            Dim value As Object = key.GetValue(ValueName, Nothing, RegistryValueOptions.DoNotExpandEnvironmentNames)
            If value Is Nothing Then Return Nothing
            Dim bytes As Byte() = TryCast(value, Byte())
            If bytes Is Nothing Then Throw New InvalidOperationException("The saved token is unreadable. Replace or remove it in API token settings.")
            Try
                Dim plain As Byte() = ProtectedData.Unprotect(bytes, Nothing, DataProtectionScope.CurrentUser)
                Try
                    Dim token As String = Encoding.UTF8.GetString(plain)
                    GitHubCatalog.ValidateToken(token)
                    Return token
                Finally
                    Array.Clear(plain, 0, plain.Length)
                End Try
            Catch ex As CryptographicException
                Throw New InvalidOperationException("Windows could not decrypt the saved token. Replace or remove it in API token settings.", ex)
            End Try
        End Using
    End Function

    ''' <summary>
    ''' Validates and encrypts the supplied token before storing it in the current user's registry.
    ''' </summary>
    ''' <param name="token">
    ''' The API token to validate and protect using current-user DPAPI.
    ''' </param>
    '''
    ''' <exception cref="ArgumentException">
    ''' The token is empty or contains unsupported characters.
    ''' </exception>
    Friend Sub Save(token As String)
        GitHubCatalog.ValidateToken(token)
        Dim plain As Byte() = Encoding.UTF8.GetBytes(token)
        Try
            Dim cipher As Byte() = ProtectedData.Protect(plain, Nothing, DataProtectionScope.CurrentUser)
            Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(Me.KeyPath)
                key.SetValue(ValueName, cipher, RegistryValueKind.Binary)
            End Using
        Finally
            Array.Clear(plain, 0, plain.Length)
        End Try
    End Sub

    ''' <summary>
    ''' Removes the saved token value without deleting unrelated settings or revoking the remote token.
    ''' </summary>
    Friend Sub Remove()
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(Me.KeyPath, writable:=True)
            If key IsNot Nothing Then key.DeleteValue(ValueName, throwOnMissingValue:=False)
        End Using
    End Sub
End Class
