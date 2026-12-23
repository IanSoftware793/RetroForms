Imports System.Drawing
Imports System.Windows.Forms

Public Class Form1

    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        Me.Text = "Windows 3.1 Application"
        Me.BackColor = Win31Theme.Background
        Me.Font = Win31Theme.DefaultFont
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(640, 400)

        Dim btn As New Win31Button()

        btn.Name = "Button1"
        btn.Text = "OK"
        btn.Location = New Point(20, 20)

        Me.Controls.Add(btn)

        AddHandler btn.Click, AddressOf Button1_Click

    End Sub

    Private Sub Button1_Click(
        sender As Object,
        e As EventArgs
    )

        MessageBox.Show("Hello!")

    End Sub

End Class