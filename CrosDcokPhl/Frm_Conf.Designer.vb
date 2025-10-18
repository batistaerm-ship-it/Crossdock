<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Conf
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
        Me.ConfigSist = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.CmbMetodo = New System.Windows.Forms.ComboBox()
        Me.TxtConfirmar = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtSenha = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtUsuario = New System.Windows.Forms.TextBox()
        Me.TxtBanco = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCaminho = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TxtImprimir = New System.Windows.Forms.TextBox()
        Me.CmdGravar = New System.Windows.Forms.Button()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ConfigSist
        '
        Me.ConfigSist.Location = New System.Drawing.Point(15, 156)
        Me.ConfigSist.Name = "ConfigSist"
        Me.ConfigSist.Size = New System.Drawing.Size(110, 23)
        Me.ConfigSist.TabIndex = 38
        Me.ConfigSist.Text = "Configurar Sistema"
        Me.ConfigSist.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(221, 11)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(94, 13)
        Me.Label6.TabIndex = 37
        Me.Label6.Text = "Modo de Conexão"
        '
        'CmbMetodo
        '
        Me.CmbMetodo.FormattingEnabled = True
        Me.CmbMetodo.Items.AddRange(New Object() {"Usuario/Senha", "Autenticação do Windows"})
        Me.CmbMetodo.Location = New System.Drawing.Point(224, 27)
        Me.CmbMetodo.Name = "CmbMetodo"
        Me.CmbMetodo.Size = New System.Drawing.Size(133, 21)
        Me.CmbMetodo.TabIndex = 36
        '
        'TxtConfirmar
        '
        Me.TxtConfirmar.Location = New System.Drawing.Point(257, 76)
        Me.TxtConfirmar.Name = "TxtConfirmar"
        Me.TxtConfirmar.Size = New System.Drawing.Size(100, 20)
        Me.TxtConfirmar.TabIndex = 35
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(257, 60)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(85, 13)
        Me.Label5.TabIndex = 34
        Me.Label5.Text = "Confirmar Senha"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(148, 60)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 33
        Me.Label4.Text = "Senha"
        '
        'TxtSenha
        '
        Me.TxtSenha.Location = New System.Drawing.Point(151, 76)
        Me.TxtSenha.Name = "TxtSenha"
        Me.TxtSenha.Size = New System.Drawing.Size(100, 20)
        Me.TxtSenha.TabIndex = 32
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(9, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 13)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "Usuario"
        '
        'TxtUsuario
        '
        Me.TxtUsuario.Location = New System.Drawing.Point(12, 76)
        Me.TxtUsuario.Name = "TxtUsuario"
        Me.TxtUsuario.Size = New System.Drawing.Size(133, 20)
        Me.TxtUsuario.TabIndex = 30
        '
        'TxtBanco
        '
        Me.TxtBanco.Location = New System.Drawing.Point(118, 27)
        Me.TxtBanco.Name = "TxtBanco"
        Me.TxtBanco.Size = New System.Drawing.Size(100, 20)
        Me.TxtBanco.TabIndex = 29
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(115, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 28
        Me.Label2.Text = "Banco"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(9, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 13)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Servidor"
        '
        'txtCaminho
        '
        Me.txtCaminho.Location = New System.Drawing.Point(12, 27)
        Me.txtCaminho.Name = "txtCaminho"
        Me.txtCaminho.Size = New System.Drawing.Size(100, 20)
        Me.txtCaminho.TabIndex = 26
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(12, 99)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(58, 13)
        Me.Label9.TabIndex = 40
        Me.Label9.Text = "Impressora"
        '
        'TxtImprimir
        '
        Me.TxtImprimir.Location = New System.Drawing.Point(12, 115)
        Me.TxtImprimir.Name = "TxtImprimir"
        Me.TxtImprimir.Size = New System.Drawing.Size(144, 20)
        Me.TxtImprimir.TabIndex = 39
        '
        'CmdGravar
        '
        Me.CmdGravar.Location = New System.Drawing.Point(131, 156)
        Me.CmdGravar.Name = "CmdGravar"
        Me.CmdGravar.Size = New System.Drawing.Size(75, 23)
        Me.CmdGravar.TabIndex = 41
        Me.CmdGravar.Text = "Gravar"
        Me.CmdGravar.UseVisualStyleBackColor = True
        '
        'CmdCancelar
        '
        Me.CmdCancelar.Location = New System.Drawing.Point(224, 156)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(75, 23)
        Me.CmdCancelar.TabIndex = 42
        Me.CmdCancelar.Text = "Cancelar"
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'Frm_Conf
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gray
        Me.ClientSize = New System.Drawing.Size(383, 218)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.CmdGravar)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.TxtImprimir)
        Me.Controls.Add(Me.ConfigSist)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.CmbMetodo)
        Me.Controls.Add(Me.TxtConfirmar)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.TxtSenha)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TxtUsuario)
        Me.Controls.Add(Me.TxtBanco)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCaminho)
        Me.Name = "Frm_Conf"
        Me.Text = "Configuração"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ConfigSist As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents CmbMetodo As ComboBox
    Friend WithEvents TxtConfirmar As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtSenha As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtUsuario As TextBox
    Friend WithEvents TxtBanco As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCaminho As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TxtImprimir As TextBox
    Friend WithEvents CmdGravar As Button
    Friend WithEvents CmdCancelar As Button
End Class
