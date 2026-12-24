Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1RadioButton
    Inherits RadioButton

    Public Sub New()

        BackColor = Win3_1Theme.Background
        ForeColor = Win3_1Theme.Text
        Font = Win3_1Theme.GetFont()
        FlatStyle = FlatStyle.Standard
        UseVisualStyleBackColor = False
        AutoSize = True

    End Sub

End Class