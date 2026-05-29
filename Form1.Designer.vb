<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Clicker = New PictureBox()
        lblQueijos = New Label()
        panelLoja = New Panel()
        lblQtRato = New Label()
        lblRato = New Label()
        btnRato = New Button()
        lblQtMordida = New Label()
        lblMordida = New Label()
        btnMordida = New Button()
        btnLoja = New Button()
        lblQPM = New Label()
        timerRato = New Timer(components)
        timerHitMarker = New Timer(components)
        CType(Clicker, ComponentModel.ISupportInitialize).BeginInit()
        panelLoja.SuspendLayout()
        SuspendLayout()
        ' 
        ' Clicker
        ' 
        Clicker.BackColor = Color.Transparent
        Clicker.Image = My.Resources.Resources.cheese1
        Clicker.Location = New Point(393, 115)
        Clicker.Name = "Clicker"
        Clicker.Size = New Size(312, 249)
        Clicker.SizeMode = PictureBoxSizeMode.Zoom
        Clicker.TabIndex = 0
        Clicker.TabStop = False
        ' 
        ' lblQueijos
        ' 
        lblQueijos.AutoSize = True
        lblQueijos.BackColor = Color.Black
        lblQueijos.Font = New Font("ROG Fonts", 15F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblQueijos.ForeColor = Color.White
        lblQueijos.Location = New Point(39, 19)
        lblQueijos.Margin = New Padding(30, 10, 30, 5)
        lblQueijos.Name = "lblQueijos"
        lblQueijos.Size = New Size(203, 24)
        lblQueijos.TabIndex = 1
        lblQueijos.Text = "Queijos = 0.00"
        ' 
        ' panelLoja
        ' 
        panelLoja.BackColor = Color.Black
        panelLoja.Controls.Add(lblQtRato)
        panelLoja.Controls.Add(lblRato)
        panelLoja.Controls.Add(btnRato)
        panelLoja.Controls.Add(lblQtMordida)
        panelLoja.Controls.Add(lblMordida)
        panelLoja.Controls.Add(btnMordida)
        panelLoja.Location = New Point(39, 113)
        panelLoja.Margin = New Padding(30, 5, 30, 30)
        panelLoja.Name = "panelLoja"
        panelLoja.Size = New Size(321, 137)
        panelLoja.TabIndex = 3
        panelLoja.Visible = False
        ' 
        ' lblQtRato
        ' 
        lblQtRato.AutoSize = True
        lblQtRato.BackColor = Color.Transparent
        lblQtRato.Enabled = False
        lblQtRato.Font = New Font("ROG Fonts", 9F)
        lblQtRato.ForeColor = Color.White
        lblQtRato.Location = New Point(26, 101)
        lblQtRato.Name = "lblQtRato"
        lblQtRato.Size = New Size(94, 14)
        lblQtRato.TabIndex = 10
        lblQtRato.Text = "Possui =  0"
        ' 
        ' lblRato
        ' 
        lblRato.AutoSize = True
        lblRato.BackColor = Color.Transparent
        lblRato.Enabled = False
        lblRato.Font = New Font("ROG Fonts", 9F)
        lblRato.ForeColor = Color.White
        lblRato.Location = New Point(26, 87)
        lblRato.Name = "lblRato"
        lblRato.Size = New Size(132, 14)
        lblRato.TabIndex = 9
        lblRato.Text = "Adicionar rato"
        ' 
        ' btnRato
        ' 
        btnRato.Enabled = False
        btnRato.Font = New Font("ROG Fonts", 9F)
        btnRato.Location = New Point(199, 87)
        btnRato.Name = "btnRato"
        btnRato.Size = New Size(109, 28)
        btnRato.TabIndex = 8
        btnRato.Text = "$100.00"
        btnRato.UseVisualStyleBackColor = True
        ' 
        ' lblQtMordida
        ' 
        lblQtMordida.AutoSize = True
        lblQtMordida.BackColor = Color.Transparent
        lblQtMordida.Enabled = False
        lblQtMordida.Font = New Font("ROG Fonts", 9F)
        lblQtMordida.ForeColor = Color.White
        lblQtMordida.Location = New Point(26, 44)
        lblQtMordida.Name = "lblQtMordida"
        lblQtMordida.Size = New Size(94, 14)
        lblQtMordida.TabIndex = 7
        lblQtMordida.Text = "Possui =  0"
        ' 
        ' lblMordida
        ' 
        lblMordida.AutoSize = True
        lblMordida.BackColor = Color.Transparent
        lblMordida.Enabled = False
        lblMordida.Font = New Font("ROG Fonts", 9F)
        lblMordida.ForeColor = Color.White
        lblMordida.Location = New Point(26, 30)
        lblMordida.Name = "lblMordida"
        lblMordida.Size = New Size(159, 14)
        lblMordida.TabIndex = 6
        lblMordida.Text = "Melhorar mordida"
        ' 
        ' btnMordida
        ' 
        btnMordida.Enabled = False
        btnMordida.Font = New Font("ROG Fonts", 9F)
        btnMordida.Location = New Point(199, 30)
        btnMordida.Name = "btnMordida"
        btnMordida.Size = New Size(109, 28)
        btnMordida.TabIndex = 5
        btnMordida.Text = "$20.00"
        btnMordida.UseVisualStyleBackColor = True
        ' 
        ' btnLoja
        ' 
        btnLoja.BackColor = Color.White
        btnLoja.Font = New Font("ROG Fonts", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLoja.ForeColor = Color.Black
        btnLoja.Location = New Point(39, 80)
        btnLoja.Margin = New Padding(30, 5, 30, 5)
        btnLoja.Name = "btnLoja"
        btnLoja.Size = New Size(162, 23)
        btnLoja.TabIndex = 4
        btnLoja.Text = "Loja"
        btnLoja.UseVisualStyleBackColor = False
        ' 
        ' lblQPM
        ' 
        lblQPM.AutoSize = True
        lblQPM.BackColor = Color.Black
        lblQPM.Font = New Font("ROG Fonts", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblQPM.ForeColor = Color.White
        lblQPM.Location = New Point(39, 53)
        lblQPM.Margin = New Padding(30, 5, 30, 5)
        lblQPM.Name = "lblQPM"
        lblQPM.Size = New Size(260, 17)
        lblQPM.TabIndex = 5
        lblQPM.Text = "Queijos por mordida = 1.00"
        ' 
        ' timerRato
        ' 
        timerRato.Enabled = True
        ' 
        ' timerHitMarker
        ' 
        timerHitMarker.Enabled = True
        timerHitMarker.Interval = 20
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.woodBackground
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(777, 482)
        Controls.Add(lblQPM)
        Controls.Add(btnLoja)
        Controls.Add(panelLoja)
        Controls.Add(lblQueijos)
        Controls.Add(Clicker)
        FormBorderStyle = FormBorderStyle.Fixed3D
        Name = "Form1"
        Text = "Form1"
        CType(Clicker, ComponentModel.ISupportInitialize).EndInit()
        panelLoja.ResumeLayout(False)
        panelLoja.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Clicker As PictureBox
    Friend WithEvents lblQueijos As Label
    Friend WithEvents panelLoja As Panel
    Friend WithEvents btnMordida As Button
    Friend WithEvents btnLoja As Button
    Friend WithEvents lblMordida As Label
    Friend WithEvents lblQtRato As Label
    Friend WithEvents lblRato As Label
    Friend WithEvents btnRato As Button
    Friend WithEvents lblQtMordida As Label
    Friend WithEvents lblQPM As Label
    Friend WithEvents timerRato As Timer
    Friend WithEvents timerHitMarker As Timer

End Class
