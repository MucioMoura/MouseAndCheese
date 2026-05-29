Imports System.Runtime.Intrinsics.X86

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblQueijos.BackColor = Color.FromArgb(128, 0, 0, 0)
        panelLoja.BackColor = Color.FromArgb(128, 0, 0, 0)
        lblQPM.BackColor = Color.FromArgb(128, 0, 0, 0)
        lblQPM.Text = "Queijos por mordida = " & queijosPorClick.ToString("F2")
        btnMordida.Text = "$" & precoMordida.ToString("F2")
        btnRato.Text = "$" & precoRato.ToString("F2")
    End Sub

    Dim queijos As Single = 0
    Dim queijosPorClick As Single = 1
    Dim queijosPorSegundo As Single = 0
    Dim precoMordida As Single = 10
    Dim qtMordida As Integer = 0
    Dim precoRato As Single = 50
    Dim qtRato As Integer = 0
    Dim lblHitMarker As New List(Of Label)
    Dim random As New Random()

    Private Sub Clicker_MouseDown(sender As Object, e As MouseEventArgs) Handles Clicker.MouseDown
        queijos += queijosPorClick
        lblQueijos.Text = "Queijos = " & queijos.ToString("F2")

        Dim txt As New Label()
        txt.Text = "+" & queijosPorClick.ToString("F2")

        txt.Font = New Font("ROG Fonts", 15, FontStyle.Bold)
        txt.ForeColor = Color.LimeGreen
        txt.AutoSize = True
        txt.BackColor = Color.Transparent

        txt.Parent = Clicker
        txt.Location = New Point(e.X - 10, e.Y - 10)

        txt.BringToFront()
        lblHitMarker.Add(txt)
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
        End If
    End Sub

    Private Sub timerRato_Tick(sender As Object, e As EventArgs) Handles timerRato.Tick
        queijos += qtRato * 1
        lblQueijos.Text = "Queijos = " & queijos.ToString("F2")

        If queijos >= precoMordida Then
            btnMordida.Enabled = True
            lblMordida.Enabled = True
            lblQtMordida.Enabled = True
        Else
            btnMordida.Enabled = False
            lblMordida.Enabled = False
            lblQtMordida.Enabled = False
        End If

        If queijos >= precoRato Then
            btnRato.Enabled = True
            lblRato.Enabled = True
            lblQtRato.Enabled = True
        Else
            btnRato.Enabled = False
            lblRato.Enabled = False
            lblQtRato.Enabled = False
        End If
    End Sub

    Private Sub btnRato_Click(sender As Object, e As EventArgs) Handles btnRato.Click
        If queijos >= precoRato Then
            queijos -= precoRato
            qtRato += 1
            lblQtRato.Text = "Possui = " & qtRato
            precoRato *= 1.4
            btnRato.Text = "$" & precoRato.ToString("F2")
            lblQueijos.Text = "Queijos = " & queijos.ToString("F2")

            Dim newRato As New PictureBox()

            newRato.Image = My.Resources.rato
            newRato.SizeMode = PictureBoxSizeMode.Zoom
            newRato.BackColor = Color.Transparent
            newRato.Size = New Size(50, 50)

            Dim posY As Integer = Me.ClientSize.Height - 80
            Dim posX As Integer = random.Next(0, Me.ClientSize.Width - 50)

            newRato.Location = New Point(posX, posY)
            Me.Controls.Add(newRato)
            newRato.BringToFront()
        End If
    End Sub

    Private Sub timerHitMarker_Tick(sender As Object, e As EventArgs) Handles timerHitMarker.Tick
        For i As Integer = lblHitMarker.Count - 1 To 0 Step -1
            Dim txt As Label = lblHitMarker(i)

            txt.Top -= 3

            If txt.Top < 0 Then
                txt.Dispose()
                lblHitMarker.RemoveAt(i)
            End If
        Next
    End Sub
End Class
