Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class WinXPProgressBar
    Inherits Control

    Private currentValue As Integer = 0

    Public Property Value As Integer
        Get
            Return currentValue
        End Get
        Set(value As Integer)
            currentValue = Math.Max(0, Math.Min(100, value))
            Invalidate()
        End Set
    End Property

    Public Sub New()

        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        Size = New Size(220, 20)
        BackColor = Color.White

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        g.Clear(Color.White)

        ControlPaint.DrawBorder(
            g, ClientRectangle,
            Color.Gray, ButtonBorderStyle.Solid)

        Dim available As Integer = Math.Max(0, Width - 6)
        Dim filled As Integer = CInt(available * currentValue / 100)

        If Height < 7 Then Return

        For x As Integer = 0 To filled - 1 Step 9

            Dim w As Integer = Math.Min(6, filled - x)

            Dim r As New Rectangle(
                x + 3, 3, w, Height - 6)

            Using b As New LinearGradientBrush(
                r,
                Color.FromArgb(170, 245, 100),
                Color.FromArgb(45, 170, 35),
                90.0F)

                g.FillRectangle(b, r)

            End Using

        Next

    End Sub

End Class