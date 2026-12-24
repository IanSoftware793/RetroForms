Imports System.Drawing
Imports System.Windows.Forms

Public Class WinXPPanel
    Inherits Panel

    Public Sub New()
        Font = WinXPTheme.GetFont()
        BackColor = WinXPTheme.Background
        ForeColor = Color.Black
        BorderStyle = BorderStyle.None
    End Sub

End Class