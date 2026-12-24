Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1Label
    Inherits Label

    Public Sub New()

        BackColor = Color.Transparent
        ForeColor = Win3_1Theme.Text
        Font = Win3_1Theme.GetFont()
        AutoSize = True

    End Sub

End Class