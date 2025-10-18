<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Cad_Cliente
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
        Me.EpValida = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.TxtCompl = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.TxtTelefone = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TxtInscMunicipal = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.TxtInscEstadual = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TxtCnpj = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.CmbUf = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TxtNumero = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TxtCidade = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtCep = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TxtBairro = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtEnd = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtFantasia = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtRazao = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.CmdExcluir = New System.Windows.Forms.Button()
        Me.CmdPesquisa = New System.Windows.Forms.Button()
        Me.CmdNovo = New System.Windows.Forms.Button()
        CType(Me.EpValida, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EpValida
        '
        Me.EpValida.ContainerControl = Me
        '
        'TxtCompl
        '
        Me.TxtCompl.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtCompl.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtCompl.Enabled = False
        Me.TxtCompl.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtCompl.Location = New System.Drawing.Point(9, 154)
        Me.TxtCompl.Name = "TxtCompl"
        Me.TxtCompl.Size = New System.Drawing.Size(130, 19)
        Me.TxtCompl.TabIndex = 210
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(6, 129)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(123, 18)
        Me.Label14.TabIndex = 226
        Me.Label14.Text = "Complemento:"
        '
        'TxtTelefone
        '
        Me.TxtTelefone.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtTelefone.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtTelefone.Enabled = False
        Me.TxtTelefone.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtTelefone.Location = New System.Drawing.Point(11, 208)
        Me.TxtTelefone.Name = "TxtTelefone"
        Me.TxtTelefone.Size = New System.Drawing.Size(120, 19)
        Me.TxtTelefone.TabIndex = 216
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.White
        Me.Label12.Location = New System.Drawing.Point(8, 183)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(82, 18)
        Me.Label12.TabIndex = 225
        Me.Label12.Text = "Telefone:"
        '
        'TxtInscMunicipal
        '
        Me.TxtInscMunicipal.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtInscMunicipal.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtInscMunicipal.Enabled = False
        Me.TxtInscMunicipal.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtInscMunicipal.Location = New System.Drawing.Point(11, 266)
        Me.TxtInscMunicipal.Name = "TxtInscMunicipal"
        Me.TxtInscMunicipal.Size = New System.Drawing.Size(148, 19)
        Me.TxtInscMunicipal.TabIndex = 219
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(7, 241)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(158, 18)
        Me.Label11.TabIndex = 224
        Me.Label11.Text = "Incrição Municipal:"
        '
        'TxtInscEstadual
        '
        Me.TxtInscEstadual.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtInscEstadual.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtInscEstadual.Enabled = False
        Me.TxtInscEstadual.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtInscEstadual.Location = New System.Drawing.Point(294, 208)
        Me.TxtInscEstadual.Name = "TxtInscEstadual"
        Me.TxtInscEstadual.Size = New System.Drawing.Size(148, 19)
        Me.TxtInscEstadual.TabIndex = 223
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(290, 183)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(153, 18)
        Me.Label10.TabIndex = 222
        Me.Label10.Text = "Incrição Estadual:"
        '
        'TxtCnpj
        '
        Me.TxtCnpj.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtCnpj.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtCnpj.Enabled = False
        Me.TxtCnpj.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtCnpj.Location = New System.Drawing.Point(140, 208)
        Me.TxtCnpj.Name = "TxtCnpj"
        Me.TxtCnpj.Size = New System.Drawing.Size(148, 19)
        Me.TxtCnpj.TabIndex = 217
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(136, 183)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(49, 18)
        Me.Label9.TabIndex = 221
        Me.Label9.Text = "Cnpj:"
        '
        'CmbUf
        '
        Me.CmbUf.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.CmbUf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbUf.Enabled = False
        Me.CmbUf.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmbUf.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.CmbUf.FormattingEnabled = True
        Me.CmbUf.Items.AddRange(New Object() {"AC", "AL", "AM", "AP", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO"})
        Me.CmbUf.Location = New System.Drawing.Point(439, 151)
        Me.CmbUf.Name = "CmbUf"
        Me.CmbUf.Size = New System.Drawing.Size(53, 26)
        Me.CmbUf.TabIndex = 215
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(436, 129)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(40, 18)
        Me.Label8.TabIndex = 220
        Me.Label8.Text = "UF.:"
        '
        'TxtNumero
        '
        Me.TxtNumero.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtNumero.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtNumero.Enabled = False
        Me.TxtNumero.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtNumero.Location = New System.Drawing.Point(431, 95)
        Me.TxtNumero.Name = "TxtNumero"
        Me.TxtNumero.Size = New System.Drawing.Size(61, 19)
        Me.TxtNumero.TabIndex = 208
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(428, 70)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(36, 18)
        Me.Label7.TabIndex = 218
        Me.Label7.Text = "Nº.:"
        '
        'TxtCidade
        '
        Me.TxtCidade.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtCidade.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtCidade.Enabled = False
        Me.TxtCidade.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtCidade.Location = New System.Drawing.Point(297, 154)
        Me.TxtCidade.Name = "TxtCidade"
        Me.TxtCidade.Size = New System.Drawing.Size(131, 19)
        Me.TxtCidade.TabIndex = 212
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(294, 129)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 18)
        Me.Label6.TabIndex = 214
        Me.Label6.Text = "Cidade:"
        '
        'TxtCep
        '
        Me.TxtCep.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtCep.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtCep.Enabled = False
        Me.TxtCep.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtCep.Location = New System.Drawing.Point(10, 95)
        Me.TxtCep.Name = "TxtCep"
        Me.TxtCep.Size = New System.Drawing.Size(112, 19)
        Me.TxtCep.TabIndex = 205
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(6, 70)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 18)
        Me.Label5.TabIndex = 213
        Me.Label5.Text = "Cep.:"
        '
        'TxtBairro
        '
        Me.TxtBairro.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtBairro.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtBairro.Enabled = False
        Me.TxtBairro.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtBairro.Location = New System.Drawing.Point(145, 154)
        Me.TxtBairro.Name = "TxtBairro"
        Me.TxtBairro.Size = New System.Drawing.Size(146, 19)
        Me.TxtBairro.TabIndex = 211
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(141, 129)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 18)
        Me.Label4.TabIndex = 209
        Me.Label4.Text = "Bairro:"
        '
        'TxtEnd
        '
        Me.TxtEnd.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtEnd.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtEnd.Enabled = False
        Me.TxtEnd.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtEnd.Location = New System.Drawing.Point(133, 95)
        Me.TxtEnd.Name = "TxtEnd"
        Me.TxtEnd.Size = New System.Drawing.Size(284, 19)
        Me.TxtEnd.TabIndex = 207
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(129, 70)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(91, 18)
        Me.Label3.TabIndex = 206
        Me.Label3.Text = "Endereço:"
        '
        'TxtFantasia
        '
        Me.TxtFantasia.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtFantasia.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtFantasia.Enabled = False
        Me.TxtFantasia.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtFantasia.Location = New System.Drawing.Point(259, 35)
        Me.TxtFantasia.Name = "TxtFantasia"
        Me.TxtFantasia.Size = New System.Drawing.Size(233, 19)
        Me.TxtFantasia.TabIndex = 204
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(255, 10)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(132, 18)
        Me.Label2.TabIndex = 203
        Me.Label2.Text = "Nome Fantasia:"
        '
        'TxtRazao
        '
        Me.TxtRazao.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TxtRazao.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TxtRazao.Enabled = False
        Me.TxtRazao.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!)
        Me.TxtRazao.Location = New System.Drawing.Point(10, 35)
        Me.TxtRazao.Name = "TxtRazao"
        Me.TxtRazao.Size = New System.Drawing.Size(222, 19)
        Me.TxtRazao.TabIndex = 202
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(6, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 18)
        Me.Label1.TabIndex = 201
        Me.Label1.Text = "Razão Social:"
        '
        'CmdCancelar
        '
        Me.CmdCancelar.FlatAppearance.BorderSize = 0
        Me.CmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdCancelar.ForeColor = System.Drawing.Color.White
        Me.CmdCancelar.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.CmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdCancelar.Location = New System.Drawing.Point(359, 312)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(128, 49)
        Me.CmdCancelar.TabIndex = 200
        Me.CmdCancelar.Text = "&Cancelar"
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'CmdExcluir
        '
        Me.CmdExcluir.Enabled = False
        Me.CmdExcluir.FlatAppearance.BorderSize = 0
        Me.CmdExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdExcluir.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdExcluir.ForeColor = System.Drawing.Color.White
        Me.CmdExcluir.Image = Global.CrosDcokPhl.My.Resources.Resources.Apagar
        Me.CmdExcluir.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdExcluir.Location = New System.Drawing.Point(247, 312)
        Me.CmdExcluir.Name = "CmdExcluir"
        Me.CmdExcluir.Size = New System.Drawing.Size(103, 49)
        Me.CmdExcluir.TabIndex = 199
        Me.CmdExcluir.Text = "Excluir"
        Me.CmdExcluir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdExcluir.UseVisualStyleBackColor = True
        '
        'CmdPesquisa
        '
        Me.CmdPesquisa.FlatAppearance.BorderSize = 0
        Me.CmdPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdPesquisa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdPesquisa.ForeColor = System.Drawing.Color.White
        Me.CmdPesquisa.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.CmdPesquisa.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdPesquisa.Location = New System.Drawing.Point(123, 312)
        Me.CmdPesquisa.Name = "CmdPesquisa"
        Me.CmdPesquisa.Size = New System.Drawing.Size(112, 49)
        Me.CmdPesquisa.TabIndex = 198
        Me.CmdPesquisa.Text = "Pesquisar"
        Me.CmdPesquisa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdPesquisa.UseVisualStyleBackColor = True
        '
        'CmdNovo
        '
        Me.CmdNovo.FlatAppearance.BorderSize = 0
        Me.CmdNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdNovo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdNovo.ForeColor = System.Drawing.Color.White
        Me.CmdNovo.Image = Global.CrosDcokPhl.My.Resources.Resources.Novo
        Me.CmdNovo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdNovo.Location = New System.Drawing.Point(16, 312)
        Me.CmdNovo.Name = "CmdNovo"
        Me.CmdNovo.Size = New System.Drawing.Size(99, 49)
        Me.CmdNovo.TabIndex = 197
        Me.CmdNovo.Text = "&Novo"
        Me.CmdNovo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdNovo.UseVisualStyleBackColor = True
        '
        'Cad_Cliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SteelBlue
        Me.ClientSize = New System.Drawing.Size(501, 377)
        Me.Controls.Add(Me.TxtCompl)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.TxtTelefone)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.TxtInscMunicipal)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.TxtInscEstadual)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.TxtCnpj)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.CmbUf)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.TxtNumero)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TxtCidade)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.TxtCep)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.TxtBairro)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.TxtEnd)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TxtFantasia)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TxtRazao)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.CmdExcluir)
        Me.Controls.Add(Me.CmdPesquisa)
        Me.Controls.Add(Me.CmdNovo)
        Me.Name = "Cad_Cliente"
        Me.Text = "Cadastro de Cliente"
        CType(Me.EpValida, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CmdCancelar As Button
    Friend WithEvents CmdExcluir As Button
    Friend WithEvents CmdPesquisa As Button
    Friend WithEvents CmdNovo As Button
    Friend WithEvents EpValida As ErrorProvider
    Friend WithEvents TxtCompl As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents TxtTelefone As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents TxtInscMunicipal As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents TxtInscEstadual As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TxtCnpj As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents CmbUf As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TxtNumero As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtCidade As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtCep As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtBairro As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtEnd As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtFantasia As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtRazao As TextBox
    Friend WithEvents Label1 As Label
End Class
