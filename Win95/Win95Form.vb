Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D

Public Class Win95Form
    Inherits Form

    Private ReadOnly titleBar As New Panel()
    Private ReadOnly titleText As New Label()
    Private ReadOnly appIcon As New PictureBox()

    Private ReadOnly btnMin As New Button()
    Private ReadOnly btnMax As New Button()
    Private ReadOnly btnClose As New Button()

    Private ReadOnly sysMenu As New ContextMenuStrip()

    Private dragging As Boolean
    Private dragOffset As Point
    Private oldBounds As Rectangle
    Private isMaximized As Boolean
    Public Event IconChanged(sender As Object, e As EventArgs)

    Public Sub New()

        Me.FormBorderStyle = FormBorderStyle.None
        Me.BackColor = Color.FromArgb(192, 192, 192)
        Me.Font = New Font("Microsoft Sans Serif", 8.25F)
        Me.Size = New Size(640, 480)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Padding = New Padding(4, 25, 4, 4)
        Me.DoubleBuffered = True

        ' Windows 95 title bar
        With titleBar
            .BackColor = Color.Navy
            .Location = New Point(4, 4)
            .Size = New Size(Me.ClientSize.Width - 8, 19)
            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Left Or
                      AnchorStyles.Right
        End With

        ' Application icon
        With appIcon
            .Location = New Point(2, 1)
            .Size = New Size(16, 16)
            .SizeMode = PictureBoxSizeMode.StretchImage
            .BackColor = Color.Navy
        End With

        ' Title text
        With titleText
            .Location = New Point(21, 0)
            .Size = New Size(titleBar.Width - 94, 19)
            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Left Or
                      AnchorStyles.Right
            .Text = Me.Text
            .ForeColor = Color.White
            .BackColor = Color.Navy
            .Font = New Font("Microsoft Sans Serif",
                             8.25F, FontStyle.Bold)
            .TextAlign = ContentAlignment.MiddleLeft
            .AutoEllipsis = True
        End With

        ' Minimize, maximize and close
        SetupButton(btnMin, "_")
        SetupButton(btnMax, "□")
        SetupButton(btnClose, "×")

        btnMin.Location = New Point(titleBar.Width - 65, 2)
        btnMax.Location = New Point(titleBar.Width - 44, 2)
        btnClose.Location = New Point(titleBar.Width - 21, 2)

        btnMin.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnMax.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        titleBar.Controls.Add(appIcon)
        titleBar.Controls.Add(titleText)
        titleBar.Controls.Add(btnMin)
        titleBar.Controls.Add(btnMax)
        titleBar.Controls.Add(btnClose)

        Me.Controls.Add(titleBar)
        titleBar.BringToFront()

        AddHandler btnClose.Click, Sub(s, e) Me.Close()

        AddHandler btnMin.Click,
            Sub(s, e) Me.WindowState = FormWindowState.Minimized

        AddHandler btnMax.Click, AddressOf ToggleMaximize

        AddHandler Me.TextChanged, AddressOf UpdateTitle
        AddHandler Me.IconChanged, AddressOf UpdateIcon

        AddHandler titleBar.MouseDown, AddressOf StartDrag
        AddHandler titleText.MouseDown, AddressOf StartDrag

        AddHandler titleBar.MouseMove, AddressOf MoveForm
        AddHandler titleText.MouseMove, AddressOf MoveForm

        AddHandler titleBar.MouseUp, AddressOf StopDrag
        AddHandler titleText.MouseUp, AddressOf StopDrag

        AddHandler titleBar.DoubleClick, AddressOf ToggleMaximize
        AddHandler titleText.DoubleClick, AddressOf ToggleMaximize

        ' System menu
        sysMenu.Items.Add("Restore", Nothing,
            Sub(s, e)
                If isMaximized Then ToggleMaximize(s, e)
                Me.WindowState = FormWindowState.Normal
            End Sub)

        sysMenu.Items.Add("Move", Nothing,
            Sub(s, e)
                If Not isMaximized Then
                    dragOffset = New Point(100, 12)
                    dragging = True
                    titleBar.Capture = True
                End If
            End Sub)

        Dim minimizeButton As New Win95Button()
        minimizeButton.Text = "_"
        AddHandler minimizeButton.Click, Sub(s, e) Me.WindowState = FormWindowState.Minimized

        Dim maximizeButton As New Win95Button()
        maximizeButton.Text = "□"
        AddHandler maximizeButton.Click, AddressOf ToggleMaximize

        sysMenu.Items.Add("-")

        Dim closeButton As New Win95Button()
        closeButton.Text = "×"
        AddHandler closeButton.Click, Sub(s, e) Me.Close()

        AddHandler appIcon.Click,
            Sub(s, e) sysMenu.Show(appIcon, 0, 16)

        AddHandler appIcon.DoubleClick,
            Sub(s, e) Me.Close()

        UpdateIcon(Me, EventArgs.Empty)

    End Sub

    Private Sub SetupButton(btn As Button, symbol As String)

        btn.Text = symbol
        btn.Size = New Size(19, 15)
        btn.BackColor = Color.Silver
        btn.ForeColor = Color.Black
        btn.FlatStyle = FlatStyle.Standard
        btn.UseVisualStyleBackColor = False
        btn.TabStop = False
        btn.Font = New Font("Marlett", 8.25F)

        Select Case symbol
            Case "_"
                btn.Text = "0"
            Case "□"
                btn.Text = "1"
            Case "×"
                btn.Text = "r"
        End Select

    End Sub

    Private Sub UpdateTitle(sender As Object, e As EventArgs)
        titleText.Text = Me.Text
    End Sub

    Private Sub UpdateIcon(sender As Object, e As EventArgs)

        If Me.Icon IsNot Nothing Then
            If appIcon.Image IsNot Nothing Then
                appIcon.Image.Dispose()
            End If

            appIcon.Image = Me.Icon.ToBitmap()
        End If

    End Sub

    Private Sub StartDrag(sender As Object, e As MouseEventArgs)

        If e.Button <> MouseButtons.Left Then Return
        If isMaximized Then Return

        dragging = True

        dragOffset = New Point(
            Cursor.Position.X - Me.Left,
            Cursor.Position.Y - Me.Top)

        DirectCast(sender, Control).Capture = True

    End Sub

    Private Sub MoveForm(sender As Object, e As MouseEventArgs)

        If Not dragging Then Return

        Me.Location = New Point(
            Cursor.Position.X - dragOffset.X,
            Cursor.Position.Y - dragOffset.Y)

    End Sub

    Private Sub StopDrag(sender As Object, e As MouseEventArgs)

        dragging = False
        DirectCast(sender, Control).Capture = False

    End Sub

    Private Sub ToggleMaximize(sender As Object, e As EventArgs)

        If isMaximized Then

            isMaximized = False
            Me.Bounds = oldBounds
            btnMax.Text = "1"

        Else

            oldBounds = Me.Bounds
            isMaximized = True
            Me.Bounds = Screen.FromControl(Me).WorkingArea
            btnMax.Text = "2"

        End If

    End Sub

    Protected Overrides Sub OnActivated(e As EventArgs)

        MyBase.OnActivated(e)

        titleBar.BackColor = Color.Navy
        titleText.BackColor = Color.Navy
        titleText.ForeColor = Color.White
        appIcon.BackColor = Color.Navy

    End Sub

    Protected Overrides Sub OnDeactivate(e As EventArgs)

        MyBase.OnDeactivate(e)

        titleBar.BackColor = Color.Gray
        titleText.BackColor = Color.Gray
        titleText.ForeColor = Color.Silver
        appIcon.BackColor = Color.Gray

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        ControlPaint.DrawBorder3D(
            e.Graphics,
            Me.ClientRectangle,
            Border3DStyle.Raised)

    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)

        If disposing Then
            sysMenu.Dispose()
        End If

        MyBase.Dispose(disposing)

    End Sub

End Class