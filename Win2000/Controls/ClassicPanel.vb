
Imports System.Drawing
Imports System.Windows.Forms
Imports Win2000.Win2000

Namespace Win2000.Controls

    Public Class ClassicPanel
        Inherits Panel

        Public Enum BorderStyleClassic
            None
            Raised
            Sunken
        End Enum

        Public Property ClassicBorder As BorderStyleClassic =
            BorderStyleClassic.Raised

        Public Sub New()

            DoubleBuffered = True
            BackColor = ClassicTheme.Background
            Font = ClassicTheme.DefaultFont

        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)

            MyBase.OnPaint(e)

            If ClassicBorder = BorderStyleClassic.None Then Return

            Dim g = e.Graphics
            Dim r = New Rectangle(0, 0, Width - 1, Height - 1)

            Dim topColor As Color
            Dim bottomColor As Color

            If ClassicBorder = BorderStyleClassic.Raised Then
                topColor = ClassicTheme.Highlight
                bottomColor = ClassicTheme.DarkShadow
            Else
                topColor = ClassicTheme.DarkShadow
                bottomColor = ClassicTheme.Highlight
            End If

            Using p As New Pen(topColor)
                g.DrawLine(p, 0, Height - 1, 0, 0)
                g.DrawLine(p, 0, 0, Width - 1, 0)
            End Using

            Using p As New Pen(bottomColor)
                g.DrawLine(p, Width - 1, 0, Width - 1, Height - 1)
                g.DrawLine(p, 0, Height - 1, Width - 1, Height - 1)
            End Using

        End Sub

    End Class

End Namespace
