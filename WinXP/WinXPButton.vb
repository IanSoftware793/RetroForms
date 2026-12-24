Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class WinXPButton
    Inherits Button

    Private hovering As Boolean = False
    Private pressing As Boolean = False

    Public Sub New()

        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        Font = WinXPTheme.GetFont()
        BackColor = WinXPTheme.ButtonFace
        ForeColor = Color.Black
        FlatStyle = FlatStyle.Flat
        Size = New Size(90, 26)
        TabStop = True

    End Sub

    Private Function RoundedRect(r As Rectangle,
                                 radius As Integer) As GraphicsPath

        Dim p As New GraphicsPath()
        Dim d As Integer = radius * 2

        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()

        Return p

    End Function

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        hovering = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        hovering = False
        pressing = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        pressing = (e.Button = MouseButtons.Left)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        pressing = False
        MyBase.OnMouseUp(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        pressing = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        g.Clear(If(Parent Is Nothing, WinXPTheme.Background,
                   Parent.BackColor))

        If Width < 12 OrElse Height < 12 Then Return

        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim r As New Rectangle(0, 0, Width - 1, Height - 1)

        Dim topColor As Color = Color.White
        Dim bottomColor As Color = Color.FromArgb(221, 218, 202)
        Dim borderColor As Color = Color.FromArgb(127, 157, 185)

        If hovering AndAlso Enabled Then
            topColor = Color.FromArgb(255, 252, 231)
            bottomColor = Color.FromArgb(255, 211, 112)
            borderColor = Color.FromArgb(255, 153, 0)
        End If

        If pressing AndAlso Enabled Then
            topColor = Color.FromArgb(210, 205, 185)
            bottomColor = Color.FromArgb(244, 241, 222)
        End If

        If Not Enabled Then
            topColor = WinXPTheme.Background
            bottomColor = WinXPTheme.Background
            borderColor = Color.Gray
        End If

        Using path As GraphicsPath = RoundedRect(r, 4)

            Using b As New LinearGradientBrush(
                r, topColor, bottomColor, 90.0F)

                g.FillPath(b, path)

            End Using

            Using p As New Pen(borderColor)
                g.DrawPath(p, path)
            End Using

        End Using

        Dim flags As TextFormatFlags =
            TextFormatFlags.HorizontalCenter Or
            TextFormatFlags.VerticalCenter Or
            TextFormatFlags.SingleLine Or
            TextFormatFlags.EndEllipsis

        TextRenderer.DrawText(
            g, Text, Font, ClientRectangle,
            If(Enabled, ForeColor, Color.Gray), flags)

        If Focused AndAlso ShowFocusCues Then

            Dim focusRect As Rectangle = ClientRectangle
            focusRect.Inflate(-5, -5)

            ControlPaint.DrawFocusRectangle(g, focusRect)

        End If

    End Sub

End Class