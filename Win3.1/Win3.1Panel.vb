Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft

Public Class Win3_1Panel
    Inherits Panel

    Public Sub New()

        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        BackColor = Win3_1Theme.Background
        ForeColor = Win3_1Theme.Text
        Font = Win3_1Theme.GetFont()

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        MyBase.OnPaint(e)
        Win3_1Theme.DrawRaised(e.Graphics, ClientRectangle)

    End Sub

End Class