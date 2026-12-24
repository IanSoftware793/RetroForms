Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1ProgressBar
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
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        BackColor = Color.Silver
        Size = New Size(200, 22)

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics

        g.Clear(BackColor)
        Win3_1Theme.DrawSunken(g, ClientRectangle)

        Dim available As Integer = Math.Max(0, Width - 6)
        Dim filled As Integer = CInt(available * currentValue / 100)

        For x As Integer = 0 To filled - 1 Step 10

            Dim segmentWidth As Integer = Math.Min(8, filled - x)

            If Height > 6 Then
                g.FillRectangle(
                    Brushes.Navy,
                    3 + x, 3,
                    segmentWidth, Height - 6)
            End If

        Next

    End Sub

End Class