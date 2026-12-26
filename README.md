<img width="153" height="102" alt="image" src="https://github.com/user-attachments/assets/28db96bd-050f-46fd-ac41-50a8762b1c99" />

# RetroForms
A collection of classic Windows Forms controls inspired by Windows 3.1, Windows 95, Windows 98, Windows 2000, Windows ME, Windows XP, Windows Vista and Windows 7.

## Setup – Applying Styles to UI Objects

RetroForms provides retro Windows-inspired styling for Windows Forms controls.

### 1. Select a Theme

```vb
Imports System.Drawing
Imports System.Windows.Forms

Public Class Form1

    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        Me.Text = "RetroForms Application"
        Me.BackColor = Theme.Background
        Me.Font = Theme.DefaultFont
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(640, 400)

        Dim btn As New ButtonTheme()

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
```

Available themes:
- Windows 95
- Windows 98
- Windows 2000
- Windows XP
- Windows 7
- Windows Vista

## 2. Supported UI Objects

| UI Object | Description |
|---|---|
| Button | Themed buttons |
| Text | Themed text and labels |
| Group | Themed group boxes |
| Panel | Themed panels |
| ProgressBar | Themed progress indicators |
| TextBox | Themed text input fields |
| Theme | Changes the overall UI appearance |

If Style of Form Exist, Copy and paste this code:
```vb
    Inherits WinOSForm
```
