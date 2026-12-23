Imports System.Drawing
Imports System.Windows.Forms

Public Class Win95Theme

    Public Shared ReadOnly Background As Color =
        Color.FromArgb(192, 192, 192)

    Public Shared ReadOnly Light As Color =
        Color.White

    Public Shared ReadOnly Shadow As Color =
        Color.FromArgb(128, 128, 128)

    Public Shared ReadOnly Dark As Color =
        Color.Black

    Public Shared ReadOnly TitleColor As Color =
        Color.FromArgb(0, 0, 128)

    Public Shared ReadOnly TextColor As Color =
        Color.Black

    Public Shared ReadOnly DefaultFont As New Font(
        "Microsoft Sans Serif", 8.25F)

End Class
