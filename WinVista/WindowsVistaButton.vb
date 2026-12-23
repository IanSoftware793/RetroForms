
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace WinVista

    Public Class WindowsVistaButton
        Inherits Button

        Private hovered As Boolean
        Private pressed As Boolean

        Public Sub New()

            SetStyle(
                ControlStyles.UserPaint Or
                ControlStyles.AllPaintingInWmPaint Or
                ControlStyles.OptimizedDoubleBuffer Or
                ControlStyles.ResizeRedraw, True)

            FlatStyle = FlatStyle.Flat
            FlatAppearance.BorderSize = 0
            UseVisualStyleBackColor = False

            Font = New Font("Segoe UI", 9.0F)
            ForeColor = Color.FromArgb(30, 30, 30)
            BackColor = Color.Transparent

            Size = New Size(150, 42)
            Cursor = Cursors.Hand

        End Sub

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            hovered = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            hovered = False
            pressed = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)

            If e.Button = MouseButtons.Left Then
                pressed = True
                Invalidate()
            End If

        End Sub

        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            MyBase.OnMouseUp(e)
            pressed = False
            Invalidate()
        End Sub

        Private Function RoundedRect(
            r As Rectangle,
            radius As Integer
        ) As GraphicsPath

            Dim p As New GraphicsPath()
            Dim d As Integer = radius * 2

            p.AddArc(r.X, r.Y, d, d, 180, 90)
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
            p.CloseFigure()

            Return p

        End Function

        Protected Overrides Sub OnPaint(e As PaintEventArgs)

            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias

            g.Clear(If(Parent IsNot Nothing,
                       Parent.BackColor,
                       Color.White))

            Dim outer As New Rectangle(
                0, 0, Width - 1, Height - 1)

            Dim inner As New Rectangle(
                11, 11, Width - 23, Height - 23)

            Dim topColor As Color =
                Color.FromArgb(240, 242, 243)

            Dim bottomColor As Color =
                Color.FromArgb(205, 210, 213)

            If hovered Then
                topColor = Color.FromArgb(250, 253, 255)
                bottomColor = Color.FromArgb(220, 240, 248)
            End If

            If pressed Then
                topColor = Color.FromArgb(190, 215, 225)
                bottomColor = Color.FromArgb(225, 235, 238)
            End If

            Using path = RoundedRect(outer, 14)

                Using brush As New SolidBrush(
                    Color.FromArgb(48, 127, 172))

                    g.FillPath(brush, path)

                End Using

            End Using

            Dim cyanRect = New Rectangle(5, 5, Width - 11, Height - 11)

            Using path = RoundedRect(cyanRect, 12)

                Using brush As New SolidBrush(
                    Color.FromArgb(53, 207, 235))

                    g.FillPath(brush, path)

                End Using

            End Using

            Using path = RoundedRect(inner, 9)

                Using brush As New LinearGradientBrush(
                    inner,
                    topColor,
                    bottomColor,
                    LinearGradientMode.Vertical)

                    g.FillPath(brush, path)

                End Using

                Using pen As New Pen(
                    Color.FromArgb(170, 210, 220), 1)

                    g.DrawPath(pen, path)

                End Using

            End Using

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                inner,
                If(Enabled, ForeColor, Color.Gray),
                TextFormatFlags.HorizontalCenter Or
                TextFormatFlags.VerticalCenter)

        End Sub

    End Class

End Namespace