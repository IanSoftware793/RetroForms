Imports System.Drawing
Imports System.Windows.Forms

Public Class WinXPTextBox
    Inherits TextBox

    Public Sub New()
        Font = WinXPTheme.GetFont()
        BackColor = Color.White
        ForeColor = Color.Black
        BorderStyle = BorderStyle.Fixed3D
        Width = 200
    End Sub

End Class