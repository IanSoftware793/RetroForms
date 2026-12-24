Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1Form
    Inherits Form

    Private titlePanel As New Panel()
    Private titleLabel As New Label()
    Private systemButton As New Win3_1Button()
    Private closeButton As New Win3_1Button()

    Private dragging As Boolean = False
    Private dragOffset As Point

    Public Sub New()

        FormBorderStyle = FormBorderStyle.None
        BackColor = Win3_1Theme.Background
        Font = Win3_1Theme.GetFont()
        Size = New Size(640, 480)
        Padding = New Padding(5, 27, 5, 5)

        titlePanel.BackColor = Win3_1Theme.TitleBar
        titlePanel.Location = New Point(5, 5)
        titlePanel.Height = 22
        titlePanel.Width = ClientSize.Width - 10
        titlePanel.Anchor = AnchorStyles.Top Or
                            AnchorStyles.Left Or
                            AnchorStyles.Right

        systemButton.Text = "—"
        systemButton.Size = New Size(22, 19)
        systemButton.Location = New Point(1, 1)
        systemButton.TabStop = False

        titleLabel.Text = Text
        titleLabel.ForeColor = Color.White
        titleLabel.BackColor = Color.Navy
        titleLabel.Font = New Font(
            "Microsoft Sans Serif", 8.25F, FontStyle.Bold)

        titleLabel.Location = New Point(27, 0)
        titleLabel.Height = 22
        titleLabel.Width = titlePanel.Width - 52
        titleLabel.TextAlign = ContentAlignment.MiddleLeft
        titleLabel.Anchor = AnchorStyles.Top Or
                            AnchorStyles.Left Or
                            AnchorStyles.Right

        closeButton.Text = "X"
        closeButton.Size = New Size(21, 19)
        closeButton.Location = New Point(titlePanel.Width - 22, 1)
        closeButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        closeButton.TabStop = False

        titlePanel.Controls.Add(systemButton)
        titlePanel.Controls.Add(titleLabel)
        titlePanel.Controls.Add(closeButton)

        Controls.Add(titlePanel)
        titlePanel.BringToFront()

        AddHandler TextChanged, AddressOf UpdateTitle
        AddHandler closeButton.Click, Sub(s, e) Close()

        AddHandler titleLabel.MouseDown, AddressOf StartDrag
        AddHandler titleLabel.MouseMove, AddressOf MoveWindow
        AddHandler titleLabel.MouseUp, AddressOf EndDrag

        AddHandler titlePanel.MouseDown, AddressOf StartDrag
        AddHandler titlePanel.MouseMove, AddressOf MoveWindow
        AddHandler titlePanel.MouseUp, AddressOf EndDrag

        Dim systemMenu As New ContextMenuStrip()

        systemMenu.Items.Add(
            "Minimize", Nothing,
            Sub(s, e) WindowState = FormWindowState.Minimized)

        systemMenu.Items.Add(
            "Close", Nothing,
            Sub(s, e) Close())

        AddHandler systemButton.Click,
            Sub(s, e)
                systemMenu.Show(systemButton, 0, systemButton.Height)
            End Sub

    End Sub

    Private Sub UpdateTitle(sender As Object, e As EventArgs)
        titleLabel.Text = Text
    End Sub

    Private Sub StartDrag(sender As Object, e As MouseEventArgs)

        If e.Button = MouseButtons.Left Then
            dragging = True
            dragOffset = New Point(
                Cursor.Position.X - Left,
                Cursor.Position.Y - Top)
            DirectCast(sender, Control).Capture = True
        End If

    End Sub

    Private Sub MoveWindow(sender As Object, e As MouseEventArgs)

        If dragging Then
            Location = New Point(
                Cursor.Position.X - dragOffset.X,
                Cursor.Position.Y - dragOffset.Y)
        End If

    End Sub

    Private Sub EndDrag(sender As Object, e As MouseEventArgs)

        dragging = False
        DirectCast(sender, Control).Capture = False

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)
        Win3_1Theme.DrawRaised(e.Graphics, ClientRectangle)

    End Sub

End Class