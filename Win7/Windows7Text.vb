
Imports System.Drawing
Imports System.Windows.Forms

Namespace Win7

    Public Class Windows7Text
        Inherits Label

        Public Sub New()

            SetStyle(ControlStyles.UserPaint Or
                     ControlStyles.OptimizedDoubleBuffer, True)

            AutoSize = True
            Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
            ForeColor = Color.FromArgb(30, 30, 30)
            BackColor = Color.Transparent

        End Sub

    End Class

End Namespace
