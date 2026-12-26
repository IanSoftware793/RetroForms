
Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class Win95Form
    Inherits Form

    Private ReadOnly titleBar As New Panel()
    Private ReadOnly appIcon As New PictureBox()
    Private ReadOnly titleLabel As New Label()

    Private ReadOnly btnMin As New Win95Button()
    Private ReadOnly btnMax As New Win95Button()
    Private ReadOnly btnClose As New Win95Button()

    Private ReadOnly systemMenu As New ContextMenuStrip()

    Private normalBounds As Rectangle
    Private maximized As Boolean = False
    Private dragging As Boolean = False
    Private dragOffset As Point
    Public Event IconChanged(sender As Object, e As EventArgs)

    Public Sub New()

        MyBase.New()

        ' Remove the original Windows title bar.
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.FormBorderStyle = FormBorderStyle.None
        Me.ControlBox = False
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Text = "Windows 95 Application"

        Me.BackColor = Win95Theme.Background
        Me.Font = Win95Theme.DefaultFont
        Me.Size = New Size(800, 500)
        Me.MinimumSize = New Size(300, 200)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.DoubleBuffered = True

        CreateTitleBar()
        CreateSystemMenu()
        ConnectEvents()

    End Sub

    Private Sub CreateTitleBar()

        titleBar.Dock = DockStyle.Top
        titleBar.Height = 22
        titleBar.BackColor = Color.Navy

        Me.Controls.Add(titleBar)

        ' Application icon
        appIcon.Location = New Point(3, 3)
        appIcon.Size = New Size(16, 16)
        appIcon.SizeMode = PictureBoxSizeMode.StretchImage
        appIcon.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        titleBar.Controls.Add(appIcon)

        ' Title
        titleLabel.Location = New Point(23, 2)
        titleLabel.Size = New Size(100, 18)
        titleLabel.Anchor = AnchorStyles.Top Or
                            AnchorStyles.Left Or
                            AnchorStyles.Right

        titleLabel.Text = Me.Text
        titleLabel.ForeColor = Color.White
        titleLabel.BackColor = Color.Transparent
        titleLabel.Font = New Font("Tahoma", 8.25F, FontStyle.Bold)
        titleLabel.TextAlign = ContentAlignment.MiddleLeft
        titleLabel.AutoEllipsis = True

        titleBar.Controls.Add(titleLabel)

        ' Buttons
        ConfigureButton(btnMin, "0")
        ConfigureButton(btnMax, "1")
        ConfigureButton(btnClose, "r")

        btnClose.Location = New Point(titleBar.ClientSize.Width - 21, 3)
        btnMax.Location = New Point(titleBar.ClientSize.Width - 41, 3)
        btnMin.Location = New Point(titleBar.ClientSize.Width - 61, 3)

        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnMax.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnMin.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        titleBar.Controls.Add(btnMin)
        titleBar.Controls.Add(btnMax)
        titleBar.Controls.Add(btnClose)

        ' Automatically adjust title width when buttons move.
        AddHandler titleBar.Resize, AddressOf TitleBarResized

        titleBar.BringToFront()

    End Sub

    Private Sub ConfigureButton(btn As Win95Button, caption As String)

        btn.Size = New Size(18, 16)
        btn.Text = caption
        btn.Font = New Font("Marlett", 8.0F)
        btn.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btn.TabStop = False

    End Sub

    Private Sub TitleBarResized(sender As Object, e As EventArgs)

        titleLabel.Width = Math.Max(0, btnMin.Left - titleLabel.Left - 3)

    End Sub

    Private Sub CreateSystemMenu()

        systemMenu.ShowImageMargin = False

        systemMenu.Items.Add("Restore", Nothing, AddressOf RestoreWindow)
        systemMenu.Items.Add("Move", Nothing, AddressOf MoveWindow)
        systemMenu.Items.Add("Size", Nothing, AddressOf SizeWindow)
        systemMenu.Items.Add("Minimize", Nothing, AddressOf MinimizeWindow)
        systemMenu.Items.Add("Maximize", Nothing, AddressOf MaximizeWindow)

        systemMenu.Items.Add(New ToolStripSeparator())

        systemMenu.Items.Add("Close", Nothing, AddressOf CloseWindow)

    End Sub

    Private Sub ConnectEvents()

        AddHandler Me.TextChanged, AddressOf UpdateTitle
        AddHandler Me.IconChanged, AddressOf UpdateIcon

        AddHandler Me.Activated, AddressOf ActivateTitle
        AddHandler Me.Deactivate, AddressOf DeactivateTitle

        AddHandler btnMin.Click, AddressOf MinimizeWindow
        AddHandler btnMax.Click, AddressOf ToggleMaximize
        AddHandler btnClose.Click, AddressOf CloseWindow

        AddHandler appIcon.MouseUp, AddressOf ShowSystemMenu

        AddHandler titleBar.MouseDown, AddressOf StartDrag
        AddHandler titleLabel.MouseDown, AddressOf StartDrag

        AddHandler titleBar.MouseMove, AddressOf DragWindow
        AddHandler titleLabel.MouseMove, AddressOf DragWindow

        AddHandler titleBar.MouseUp, AddressOf StopDrag
        AddHandler titleLabel.MouseUp, AddressOf StopDrag

        AddHandler titleBar.DoubleClick, AddressOf ToggleMaximize
        AddHandler titleLabel.DoubleClick, AddressOf ToggleMaximize

    End Sub

    Private Sub UpdateTitle(sender As Object, e As EventArgs)

        titleLabel.Text = Me.Text

    End Sub

    Private Sub UpdateIcon(sender As Object, e As EventArgs)

        If appIcon.Image IsNot Nothing Then
            appIcon.Image.Dispose()
            appIcon.Image = Nothing
        End If

        If Me.Icon IsNot Nothing Then
            appIcon.Image = Me.Icon.ToBitmap()
        End If

    End Sub

    Private Sub ShowSystemMenu(sender As Object, e As MouseEventArgs)

        If e.Button <> MouseButtons.Left Then Return

        systemMenu.Show(titleBar, New Point(appIcon.Left, appIcon.Bottom))

    End Sub

    Private Sub MinimizeWindow(sender As Object, e As EventArgs)

        Me.WindowState = FormWindowState.Minimized

    End Sub

    Private Sub MaximizeWindow(sender As Object, e As EventArgs)

        If maximized Then Return

        normalBounds = Me.Bounds
        maximized = True

        Me.Bounds = Screen.FromControl(Me).WorkingArea
        btnMax.Text = "2"

    End Sub

    Private Sub RestoreWindow(sender As Object, e As EventArgs)

        If Not maximized Then Return

        maximized = False
        Me.Bounds = normalBounds
        btnMax.Text = "1"

    End Sub

    Private Sub ToggleMaximize(sender As Object, e As EventArgs)

        If maximized Then
            RestoreWindow(sender, e)
        Else
            MaximizeWindow(sender, e)
        End If

    End Sub

    Private Sub MoveWindow(sender As Object, e As EventArgs)

        If maximized Then Return

        dragging = True
        dragOffset = New Point(
            Cursor.Position.X - Me.Left,
            Cursor.Position.Y - Me.Top)

    End Sub

    Private Sub SizeWindow(sender As Object, e As EventArgs)

        MessageBox.Show(
            "Resize the window by dragging its edges.",
            "Windows 95",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

    End Sub

    Private Sub CloseWindow(sender As Object, e As EventArgs)

        Me.Close()

    End Sub

    Private Sub StartDrag(sender As Object, e As MouseEventArgs)

        If e.Button <> MouseButtons.Left OrElse maximized Then Return

        dragging = True
        dragOffset = New Point(
            Cursor.Position.X - Me.Left,
            Cursor.Position.Y - Me.Top)

    End Sub

    Private Sub DragWindow(sender As Object, e As MouseEventArgs)

        If Not dragging Then Return

        Me.Location = New Point(
            Cursor.Position.X - dragOffset.X,
            Cursor.Position.Y - dragOffset.Y)

    End Sub

    Private Sub StopDrag(sender As Object, e As MouseEventArgs)

        dragging = False

    End Sub

    Private Sub ActivateTitle(sender As Object, e As EventArgs)

        titleBar.BackColor = Color.Navy

    End Sub

    Private Sub DeactivateTitle(sender As Object, e As EventArgs)

        titleBar.BackColor = Color.Gray

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        ControlPaint.DrawBorder3D(
            e.Graphics,
            ClientRectangle,
            Border3DStyle.RaisedOuter)

    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)

        If disposing Then
            systemMenu.Dispose()

            If appIcon.Image IsNot Nothing Then
                appIcon.Image.Dispose()
                appIcon.Image = Nothing
            End If
        End If

        MyBase.Dispose(disposing)

    End Sub

End Class
