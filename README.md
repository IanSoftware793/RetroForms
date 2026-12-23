<img width="153" height="109" alt="image" src="https://github.com/user-attachments/assets/21f65869-fefd-447f-a847-ad7c102001fa" />

# RetroForms
A collection of classic Windows Forms controls inspired by Windows 3.1, Windows 95, Windows 98, Windows 2000, Windows ME and Windows XP.

## Setup – Applying Styles to UI Objects

RetroForms provides retro Windows-inspired styling for Windows Forms controls.

### 1. Select a Theme

```vb
RetroTheme.Current = RetroTheme.Style.Windows7
RetroTheme.Apply(Me)
```

Available themes:
- Windows 95
- Windows 2000
- Windows 7
- Windows Vista
- Windows XP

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

## 3. Apply Styles to Objects

You can apply the selected theme to your form and its child controls.

```vb
RetroTheme.Apply(Me)
```

## 4. Example – Windows 7 Interface

```vb
Imports RetroForms

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        RetroTheme.Current = RetroTheme.Style.Windows7
        RetroTheme.Apply(Me)

    End Sub

End Class
```

## 5. Customize UI Objects

```vb
Button1.Text = "OK"

Label1.Text = "Welcome to RetroForms"

GroupBox1.Text = "Settings"

Panel1.BackColor = Color.White

ProgressBar1.Value = 50

TextBox1.Text = "Enter text here"
```

**Note:** Custom visual appearances depend on the RetroForms controls and the selected theme. Standard Windows Forms controls may retain some native styling.
