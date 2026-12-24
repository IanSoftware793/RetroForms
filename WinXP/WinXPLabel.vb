Imports System.Drawing
Imports System.Windows.Forms

Public Class WinXPLabel
    Inherits Label

    Public Sub New()
        Font = WinXPTheme.GetFont()
        BackColor = Color.Transparent
        ForeColor = Color.Black
        AutoSize = True
    End Sub

End Class