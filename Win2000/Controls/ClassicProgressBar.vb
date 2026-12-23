
Imports System.Drawing
Imports System.Windows.Forms

Namespace Win2000.Controls

    Public Class ClassicProgressBar
        Inherits ProgressBar

        Public Sub New()

            SetStyle(ControlStyles.UserPaint Or
                     ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer, True)

            Minimum = 0
            Maximum = 100
            Value = 0
            Height = 20

        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)

            Dim g = e.Graphics

            g.Clear(BackColor)

            ControlPaint.DrawBorder3D(
                g,
                ClientRectangle,
                Border3DStyle.SunkenOuter)

            Dim inner As New Rectangle(
                3, 3, Width - 6, Height - 6)

            Dim amount As Integer =
                CInt(inner.Width * (Value - Minimum) /
                     Math.Max(1, Maximum - Minimum))

            If amount > 0 Then

                Using brush As New SolidBrush(Color.FromArgb(0, 0, 128))
                    g.FillRectangle(
                        brush,
                        inner.X,
                        inner.Y,
                        amount,
                        inner.Height)
                End Using

            End If

        End Sub

    End Class

End Namespace
