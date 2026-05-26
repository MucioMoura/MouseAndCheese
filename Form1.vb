Imports System.Runtime.Intrinsics.X86

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblQueijos.BackColor = Color.FromArgb(128, 0, 0, 0)
        panelLoja.BackColor = Color.FromArgb(128, 0, 0, 0)
        lblQPM.BackColor = Color.FromArgb(128, 0, 0, 0)
    End Sub

    Dim queijos As Single = 0
    Dim queijosPorClick As Single = 1
    Dim queijosPorSegundo As Single = 0
    Dim precoMordida As Single = 20
    Dim qtMordida As Integer = 0
    Dim precoRato As Single = 100
    Dim qtRato As Integer = 0

    Private Sub Clicker_MouseDown(sender As Object, e As MouseEventArgs) Handles Clicker.MouseDown
        queijos += queijosPorClick
        lblQueijos.Text = "Queijos = " & queijos.ToString("F2")
    End Sub

    Private Sub btnLoja_Click(sender As Object, e As EventArgs) Handles btnLoja.Click
        If panelLoja.Visible Then
            panelLoja.Visible = False
        Else
            panelLoja.Visible = True
        End If
    End Sub

    Private Sub btnMordida_Click(sender As Object, e As EventArgs) Handles btnMordida.Click
        If queijos >= precoMordida Then
            queijos -= precoMordida
            queijosPorClick *= 1.5
            lblQPM.Text = "Queijos por mordida = " & queijosPorClick.ToString("F2")
            precoMordida *= 1.6
            btnMordida.Text = "$" & precoMordida.ToString("F2")
            qtMordida += 1
            lblQtMordida.Text = "Possui = " & qtMordida
            lblQueijos.Text = "Queijos = " & queijos.ToString("F2")
        Else
            MessageBox.Show("Você não tem queijos suficientes para comprar a mordida!")
        End If
    End Sub
End Class
