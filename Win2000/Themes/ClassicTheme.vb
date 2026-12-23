
Imports System.Drawing
Imports System.Windows.Forms

Namespace Win2000

    Public NotInheritable Class ClassicTheme

        Public Enum Style
            Windows2000
            WindowsME
        End Enum

        Public Shared Property Current As Style = Style.Windows2000

        Public Shared ReadOnly Property Background As Color
            Get
                Return Color.FromArgb(212, 208, 200)
            End Get
        End Property

        Public Shared ReadOnly Property Highlight As Color
            Get
                Return Color.White
            End Get
        End Property

        Public Shared ReadOnly Property Shadow As Color
            Get
                Return Color.FromArgb(128, 128, 128)
            End Get
        End Property

        Public Shared ReadOnly Property DarkShadow As Color
            Get
                Return Color.FromArgb(64, 64, 64)
            End Get
        End Property

        Public Shared ReadOnly Property TitleBar As Color
            Get
                Return Color.FromArgb(10, 36, 106)
            End Get
        End Property

        Public Shared ReadOnly Property TitleBarInactive As Color
            Get
                Return Color.FromArgb(128, 128, 128)
            End Get
        End Property

        Public Shared ReadOnly Property Desktop As Color
            Get
                If Current = Style.WindowsME Then
                    Return Color.FromArgb(58, 110, 165)
                End If

                Return Color.FromArgb(0, 128, 128)
            End Get
        End Property

        Public Shared ReadOnly Property DefaultFont As Font
            Get
                Return New Font("Tahoma", 8.25F)
            End Get
        End Property

        Public Shared Sub Apply(control As Control)

            control.BackColor = Background
            control.ForeColor = Color.Black
            control.Font = DefaultFont

            For Each child As Control In control.Controls
                Apply(child)
            Next

            control.Invalidate()

        End Sub

    End Class

End Namespace
