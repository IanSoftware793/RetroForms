Imports System.Drawing
Imports System.Windows.Forms

Public Class Win98Button
    Inherits Button

    Private pressed As Boolean = False

    Public Sub New()

        FlatStyle = FlatStyle.Flat
        BackColor = Win98Theme.Background
        ForeColor = Color.Black
        Font = Win98Theme.DefaultFont
        Size = New Size(90, 26)

        FlatAppearance.BorderSize = 0

        SetStyle(ControlStyles.UserPaint, True)
        SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        SetStyle(ControlStyles.OptimizedDoubleBuffer, True)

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

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        Dim w As Integer = Width - 1
        Dim h As Integer = Height - 1

        g.Clear(Win98Theme.Background)

        Dim topColor As Color =
            If(pressed, Color.Gray, Color.White)

        Dim bottomColor As Color =
            If(pressed, Color.White, Color.Black)

        Using p As New Pen(topColor)

            g.DrawLine(p, 0, h, 0, 0)
            g.DrawLine(p, 0, 0, w, 0)

        End Using

        Using p As New Pen(bottomColor)

            g.DrawLine(p, w, 0, w, h)
            g.DrawLine(p, 0, h, w, h)

        End Using

        Using p As New Pen(Color.Gray)

            g.DrawLine(p, w - 1, 1, w - 1, h - 1)
            g.DrawLine(p, 1, h - 1, w - 1, h - 1)

        End Using

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            ClientRectangle,
            Color.Black,
            TextFormatFlags.HorizontalCenter Or
            TextFormatFlags.VerticalCenter)

    End Sub

End Class