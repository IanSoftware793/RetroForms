Imports System.Drawing

Public NotInheritable Class WinXPTheme

    Private Sub New()
    End Sub

    Public Shared ReadOnly Background As Color =
        Color.FromArgb(236, 233, 216)

    Public Shared ReadOnly TitleBar As Color =
        Color.FromArgb(0, 84, 227)

    Public Shared ReadOnly TitleText As Color =
        Color.White

    Public Shared ReadOnly Border As Color =
        Color.FromArgb(0, 60, 170)

    Public Shared ReadOnly ButtonFace As Color =
        Color.FromArgb(236, 233, 216)

    Public Shared ReadOnly Highlight As Color =
        Color.White

    Public Shared ReadOnly Shadow As Color =
        Color.FromArgb(172, 168, 153)

    Public Shared ReadOnly Text As Color =
        Color.Black

    Public Shared ReadOnly Window As Color =
        Color.White

    Public Shared ReadOnly DisabledText As Color =
        Color.Gray

    Public Shared ReadOnly Progress As Color =
        Color.FromArgb(55, 177, 55)

    Public Shared Function GetFont() As Font
        Return New Font("Tahoma", 8.25F)
    End Function

End Class