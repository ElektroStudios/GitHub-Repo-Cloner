#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.IO

#End Region

Namespace UI

    ''' <summary>
    ''' Provides DPI-aware action glyphs for standard WinForms buttons.
    ''' </summary>
    Friend NotInheritable Class ButtonGlyphs

        ''' <summary>
        ''' Prevents a default instance of the <see cref="ButtonGlyphs"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Assigns a glyph to a text button and manages the image for the lifetime of that button.
        ''' </summary>
        ''' <param name="button">
        ''' The button to decorate, once during initialization.
        ''' </param>
        ''' <param name="glyphName">
        ''' The name of an embedded button glyph, without its file extension.
        ''' </param>
        '''
        ''' <exception cref="ArgumentNullException">
        ''' The button is Nothing.
        ''' </exception>
        ''' <exception cref="ArgumentException">
        ''' The glyph name is empty.
        ''' </exception>
        ''' <exception cref="InvalidOperationException">
        ''' The glyph resource is missing.
        ''' </exception>
        Friend Shared Sub Attach(button As Button, glyphName As String)
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(button)
#Else
            If button Is Nothing Then Throw New ArgumentNullException(NameOf(button))
#End If
            If String.IsNullOrWhiteSpace(glyphName) Then Throw New ArgumentException("A button glyph name is required.", NameOf(glyphName))

            Dim ownedImage As Bitmap = Nothing
            Dim refreshImage As EventHandler =
                Sub(sender As Object, e As EventArgs)
                    Dim height As Integer = button.LogicalToDeviceUnits(18)
                    Dim width As Integer = button.LogicalToDeviceUnits(20)
                    If ownedImage IsNot Nothing AndAlso ownedImage.Width = width AndAlso ownedImage.Height = height Then Return

                    Dim replacement As Bitmap = RenderGlyph(glyphName, width, height)
                    Dim previous As Bitmap = ownedImage
                    Try
                        button.Image = replacement
                    Catch
                        replacement.Dispose()
                        Throw
                    End Try
                    ownedImage = replacement
                    If previous IsNot Nothing Then previous.Dispose()
                End Sub

            button.TextImageRelation = TextImageRelation.ImageBeforeText
            button.ImageAlign = ContentAlignment.MiddleCenter
            button.TextAlign = ContentAlignment.MiddleCenter
            refreshImage(button, EventArgs.Empty)

            AddHandler button.HandleCreated, refreshImage
            AddHandler button.DpiChangedAfterParent, refreshImage
            AddHandler button.Disposed,
                Sub(sender As Object, e As EventArgs)
                    RemoveHandler button.HandleCreated, refreshImage
                    RemoveHandler button.DpiChangedAfterParent, refreshImage
                    If ownedImage IsNot Nothing Then
                        ownedImage.Dispose()
                        ownedImage = Nothing
                    End If
                End Sub
        End Sub

        ''' <summary>
        ''' Renders an embedded transparent glyph into an independently owned bitmap.
        ''' </summary>
        ''' <param name="glyphName">
        ''' The embedded glyph name.
        ''' </param>
        ''' <param name="width">
        ''' The destination width in device pixels.
        ''' </param>
        ''' <param name="height">
        ''' The destination height in device pixels.
        ''' </param>
        ''' <returns>
        ''' A bitmap owned by the caller.
        ''' </returns>
        '''
        ''' <exception cref="InvalidOperationException">
        ''' The glyph resource is missing.
        ''' </exception>
        Private Shared Function RenderGlyph(glyphName As String, width As Integer, height As Integer) As Bitmap
            Dim resourceName As String = $"GitHub_Repo_Cloner.ButtonGlyphs.{glyphName}.png"
            Using source As Stream = GetType(ButtonGlyphs).Assembly.GetManifestResourceStream(resourceName)
                If source Is Nothing Then Throw New InvalidOperationException($"Missing button glyph resource: {resourceName}.")
                Using original As Image = Image.FromStream(source)
                    Dim result As New Bitmap(width, height, PixelFormat.Format32bppPArgb)
                    Try
                        Using graphics As Graphics = Graphics.FromImage(result), attributes As New ImageAttributes()
                            graphics.CompositingMode = CompositingMode.SourceCopy
                            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic
                            graphics.PixelOffsetMode = PixelOffsetMode.Half
                            attributes.SetWrapMode(WrapMode.TileFlipXY)
                            graphics.DrawImage(original, New Rectangle(0, 0, width, height), 0, 0,
                                               original.Width, original.Height, GraphicsUnit.Pixel, attributes)
                        End Using
                        Return result
                    Catch
                        result.Dispose()
                        Throw
                    End Try
                End Using
            End Using
        End Function

    End Class

End Namespace
