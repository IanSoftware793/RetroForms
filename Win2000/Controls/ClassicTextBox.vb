
Imports System.Drawing
Imports System.Windows.Forms
Imports Win2000.Win2000

Namespace Win2000.Controls

    Public Class ClassicTextBox
        Inherits TextBox

        Public Sub New()

            BorderStyle = BorderStyle.Fixed3D
            BackColor = Color.White
            ForeColor = Color.Black
            Font = ClassicTheme.DefaultFont
            Size = New Size(180, 22)

        End Sub

    End Class

End Namespace
