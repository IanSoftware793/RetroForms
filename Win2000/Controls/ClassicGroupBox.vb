
Imports System.Drawing
Imports System.Windows.Forms
Imports Win2000.Win2000

Namespace Win2000.Controls

    Public Class ClassicGroupBox
        Inherits GroupBox

        Public Sub New()

            SetStyle(ControlStyles.UserPaint Or
                     ControlStyles.OptimizedDoubleBuffer, True)

            BackColor = ClassicTheme.Background
            ForeColor = Color.Black
            Font = ClassicTheme.DefaultFont

        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)

            Dim g = e.Graphics
            g.Clear(BackColor)

            Dim textSize = TextRenderer.MeasureText(Text, Font)

            Using p As New Pen(ClassicTheme.Shadow)
                g.DrawLine(p, 0, 8, 0, Height - 1)
                g.DrawLine(p, 0, Height - 1, Width - 1, Height - 1)
                g.DrawLine(p, Width - 1, 8, Width - 1, Height - 1)
                g.DrawLine(p, textSize.Width + 8, 8, Width - 1, 8)
            End Using

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                New Point(8, 0),
                ForeColor)

        End Sub

    End Class

End Namespace
