Imports System.Drawing
Imports System.Windows.Forms

Public NotInheritable Class Win3_1Theme

    Private Sub New()
    End Sub

    Public Shared ReadOnly Background As Color = Color.Silver
    Public Shared ReadOnly TitleBar As Color = Color.Navy
    Public Shared ReadOnly Text As Color = Color.Black
    Public Shared ReadOnly TitleText As Color = Color.White
    Public Shared ReadOnly Highlight As Color = Color.White
    Public Shared ReadOnly Shadow As Color = Color.Gray
    Public Shared ReadOnly DarkShadow As Color = Color.Black
    Public Shared ReadOnly Window As Color = Color.White
    Public Shared ReadOnly DisabledText As Color = Color.Gray

    Public Shared Function GetFont() As Font
        Return New Font("Microsoft Sans Serif", 8.25F)
    End Function

    Public Shared Sub DrawRaised(g As Graphics, r As Rectangle)

        If r.Width < 3 OrElse r.Height < 3 Then Return

        Using whitePen As New Pen(Highlight),
              grayPen As New Pen(Shadow),
              blackPen As New Pen(DarkShadow)

            g.DrawLine(whitePen, r.Left, r.Bottom - 1,
                       r.Left, r.Top)

            g.DrawLine(whitePen, r.Left, r.Top,
                       r.Right - 1, r.Top)

            g.DrawLine(grayPen, r.Right - 2, r.Top + 1,
                       r.Right - 2, r.Bottom - 2)

            g.DrawLine(grayPen, r.Left + 1, r.Bottom - 2,
                       r.Right - 2, r.Bottom - 2)

            g.DrawLine(blackPen, r.Right - 1, r.Top,
                       r.Right - 1, r.Bottom - 1)

            g.DrawLine(blackPen, r.Left, r.Bottom - 1,
                       r.Right - 1, r.Bottom - 1)
        End Using

    End Sub

    Public Shared Sub DrawSunken(g As Graphics, r As Rectangle)

        If r.Width < 3 OrElse r.Height < 3 Then Return

        Using whitePen As New Pen(Highlight),
              grayPen As New Pen(Shadow),
              blackPen As New Pen(DarkShadow)

            g.DrawLine(grayPen, r.Left, r.Bottom - 1,
                       r.Left, r.Top)

            g.DrawLine(grayPen, r.Left, r.Top,
                       r.Right - 1, r.Top)

            g.DrawLine(blackPen, r.Left + 1, r.Bottom - 2,
                       r.Left + 1, r.Top + 1)

            g.DrawLine(blackPen, r.Left + 1, r.Top + 1,
                       r.Right - 2, r.Top + 1)

            g.DrawLine(whitePen, r.Right - 1, r.Top,
                       r.Right - 1, r.Bottom - 1)

            g.DrawLine(whitePen, r.Left, r.Bottom - 1,
                       r.Right - 1, r.Bottom - 1)
        End Using

    End Sub

End Class