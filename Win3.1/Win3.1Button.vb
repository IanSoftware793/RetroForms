Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1Button
    Inherits Button

    Private pressed As Boolean = False

    Public Sub New()

        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        FlatStyle = FlatStyle.Flat
        UseVisualStyleBackColor = False
        BackColor = Win3_1Theme.Background
        ForeColor = Win3_1Theme.Text
        Font = Win3_1Theme.GetFont()
        Size = New Size(90, 27)
        TabStop = True

    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)

        MyBase.OnMouseDown(e)

        If e.Button = MouseButtons.Left AndAlso Enabled Then
            pressed = True
            Invalidate()
        End If

    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)

        pressed = False
        Invalidate()

        MyBase.OnMouseUp(e)

    End Sub

    Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)

        pressed = False
        Invalidate()

        MyBase.OnMouseCaptureChanged(e)

    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)

        If e.KeyCode = Keys.Space Then
            pressed = True
            Invalidate()
        End If

        MyBase.OnKeyDown(e)

    End Sub

    Protected Overrides Sub OnKeyUp(e As KeyEventArgs)

        pressed = False
        Invalidate()

        MyBase.OnKeyUp(e)

    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)

        MyBase.OnGotFocus(e)
        Invalidate()

    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)

        pressed = False
        MyBase.OnLostFocus(e)
        Invalidate()

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        Dim r As Rectangle = ClientRectangle

        g.Clear(BackColor)

        If pressed Then
            Win3_1Theme.DrawSunken(g, r)
        Else
            Win3_1Theme.DrawRaised(g, r)
        End If

        Dim offset As Integer = If(pressed, 1, 0)

        Dim textRect As New Rectangle(
            4 + offset,
            3 + offset,
            Math.Max(0, Width - 8),
            Math.Max(0, Height - 6))

        Dim flags As TextFormatFlags =
            TextFormatFlags.HorizontalCenter Or
            TextFormatFlags.VerticalCenter Or
            TextFormatFlags.SingleLine Or
            TextFormatFlags.EndEllipsis

        If Enabled Then

            TextRenderer.DrawText(
                g, Text, Font, textRect, ForeColor, flags)

        Else

            Dim lightRect As Rectangle = textRect
            lightRect.Offset(1, 1)

            TextRenderer.DrawText(
                g, Text, Font, lightRect, Color.White, flags)

            TextRenderer.DrawText(
                g, Text, Font, textRect, Color.Gray, flags)

        End If

        If Focused AndAlso ShowFocusCues AndAlso Enabled Then

            Dim focusRect As Rectangle = ClientRectangle
            focusRect.Inflate(-4, -4)

            If focusRect.Width > 0 AndAlso focusRect.Height > 0 Then
                ControlPaint.DrawFocusRectangle(g, focusRect)
            End If

        End If

    End Sub

End Class