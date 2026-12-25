
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D

Public Class Win95Form
    Inherits Form

    ' ==========================================
    ' WINDOWS 95 CONTROLS
    ' ==========================================

    Private ReadOnly titleBar As New Panel()
    Private ReadOnly titleText As New Label()
    Private ReadOnly appIcon As New PictureBox()

    Private ReadOnly btnMin As New Win95Button()
    Private ReadOnly btnMax As New Win95Button()
    Private ReadOnly btnClose As New Win95Button()

    Private ReadOnly sysMenu As New ContextMenuStrip()

    ' ==========================================
    ' WINDOW VARIABLES
    ' ==========================================

    Private dragging As Boolean = False
    Private dragOffset As Point

    Private oldBounds As Rectangle
    Private isMaximized As Boolean = False

    Private activeTitleColor As Color = Color.Navy
    Private inactiveTitleColor As Color = Color.Gray

    Private Const BorderSize As Integer = 4
    Private Const TitleBarHeight As Integer = 19
    Public Event IconChanged(sender As Object, e As EventArgs)

    ' ==========================================
    ' CONSTRUCTOR
    ' ==========================================

    Public Sub New()

        Me.FormBorderStyle = FormBorderStyle.None
        Me.BackColor = Win95Theme.Background
        Me.Font = Win95Theme.DefaultFont

        Me.Size = New Size(640, 480)
        Me.MinimumSize = New Size(200, 100)

        Me.StartPosition = FormStartPosition.CenterScreen
        Me.DoubleBuffered = True
        Me.KeyPreview = True

        InitializeTitleBar()
        InitializeIcon()
        InitializeTitle()
        InitializeButtons()
        InitializeSystemMenu()
        InitializeEvents()

        UpdateTitle(Me, EventArgs.Empty)
        UpdateIcon(Me, EventArgs.Empty)

    End Sub

    ' ==========================================
    ' TITLE BAR
    ' ==========================================

    Private Sub InitializeTitleBar()

        With titleBar

            .BackColor = activeTitleColor

            .Location = New Point(
                BorderSize,
                BorderSize)

            .Size = New Size(
                Me.ClientSize.Width - (BorderSize * 2),
                TitleBarHeight)

            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Left Or
                      AnchorStyles.Right

        End With

        Me.Controls.Add(titleBar)

    End Sub

    ' ==========================================
    ' APPLICATION ICON
    ' ==========================================

    Private Sub InitializeIcon()

        With appIcon

            .Location = New Point(2, 1)
            .Size = New Size(16, 16)

            .SizeMode = PictureBoxSizeMode.StretchImage

            .BackColor = activeTitleColor

            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Left

        End With

        titleBar.Controls.Add(appIcon)

    End Sub

    ' ==========================================
    ' WINDOW TITLE
    ' ==========================================

    Private Sub InitializeTitle()

        With titleText

            .Location = New Point(21, 0)

            .Size = New Size(
                titleBar.Width - 94,
                TitleBarHeight)

            .Text = Me.Text

            .ForeColor = Color.White
            .BackColor = activeTitleColor

            .Font = New Font(
                "Microsoft Sans Serif",
                8.25F,
                FontStyle.Bold)

            .TextAlign = ContentAlignment.MiddleLeft
            .AutoEllipsis = True

            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Left Or
                      AnchorStyles.Right

        End With

        titleBar.Controls.Add(titleText)

    End Sub

    ' ==========================================
    ' WINDOW BUTTONS
    ' ==========================================

    Private Sub InitializeButtons()

        SetupButton(btnMin, "0")
        SetupButton(btnMax, "1")
        SetupButton(btnClose, "r")

        ' Minimize
        With btnMin

            .Size = New Size(19, 15)

            .Location = New Point(
                titleBar.Width - 65,
                2)

            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Right

        End With

        ' Maximize
        With btnMax

            .Size = New Size(19, 15)

            .Location = New Point(
                titleBar.Width - 44,
                2)

            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Right

        End With

        ' Close
        With btnClose

            .Size = New Size(19, 15)

            .Location = New Point(
                titleBar.Width - 21,
                2)

            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Right

        End With

        titleBar.Controls.Add(btnMin)
        titleBar.Controls.Add(btnMax)
        titleBar.Controls.Add(btnClose)

    End Sub

    ' ==========================================
    ' BUTTON CONFIGURATION
    ' ==========================================

    Private Sub SetupButton(
        btn As Win95Button,
        symbol As String)

        With btn

            .Text = symbol

            .Size = New Size(19, 15)

            .BackColor = Win95Theme.Background
            .ForeColor = Color.Black

            .Font = New Font("Marlett", 8.25F)

            .TabStop = False

            .Margin = Padding.Empty

            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Right

        End With

    End Sub

    ' ==========================================
    ' SYSTEM MENU
    ' ==========================================

    Private Sub InitializeSystemMenu()

        sysMenu.Items.Add(
            "Restore",
            Nothing,
            AddressOf MenuRestore)

        sysMenu.Items.Add(
            "Move",
            Nothing,
            AddressOf MenuMove)

        sysMenu.Items.Add(
            "Size",
            Nothing,
            AddressOf MenuSize)

        sysMenu.Items.Add(
            "Minimize",
            Nothing,
            AddressOf MenuMinimize)

        sysMenu.Items.Add(
            "Maximize",
            Nothing,
            AddressOf MenuMaximize)

        sysMenu.Items.Add("-")

        sysMenu.Items.Add(
            "Close",
            Nothing,
            AddressOf MenuClose)

        AddHandler appIcon.Click,
            Sub(s, e)

                sysMenu.Show(
                    appIcon,
                    New Point(0, appIcon.Height))

            End Sub

        AddHandler appIcon.DoubleClick,
            Sub(s, e)

                Me.Close()

            End Sub

    End Sub

    ' ==========================================
    ' SYSTEM MENU COMMANDS
    ' ==========================================

    Private Sub MenuRestore(sender As Object, e As EventArgs)

        RestoreWindow()

    End Sub

    Private Sub MenuMove(sender As Object, e As EventArgs)

        If isMaximized Then Return

        Me.Activate()

        dragging = False

        dragOffset = New Point(100, 12)

        titleBar.Capture = True

        dragging = True

    End Sub

    Private Sub MenuSize(sender As Object, e As EventArgs)

        Me.Activate()

    End Sub

    Private Sub MenuMinimize(sender As Object, e As EventArgs)

        Me.WindowState = FormWindowState.Minimized

    End Sub

    Private Sub MenuMaximize(sender As Object, e As EventArgs)

        If Not isMaximized Then

            ToggleMaximize(sender, e)

        End If

    End Sub

    Private Sub MenuClose(sender As Object, e As EventArgs)

        Me.Close()

    End Sub

    ' ==========================================
    ' EVENTS
    ' ==========================================

    Private Sub InitializeEvents()

        AddHandler btnMin.Click,
            Sub(s, e)

                Me.WindowState = FormWindowState.Minimized

            End Sub

        AddHandler btnMax.Click,
            AddressOf ToggleMaximize

        AddHandler btnClose.Click,
            Sub(s, e)

                Me.Close()

            End Sub

        AddHandler Me.TextChanged,
            AddressOf UpdateTitle

        AddHandler Me.IconChanged,
            AddressOf UpdateIcon

        AddHandler titleBar.MouseDown,
            AddressOf StartDrag

        AddHandler titleText.MouseDown,
            AddressOf StartDrag

        AddHandler titleBar.MouseMove,
            AddressOf MoveForm

        AddHandler titleText.MouseMove,
            AddressOf MoveForm

        AddHandler titleBar.MouseUp,
            AddressOf StopDrag

        AddHandler titleText.MouseUp,
            AddressOf StopDrag

        AddHandler titleBar.DoubleClick,
            AddressOf ToggleMaximize

        AddHandler titleText.DoubleClick,
            AddressOf ToggleMaximize

        AddHandler Me.Resize,
            AddressOf WindowResize

    End Sub

    ' ==========================================
    ' AUTOMATIC ANCHOR LAYOUT
    ' ==========================================

    Private Sub WindowResize(sender As Object, e As EventArgs)

        If Me.WindowState = FormWindowState.Minimized Then
            Return
        End If

        titleBar.Width = Me.ClientSize.Width - (BorderSize * 2)

        titleText.Width = titleBar.Width - 94

        btnMin.Location = New Point(
            titleBar.Width - 65,
            2)

        btnMax.Location = New Point(
            titleBar.Width - 44,
            2)

        btnClose.Location = New Point(
            titleBar.Width - 21,
            2)

        titleBar.Invalidate()

    End Sub

    ' ==========================================
    ' UPDATE TITLE
    ' ==========================================

    Private Sub UpdateTitle(sender As Object, e As EventArgs)

        titleText.Text = Me.Text

    End Sub

    ' ==========================================
    ' UPDATE ICON
    ' ==========================================

    Private Sub UpdateIcon(sender As Object, e As EventArgs)

        If appIcon.Image IsNot Nothing Then

            appIcon.Image.Dispose()
            appIcon.Image = Nothing

        End If

        If Me.Icon IsNot Nothing Then

            appIcon.Image = Me.Icon.ToBitmap()

        End If

    End Sub

    ' ==========================================
    ' WINDOW DRAGGING
    ' ==========================================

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
        If isMaximized Then Return

        Me.Location = New Point(
            Cursor.Position.X - dragOffset.X,
            Cursor.Position.Y - dragOffset.Y)

    End Sub

    Private Sub StopDrag(sender As Object, e As MouseEventArgs)

        dragging = False

        DirectCast(sender, Control).Capture = False

    End Sub

    ' ==========================================
    ' MAXIMIZE
    ' ==========================================

    Private Sub ToggleMaximize(sender As Object, e As EventArgs)

        If isMaximized Then

            RestoreWindow()

        Else

            oldBounds = Me.Bounds

            isMaximized = True

            Me.Bounds = Screen.FromControl(Me).WorkingArea

            btnMax.Text = "2"

        End If

    End Sub

    ' ==========================================
    ' RESTORE
    ' ==========================================

    Private Sub RestoreWindow()

        If Not isMaximized Then Return

        isMaximized = False

        Me.Bounds = oldBounds

        btnMax.Text = "1"

    End Sub

    ' ==========================================
    ' ACTIVE TITLE BAR
    ' ==========================================

    Protected Overrides Sub OnActivated(e As EventArgs)

        MyBase.OnActivated(e)

        titleBar.BackColor = activeTitleColor
        titleText.BackColor = activeTitleColor

        titleText.ForeColor = Color.White

        appIcon.BackColor = activeTitleColor

    End Sub

    ' ==========================================
    ' INACTIVE TITLE BAR
    ' ==========================================

    Protected Overrides Sub OnDeactivate(e As EventArgs)

        MyBase.OnDeactivate(e)

        titleBar.BackColor = inactiveTitleColor
        titleText.BackColor = inactiveTitleColor

        titleText.ForeColor = Color.Silver

        appIcon.BackColor = inactiveTitleColor

    End Sub

    ' ==========================================
    ' WINDOWS 95 WINDOW BORDER
    ' ==========================================

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)

        ControlPaint.DrawBorder3D(
            e.Graphics,
            Me.ClientRectangle,
            Border3DStyle.Raised)

    End Sub

    ' ==========================================
    ' CLEANUP
    ' ==========================================

    Protected Overrides Sub Dispose(disposing As Boolean)

        If disposing Then

            If appIcon.Image IsNot Nothing Then

                appIcon.Image.Dispose()
                appIcon.Image = Nothing

            End If

            sysMenu.Dispose()

        End If

        MyBase.Dispose(disposing)

    End Sub

End Class
