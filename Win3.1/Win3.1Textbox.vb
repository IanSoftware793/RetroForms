Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1Textbox
    Inherits TextBox

    Public Sub New()

        BackColor = Color.White
        ForeColor = Color.Black
        BorderStyle = BorderStyle.Fixed3D
        Font = Win3_1Theme.GetFont()
        Width = 180

    End Sub

End Class