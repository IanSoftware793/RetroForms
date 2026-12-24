Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1GroupBox
    Inherits GroupBox

    Public Sub New()

        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        BackColor = Win3_1Theme.Background
        ForeColor = Win3_1Theme.Text
        Font = Win3_1Theme.GetFont()
        Size = New Size(220, 130)

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        Dim top As Integer = Font.Height \ 2

        Dim r As New Rectangle(
            0, top,
            Math.Max(0, Width - 1),
            Math.Max(0, Height - top - 1))

        Win3_1Theme.DrawSunken(g, r)

        Dim textSize As Size =
            TextRenderer.MeasureText(Text, Font)

        Dim titleRect As New Rectangle(
            8, 0, textSize.Width + 4, Font.Height + 2)

        Using brush As New SolidBrush(BackColor)
            g.FillRectangle(brush, titleRect)
        End Using

        TextRenderer.DrawText(
            g, Text, Font, titleRect, ForeColor,
            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)

    End Sub

End Class