Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class WinXPForm
    Inherits Form

    Private titlePanel As New Panel()
    Private titleLabel As New Label()
    Private closeButton As New Button()

    Private dragging As Boolean = False
    Private dragOffset As Point

    Public Sub New()

        FormBorderStyle = FormBorderStyle.None
        BackColor = WinXPTheme.Background
        Font = WinXPTheme.GetFont()
        Size = New Size(640, 480)
        StartPosition = FormStartPosition.CenterScreen
        Padding = New Padding(5, 32, 5, 5)

        SetStyle(ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        titlePanel.Location = New Point(4, 4)
        titlePanel.Size = New Size(ClientSize.Width - 8, 25)
        titlePanel.Anchor = AnchorStyles.Top Or
                            AnchorStyles.Left Or
                            AnchorStyles.Right

        titleLabel.Location = New Point(8, 0)
        titleLabel.Size = New Size(titlePanel.Width - 40, 25)
        titleLabel.ForeColor = Color.White
        titleLabel.BackColor = Color.Transparent
        titleLabel.Font = New Font("Tahoma", 9, FontStyle.Bold)
        titleLabel.TextAlign = ContentAlignment.MiddleLeft
        titleLabel.Text = Text
        titleLabel.Anchor = AnchorStyles.Top Or
                            AnchorStyles.Left Or
                            AnchorStyles.Right

        closeButton.Text = "X"
        closeButton.Font = New Font("Tahoma", 9, FontStyle.Bold)
        closeButton.ForeColor = Color.White
        closeButton.BackColor = Color.FromArgb(220, 80, 45)
        closeButton.FlatStyle = FlatStyle.Flat
        closeButton.FlatAppearance.BorderColor = Color.White
        closeButton.Size = New Size(22, 21)
        closeButton.Location = New Point(titlePanel.Width - 24, 2)
        closeButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        closeButton.TabStop = False

        titlePanel.Controls.Add(titleLabel)
        titlePanel.Controls.Add(closeButton)
        Controls.Add(titlePanel)
        titlePanel.BringToFront()

        AddHandler closeButton.Click, Sub(s, e) Close()
        AddHandler TextChanged, AddressOf UpdateTitle

        AddHandler titlePanel.Paint, AddressOf PaintTitle
        AddHandler titlePanel.MouseDown, AddressOf StartDrag
        AddHandler titleLabel.MouseDown, AddressOf StartDrag
        AddHandler titlePanel.MouseMove, AddressOf MoveWindow
        AddHandler titleLabel.MouseMove, AddressOf MoveWindow
        AddHandler titlePanel.MouseUp, AddressOf StopDrag
        AddHandler titleLabel.MouseUp, AddressOf StopDrag

    End Sub

    Private Sub UpdateTitle(sender As Object, e As EventArgs)
        titleLabel.Text = Text
    End Sub

    Private Sub PaintTitle(sender As Object, e As PaintEventArgs)

        If titlePanel.Width < 1 Then Return

        Using b As New LinearGradientBrush(
            titlePanel.ClientRectangle,
            Color.FromArgb(64, 153, 255),
            Color.FromArgb(0, 62, 190), 90.0F)

            e.Graphics.FillRectangle(
                b, titlePanel.ClientRectangle)

        End Using

    End Sub

    Private Sub StartDrag(sender As Object, e As MouseEventArgs)

        If e.Button <> MouseButtons.Left Then Return

        dragging = True
        dragOffset = New Point(
            Cursor.Position.X - Left,
            Cursor.Position.Y - Top)

        DirectCast(sender, Control).Capture = True

    End Sub

    Private Sub MoveWindow(sender As Object, e As MouseEventArgs)

        If Not dragging Then Return

        Location = New Point(
            Cursor.Position.X - dragOffset.X,
            Cursor.Position.Y - dragOffset.Y)

    End Sub

    Private Sub StopDrag(sender As Object, e As MouseEventArgs)
        dragging = False
        DirectCast(sender, Control).Capture = False
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        ControlPaint.DrawBorder(
            e.Graphics, ClientRectangle,
            WinXPTheme.Border, ButtonBorderStyle.Solid)

    End Sub

End Class