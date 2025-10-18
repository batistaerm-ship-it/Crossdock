<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Transferencia
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtqtd = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtend = New System.Windows.Forms.TextBox()
        Me.txtnota = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtnotam = New System.Windows.Forms.TextBox()
        Me.txtqtdm = New System.Windows.Forms.TextBox()
        Me.txtendm = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.TxtObs = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmdFechar = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtqtd)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txtend)
        Me.Panel1.Controls.Add(Me.txtnota)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(139, 130)
        Me.Panel1.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(3, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Quantidade"
        '
        'txtqtd
        '
        Me.txtqtd.Location = New System.Drawing.Point(3, 103)
        Me.txtqtd.Name = "txtqtd"
        Me.txtqtd.ReadOnly = True
        Me.txtqtd.Size = New System.Drawing.Size(100, 20)
        Me.txtqtd.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 47)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Endereço"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(30, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Nota"
        '
        'txtend
        '
        Me.txtend.Location = New System.Drawing.Point(3, 63)
        Me.txtend.Name = "txtend"
        Me.txtend.ReadOnly = True
        Me.txtend.Size = New System.Drawing.Size(100, 20)
        Me.txtend.TabIndex = 1
        '
        'txtnota
        '
        Me.txtnota.Location = New System.Drawing.Point(0, 24)
        Me.txtnota.Name = "txtnota"
        Me.txtnota.ReadOnly = True
        Me.txtnota.Size = New System.Drawing.Size(100, 20)
        Me.txtnota.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.txtnotam)
        Me.Panel2.Controls.Add(Me.txtqtdm)
        Me.Panel2.Controls.Add(Me.txtendm)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Location = New System.Drawing.Point(264, 12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(154, 130)
        Me.Panel2.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 87)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(62, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Quantidade"
        '
        'txtnotam
        '
        Me.txtnotam.Location = New System.Drawing.Point(3, 24)
        Me.txtnotam.Name = "txtnotam"
        Me.txtnotam.ReadOnly = True
        Me.txtnotam.Size = New System.Drawing.Size(100, 20)
        Me.txtnotam.TabIndex = 6
        '
        'txtqtdm
        '
        Me.txtqtdm.Location = New System.Drawing.Point(6, 103)
        Me.txtqtdm.Name = "txtqtdm"
        Me.txtqtdm.Size = New System.Drawing.Size(100, 20)
        Me.txtqtdm.TabIndex = 10
        '
        'txtendm
        '
        Me.txtendm.Location = New System.Drawing.Point(6, 63)
        Me.txtendm.Name = "txtendm"
        Me.txtendm.Size = New System.Drawing.Size(100, 20)
        Me.txtendm.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 47)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Endereço"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(6, 8)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 13)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Nota"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.CrosDcokPhl.My.Resources.Resources.image2021_10_28_14_34_35
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(158, 22)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(100, 50)
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'TxtObs
        '
        Me.TxtObs.Location = New System.Drawing.Point(12, 164)
        Me.TxtObs.Multiline = True
        Me.TxtObs.Name = "TxtObs"
        Me.TxtObs.Size = New System.Drawing.Size(406, 59)
        Me.TxtObs.TabIndex = 2
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(15, 148)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(76, 13)
        Me.Label7.TabIndex = 3
        Me.Label7.Text = "Observaçãoes"
        '
        'cmdFechar
        '
        Me.cmdFechar.FlatAppearance.BorderSize = 0
        Me.cmdFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdFechar.Image = Global.CrosDcokPhl.My.Resources.Resources.Fechar
        Me.cmdFechar.Location = New System.Drawing.Point(157, 75)
        Me.cmdFechar.Name = "cmdFechar"
        Me.cmdFechar.Size = New System.Drawing.Size(101, 60)
        Me.cmdFechar.TabIndex = 4
        Me.cmdFechar.UseVisualStyleBackColor = True
        '
        'Frm_Transferencia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.ClientSize = New System.Drawing.Size(433, 222)
        Me.ControlBox = False
        Me.Controls.Add(Me.cmdFechar)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TxtObs)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Transferencia"
        Me.Text = "Fazer Transferencia de Estoque"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents txtqtd As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtend As TextBox
    Friend WithEvents txtnota As TextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents txtnotam As TextBox
    Friend WithEvents txtqtdm As TextBox
    Friend WithEvents txtendm As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TxtObs As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents cmdFechar As Button
End Class
