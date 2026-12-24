Imports System.Drawing
Imports System.Windows.Forms

Public Class WinXPGroupBox
    Inherits GroupBox

    Public Sub New()
        Font = WinXPTheme.GetFont()
        BackColor = WinXPTheme.Background
        ForeColor = Color.FromArgb(0, 70, 213)
        Size = New Size(240, 140)
    End Sub

End Class