Imports System.Drawing
Imports System.Windows.Forms

Public Class WinXPComboBox
    Inherits ComboBox

    Public Sub New()
        Font = WinXPTheme.GetFont()
        BackColor = Color.White
        ForeColor = Color.Black
        FlatStyle = FlatStyle.System
        DropDownStyle = ComboBoxStyle.DropDownList
        Width = 180
    End Sub

End Class