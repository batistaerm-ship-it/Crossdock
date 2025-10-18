<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Mudarsenha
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
        Me.components = New System.ComponentModel.Container()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.CmdAdd = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtsenha = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtconfi = New System.Windows.Forms.TextBox()
        Me.EPSenha = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.EPSenha, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CmdCancelar
        '
        Me.CmdCancelar.FlatAppearance.BorderSize = 0
        Me.CmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdCancelar.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.CmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdCancelar.Location = New System.Drawing.Point(153, 106)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(97, 46)
        Me.CmdCancelar.TabIndex = 36
        Me.CmdCancelar.Text = "Cancelar"
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'CmdAdd
        '
        Me.CmdAdd.FlatAppearance.BorderSize = 0
        Me.CmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdAdd.Image = Global.CrosDcokPhl.My.Resources.Resources.Salvar
        Me.CmdAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdAdd.Location = New System.Drawing.Point(12, 106)
        Me.CmdAdd.Name = "CmdAdd"
        Me.CmdAdd.Size = New System.Drawing.Size(97, 46)
        Me.CmdAdd.TabIndex = 35
        Me.CmdAdd.Text = "Salvar"
        Me.CmdAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdAdd.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(0, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 37
        Me.Label1.Text = "Label1"
        '
        'txtsenha
        '
        Me.txtsenha.Location = New System.Drawing.Point(3, 58)
        Me.txtsenha.Name = "txtsenha"
        Me.txtsenha.Size = New System.Drawing.Size(122, 20)
        Me.txtsenha.TabIndex = 38
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(0, 42)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 39
        Me.Label2.Text = "Senha"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(128, 42)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 13)
        Me.Label3.TabIndex = 41
        Me.Label3.Text = "Confirma"
        '
        'txtconfi
        '
        Me.txtconfi.Location = New System.Drawing.Point(131, 58)
        Me.txtconfi.Name = "txtconfi"
        Me.txtconfi.Size = New System.Drawing.Size(122, 20)
        Me.txtconfi.TabIndex = 40
        '
        'EPSenha
        '
        Me.EPSenha.ContainerControl = Me
        '
        'Frm_Mudarsenha
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(262, 164)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtconfi)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtsenha)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.CmdAdd)
        Me.Name = "Frm_Mudarsenha"
        Me.Text = "Mudar Senha"
        CType(Me.EPSenha, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CmdCancelar As Button
    Friend WithEvents CmdAdd As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtsenha As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtconfi As TextBox
    Friend WithEvents EPSenha As ErrorProvider
End Class
