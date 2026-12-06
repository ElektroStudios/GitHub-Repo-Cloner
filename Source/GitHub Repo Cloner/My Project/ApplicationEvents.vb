Option Strict On
Option Explicit On
Option Infer Off

Imports System.Globalization
Imports System.Threading
Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    ''' <summary>
    ''' Provides application startup behavior for the Visual Basic application framework.
    ''' </summary>
    Partial Friend Class MyApplication

        ''' <summary>
        ''' Sets English (United States) as the current and default thread culture and UI culture before the main form is created.
        ''' </summary>
        ''' <param name="sender">
        ''' The object that raised the event.
        ''' </param>
        ''' <param name="e">
        ''' The application startup event data supplied by the Visual Basic application framework.
        ''' </param>
        Private Sub ApplyEnglishCulture(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Dim english As CultureInfo = CultureInfo.GetCultureInfo("en-US")
            CultureInfo.DefaultThreadCurrentCulture = english
            CultureInfo.DefaultThreadCurrentUICulture = english
            Thread.CurrentThread.CurrentCulture = english
            Thread.CurrentThread.CurrentUICulture = english
        End Sub
    End Class
End Namespace
