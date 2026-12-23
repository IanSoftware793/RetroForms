
Imports System.Drawing
Imports System.Windows.Forms
Imports Win2000.Win2000

Namespace Win2000.Controls

    Public Class ClassicButton
        Inherits Button

        Private pressed As Boolean

        Public Sub New()

            SetStyle(ControlStyles.UserPaint Or
                     ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer, True)

            FlatStyle = FlatStyle.Flat
            FlatAppearance.BorderSize = 0

            BackColor = ClassicTheme.Background
            ForeColor = Color.Black
            Font = ClassicTheme.DefaultFont

            Size = New Size(90, 26)
            UseVisualStyleBackColor = False

        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            pressed = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            MyBase.OnMouseUp(e)
            pressed = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            pressed = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)

            Dim g = e.Graphics
            g.Clear(BackColor)

            Dim r As New Rectangle(0, 0, Width - 1, Height - 1)

            Dim topColor = If(pressed,
                              ClassicTheme.Shadow,
                              ClassicTheme.Highlight)

            Dim bottomColor = If(pressed,
                                 ClassicTheme.Highlight,
                                 ClassicTheme.DarkShadow)

            Using p As New Pen(topColor)
                g.DrawLine(p, r.Left, r.Bottom, r.Left, r.Top)
                g.DrawLine(p, r.Left, r.Top, r.Right, r.Top)
            End Using

            Using p As New Pen(bottomColor)
                g.DrawLine(p, r.Right, r.Top, r.Right, r.Bottom)
                g.DrawLine(p, r.Left, r.Bottom, r.Right, r.Bottom)
            End Using

            If Not pressed Then
                Using p As New Pen(ClassicTheme.Shadow)
                    g.DrawLine(p, 1, Height - 2, Width - 2, Height - 2)
                    g.DrawLine(p, Width - 2, 1, Width - 2, Height - 2)
                End Using
            End If

            Dim textRect = ClientRectangle

            If pressed Then
                textRect.Offset(1, 1)
            End If

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                ForeColor,
                TextFormatFlags.HorizontalCenter Or
                TextFormatFlags.VerticalCenter)

            If Focused AndAlso ShowFocusCues Then
                Dim focusRect = Rectangle.Inflate(ClientRectangle, -5, -5)
                ControlPaint.DrawFocusRectangle(g, focusRect)
            End If

        End Sub

    End Class

End Namespace
