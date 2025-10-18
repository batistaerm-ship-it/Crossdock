<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Cad_Usuario
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtnome = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtlogin = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtsenha = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtconfi = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.chkxce = New System.Windows.Forms.CheckBox()
        Me.chkece = New System.Windows.Forms.CheckBox()
        Me.chkpce = New System.Windows.Forms.CheckBox()
        Me.chkace = New System.Windows.Forms.CheckBox()
        Me.gbce = New System.Windows.Forms.GroupBox()
        Me.gbcs = New System.Windows.Forms.GroupBox()
        Me.chkxcs = New System.Windows.Forms.CheckBox()
        Me.chkacs = New System.Windows.Forms.CheckBox()
        Me.chkecs = New System.Windows.Forms.CheckBox()
        Me.chkpcs = New System.Windows.Forms.CheckBox()
        Me.gbos = New System.Windows.Forms.GroupBox()
        Me.chkxos = New System.Windows.Forms.CheckBox()
        Me.chkaos = New System.Windows.Forms.CheckBox()
        Me.chkeos = New System.Windows.Forms.CheckBox()
        Me.chkpos = New System.Windows.Forms.CheckBox()
        Me.gbs = New System.Windows.Forms.GroupBox()
        Me.chkxs = New System.Windows.Forms.CheckBox()
        Me.chkas = New System.Windows.Forms.CheckBox()
        Me.chkes = New System.Windows.Forms.CheckBox()
        Me.chkps = New System.Windows.Forms.CheckBox()
        Me.gbc = New System.Windows.Forms.GroupBox()
        Me.chkxc = New System.Windows.Forms.CheckBox()
        Me.chkac = New System.Windows.Forms.CheckBox()
        Me.chkec = New System.Windows.Forms.CheckBox()
        Me.chkpc = New System.Windows.Forms.CheckBox()
        Me.gbp = New System.Windows.Forms.GroupBox()
        Me.chkxp = New System.Windows.Forms.CheckBox()
        Me.chkap = New System.Windows.Forms.CheckBox()
        Me.chkep = New System.Windows.Forms.CheckBox()
        Me.chkpp = New System.Windows.Forms.CheckBox()
        Me.chkrelatorio = New System.Windows.Forms.CheckBox()
        Me.ChkConfig = New System.Windows.Forms.CheckBox()
        Me.EPSenha = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.txtcpf = New System.Windows.Forms.MaskedTextBox()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.CmdExcluir = New System.Windows.Forms.Button()
        Me.CmdPesquisar = New System.Windows.Forms.Button()
        Me.CmdAdd = New System.Windows.Forms.Button()
        Me.gbce.SuspendLayout()
        Me.gbcs.SuspendLayout()
        Me.gbos.SuspendLayout()
        Me.gbs.SuspendLayout()
        Me.gbc.SuspendLayout()
        Me.gbp.SuspendLayout()
        CType(Me.EPSenha, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nome"
        '
        'txtnome
        '
        Me.txtnome.Enabled = False
        Me.txtnome.Location = New System.Drawing.Point(56, 6)
        Me.txtnome.Name = "txtnome"
        Me.txtnome.Size = New System.Drawing.Size(232, 20)
        Me.txtnome.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 45)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Cpf"
        '
        'txtlogin
        '
        Me.txtlogin.Enabled = False
        Me.txtlogin.Location = New System.Drawing.Point(56, 83)
        Me.txtlogin.Name = "txtlogin"
        Me.txtlogin.Size = New System.Drawing.Size(167, 20)
        Me.txtlogin.TabIndex = 3
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(15, 83)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(29, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "login"
        '
        'txtsenha
        '
        Me.txtsenha.Enabled = False
        Me.txtsenha.Location = New System.Drawing.Point(56, 118)
        Me.txtsenha.Name = "txtsenha"
        Me.txtsenha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtsenha.Size = New System.Drawing.Size(113, 20)
        Me.txtsenha.TabIndex = 4
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(15, 118)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(38, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Senha"
        '
        'txtconfi
        '
        Me.txtconfi.Enabled = False
        Me.txtconfi.Location = New System.Drawing.Point(255, 115)
        Me.txtconfi.Name = "txtconfi"
        Me.txtconfi.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtconfi.Size = New System.Drawing.Size(113, 20)
        Me.txtconfi.TabIndex = 5
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(183, 118)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(66, 13)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Conf. Senha"
        '
        'chkxce
        '
        Me.chkxce.AutoSize = True
        Me.chkxce.Enabled = False
        Me.chkxce.Location = New System.Drawing.Point(9, 88)
        Me.chkxce.Name = "chkxce"
        Me.chkxce.Size = New System.Drawing.Size(57, 17)
        Me.chkxce.TabIndex = 22
        Me.chkxce.Text = "Excluir"
        Me.chkxce.UseVisualStyleBackColor = True
        '
        'chkece
        '
        Me.chkece.AutoSize = True
        Me.chkece.Enabled = False
        Me.chkece.Location = New System.Drawing.Point(9, 65)
        Me.chkece.Name = "chkece"
        Me.chkece.Size = New System.Drawing.Size(53, 17)
        Me.chkece.TabIndex = 21
        Me.chkece.Text = "Editar"
        Me.chkece.UseVisualStyleBackColor = True
        '
        'chkpce
        '
        Me.chkpce.AutoSize = True
        Me.chkpce.Enabled = False
        Me.chkpce.Location = New System.Drawing.Point(9, 42)
        Me.chkpce.Name = "chkpce"
        Me.chkpce.Size = New System.Drawing.Size(72, 17)
        Me.chkpce.TabIndex = 20
        Me.chkpce.Text = "Pesquisar"
        Me.chkpce.UseVisualStyleBackColor = True
        '
        'chkace
        '
        Me.chkace.AutoSize = True
        Me.chkace.Enabled = False
        Me.chkace.Location = New System.Drawing.Point(9, 19)
        Me.chkace.Name = "chkace"
        Me.chkace.Size = New System.Drawing.Size(70, 17)
        Me.chkace.TabIndex = 19
        Me.chkace.Text = "Adicionar"
        Me.chkace.UseVisualStyleBackColor = True
        '
        'gbce
        '
        Me.gbce.Controls.Add(Me.chkxce)
        Me.gbce.Controls.Add(Me.chkace)
        Me.gbce.Controls.Add(Me.chkece)
        Me.gbce.Controls.Add(Me.chkpce)
        Me.gbce.Location = New System.Drawing.Point(12, 166)
        Me.gbce.Name = "gbce"
        Me.gbce.Size = New System.Drawing.Size(120, 111)
        Me.gbce.TabIndex = 35
        Me.gbce.TabStop = False
        Me.gbce.Text = "Cadastro entrada"
        '
        'gbcs
        '
        Me.gbcs.Controls.Add(Me.chkxcs)
        Me.gbcs.Controls.Add(Me.chkacs)
        Me.gbcs.Controls.Add(Me.chkecs)
        Me.gbcs.Controls.Add(Me.chkpcs)
        Me.gbcs.Location = New System.Drawing.Point(138, 166)
        Me.gbcs.Name = "gbcs"
        Me.gbcs.Size = New System.Drawing.Size(120, 111)
        Me.gbcs.TabIndex = 36
        Me.gbcs.TabStop = False
        Me.gbcs.Text = "Criar Ord. Separação"
        '
        'chkxcs
        '
        Me.chkxcs.AutoSize = True
        Me.chkxcs.Enabled = False
        Me.chkxcs.Location = New System.Drawing.Point(9, 88)
        Me.chkxcs.Name = "chkxcs"
        Me.chkxcs.Size = New System.Drawing.Size(57, 17)
        Me.chkxcs.TabIndex = 22
        Me.chkxcs.Text = "Excluir"
        Me.chkxcs.UseVisualStyleBackColor = True
        '
        'chkacs
        '
        Me.chkacs.AutoSize = True
        Me.chkacs.Enabled = False
        Me.chkacs.Location = New System.Drawing.Point(9, 19)
        Me.chkacs.Name = "chkacs"
        Me.chkacs.Size = New System.Drawing.Size(70, 17)
        Me.chkacs.TabIndex = 19
        Me.chkacs.Text = "Adicionar"
        Me.chkacs.UseVisualStyleBackColor = True
        '
        'chkecs
        '
        Me.chkecs.AutoSize = True
        Me.chkecs.Enabled = False
        Me.chkecs.Location = New System.Drawing.Point(9, 65)
        Me.chkecs.Name = "chkecs"
        Me.chkecs.Size = New System.Drawing.Size(53, 17)
        Me.chkecs.TabIndex = 21
        Me.chkecs.Text = "Editar"
        Me.chkecs.UseVisualStyleBackColor = True
        '
        'chkpcs
        '
        Me.chkpcs.AutoSize = True
        Me.chkpcs.Enabled = False
        Me.chkpcs.Location = New System.Drawing.Point(9, 42)
        Me.chkpcs.Name = "chkpcs"
        Me.chkpcs.Size = New System.Drawing.Size(72, 17)
        Me.chkpcs.TabIndex = 20
        Me.chkpcs.Text = "Pesquisar"
        Me.chkpcs.UseVisualStyleBackColor = True
        '
        'gbos
        '
        Me.gbos.Controls.Add(Me.chkxos)
        Me.gbos.Controls.Add(Me.chkaos)
        Me.gbos.Controls.Add(Me.chkeos)
        Me.gbos.Controls.Add(Me.chkpos)
        Me.gbos.Location = New System.Drawing.Point(264, 166)
        Me.gbos.Name = "gbos"
        Me.gbos.Size = New System.Drawing.Size(120, 111)
        Me.gbos.TabIndex = 36
        Me.gbos.TabStop = False
        Me.gbos.Text = "Ordens Separação"
        '
        'chkxos
        '
        Me.chkxos.AutoSize = True
        Me.chkxos.Enabled = False
        Me.chkxos.Location = New System.Drawing.Point(9, 88)
        Me.chkxos.Name = "chkxos"
        Me.chkxos.Size = New System.Drawing.Size(57, 17)
        Me.chkxos.TabIndex = 22
        Me.chkxos.Text = "Excluir"
        Me.chkxos.UseVisualStyleBackColor = True
        '
        'chkaos
        '
        Me.chkaos.AutoSize = True
        Me.chkaos.Enabled = False
        Me.chkaos.Location = New System.Drawing.Point(9, 19)
        Me.chkaos.Name = "chkaos"
        Me.chkaos.Size = New System.Drawing.Size(70, 17)
        Me.chkaos.TabIndex = 19
        Me.chkaos.Text = "Adicionar"
        Me.chkaos.UseVisualStyleBackColor = True
        '
        'chkeos
        '
        Me.chkeos.AutoSize = True
        Me.chkeos.Enabled = False
        Me.chkeos.Location = New System.Drawing.Point(9, 65)
        Me.chkeos.Name = "chkeos"
        Me.chkeos.Size = New System.Drawing.Size(75, 17)
        Me.chkeos.TabIndex = 21
        Me.chkeos.Text = "Separador"
        Me.chkeos.UseVisualStyleBackColor = True
        '
        'chkpos
        '
        Me.chkpos.AutoSize = True
        Me.chkpos.Enabled = False
        Me.chkpos.Location = New System.Drawing.Point(9, 42)
        Me.chkpos.Name = "chkpos"
        Me.chkpos.Size = New System.Drawing.Size(72, 17)
        Me.chkpos.TabIndex = 20
        Me.chkpos.Text = "Pesquisar"
        Me.chkpos.UseVisualStyleBackColor = True
        '
        'gbs
        '
        Me.gbs.Controls.Add(Me.chkxs)
        Me.gbs.Controls.Add(Me.chkas)
        Me.gbs.Controls.Add(Me.chkes)
        Me.gbs.Controls.Add(Me.chkps)
        Me.gbs.Location = New System.Drawing.Point(264, 283)
        Me.gbs.Name = "gbs"
        Me.gbs.Size = New System.Drawing.Size(120, 111)
        Me.gbs.TabIndex = 37
        Me.gbs.TabStop = False
        Me.gbs.Text = "Senha"
        '
        'chkxs
        '
        Me.chkxs.AutoSize = True
        Me.chkxs.Enabled = False
        Me.chkxs.Location = New System.Drawing.Point(9, 88)
        Me.chkxs.Name = "chkxs"
        Me.chkxs.Size = New System.Drawing.Size(57, 17)
        Me.chkxs.TabIndex = 22
        Me.chkxs.Text = "Excluir"
        Me.chkxs.UseVisualStyleBackColor = True
        '
        'chkas
        '
        Me.chkas.AutoSize = True
        Me.chkas.Enabled = False
        Me.chkas.Location = New System.Drawing.Point(9, 19)
        Me.chkas.Name = "chkas"
        Me.chkas.Size = New System.Drawing.Size(70, 17)
        Me.chkas.TabIndex = 19
        Me.chkas.Text = "Adicionar"
        Me.chkas.UseVisualStyleBackColor = True
        '
        'chkes
        '
        Me.chkes.AutoSize = True
        Me.chkes.Enabled = False
        Me.chkes.Location = New System.Drawing.Point(9, 65)
        Me.chkes.Name = "chkes"
        Me.chkes.Size = New System.Drawing.Size(53, 17)
        Me.chkes.TabIndex = 21
        Me.chkes.Text = "Editar"
        Me.chkes.UseVisualStyleBackColor = True
        '
        'chkps
        '
        Me.chkps.AutoSize = True
        Me.chkps.Enabled = False
        Me.chkps.Location = New System.Drawing.Point(9, 42)
        Me.chkps.Name = "chkps"
        Me.chkps.Size = New System.Drawing.Size(72, 17)
        Me.chkps.TabIndex = 20
        Me.chkps.Text = "Pesquisar"
        Me.chkps.UseVisualStyleBackColor = True
        '
        'gbc
        '
        Me.gbc.Controls.Add(Me.chkxc)
        Me.gbc.Controls.Add(Me.chkac)
        Me.gbc.Controls.Add(Me.chkec)
        Me.gbc.Controls.Add(Me.chkpc)
        Me.gbc.Location = New System.Drawing.Point(12, 283)
        Me.gbc.Name = "gbc"
        Me.gbc.Size = New System.Drawing.Size(120, 111)
        Me.gbc.TabIndex = 38
        Me.gbc.TabStop = False
        Me.gbc.Text = "Cliente"
        '
        'chkxc
        '
        Me.chkxc.AutoSize = True
        Me.chkxc.Enabled = False
        Me.chkxc.Location = New System.Drawing.Point(9, 88)
        Me.chkxc.Name = "chkxc"
        Me.chkxc.Size = New System.Drawing.Size(57, 17)
        Me.chkxc.TabIndex = 22
        Me.chkxc.Text = "Excluir"
        Me.chkxc.UseVisualStyleBackColor = True
        '
        'chkac
        '
        Me.chkac.AutoSize = True
        Me.chkac.Enabled = False
        Me.chkac.Location = New System.Drawing.Point(9, 19)
        Me.chkac.Name = "chkac"
        Me.chkac.Size = New System.Drawing.Size(70, 17)
        Me.chkac.TabIndex = 19
        Me.chkac.Text = "Adicionar"
        Me.chkac.UseVisualStyleBackColor = True
        '
        'chkec
        '
        Me.chkec.AutoSize = True
        Me.chkec.Enabled = False
        Me.chkec.Location = New System.Drawing.Point(9, 65)
        Me.chkec.Name = "chkec"
        Me.chkec.Size = New System.Drawing.Size(53, 17)
        Me.chkec.TabIndex = 21
        Me.chkec.Text = "Editar"
        Me.chkec.UseVisualStyleBackColor = True
        '
        'chkpc
        '
        Me.chkpc.AutoSize = True
        Me.chkpc.Enabled = False
        Me.chkpc.Location = New System.Drawing.Point(9, 42)
        Me.chkpc.Name = "chkpc"
        Me.chkpc.Size = New System.Drawing.Size(72, 17)
        Me.chkpc.TabIndex = 20
        Me.chkpc.Text = "Pesquisar"
        Me.chkpc.UseVisualStyleBackColor = True
        '
        'gbp
        '
        Me.gbp.Controls.Add(Me.chkxp)
        Me.gbp.Controls.Add(Me.chkap)
        Me.gbp.Controls.Add(Me.chkep)
        Me.gbp.Controls.Add(Me.chkpp)
        Me.gbp.Location = New System.Drawing.Point(138, 283)
        Me.gbp.Name = "gbp"
        Me.gbp.Size = New System.Drawing.Size(120, 111)
        Me.gbp.TabIndex = 39
        Me.gbp.TabStop = False
        Me.gbp.Text = "Pesquisa"
        '
        'chkxp
        '
        Me.chkxp.AutoSize = True
        Me.chkxp.Enabled = False
        Me.chkxp.Location = New System.Drawing.Point(9, 88)
        Me.chkxp.Name = "chkxp"
        Me.chkxp.Size = New System.Drawing.Size(57, 17)
        Me.chkxp.TabIndex = 22
        Me.chkxp.Text = "Excluir"
        Me.chkxp.UseVisualStyleBackColor = True
        '
        'chkap
        '
        Me.chkap.AutoSize = True
        Me.chkap.Enabled = False
        Me.chkap.Location = New System.Drawing.Point(9, 19)
        Me.chkap.Name = "chkap"
        Me.chkap.Size = New System.Drawing.Size(70, 17)
        Me.chkap.TabIndex = 19
        Me.chkap.Text = "Adicionar"
        Me.chkap.UseVisualStyleBackColor = True
        '
        'chkep
        '
        Me.chkep.AutoSize = True
        Me.chkep.Enabled = False
        Me.chkep.Location = New System.Drawing.Point(9, 65)
        Me.chkep.Name = "chkep"
        Me.chkep.Size = New System.Drawing.Size(86, 17)
        Me.chkep.TabIndex = 21
        Me.chkep.Text = "Tranferencia"
        Me.chkep.UseVisualStyleBackColor = True
        '
        'chkpp
        '
        Me.chkpp.AutoSize = True
        Me.chkpp.Enabled = False
        Me.chkpp.Location = New System.Drawing.Point(9, 42)
        Me.chkpp.Name = "chkpp"
        Me.chkpp.Size = New System.Drawing.Size(72, 17)
        Me.chkpp.TabIndex = 20
        Me.chkpp.Text = "Pesquisar"
        Me.chkpp.UseVisualStyleBackColor = True
        '
        'chkrelatorio
        '
        Me.chkrelatorio.AutoSize = True
        Me.chkrelatorio.Enabled = False
        Me.chkrelatorio.Location = New System.Drawing.Point(390, 185)
        Me.chkrelatorio.Name = "chkrelatorio"
        Me.chkrelatorio.Size = New System.Drawing.Size(112, 17)
        Me.chkrelatorio.TabIndex = 23
        Me.chkrelatorio.Text = "Relatorio Auditoria"
        Me.chkrelatorio.UseVisualStyleBackColor = True
        '
        'ChkConfig
        '
        Me.ChkConfig.AutoSize = True
        Me.ChkConfig.Enabled = False
        Me.ChkConfig.Location = New System.Drawing.Point(390, 208)
        Me.ChkConfig.Name = "ChkConfig"
        Me.ChkConfig.Size = New System.Drawing.Size(94, 17)
        Me.ChkConfig.TabIndex = 40
        Me.ChkConfig.Text = "Configurações"
        Me.ChkConfig.UseVisualStyleBackColor = True
        '
        'EPSenha
        '
        Me.EPSenha.ContainerControl = Me
        '
        'txtcpf
        '
        Me.txtcpf.Enabled = False
        Me.txtcpf.Location = New System.Drawing.Point(56, 45)
        Me.txtcpf.Mask = "000.000.000-00"
        Me.txtcpf.Name = "txtcpf"
        Me.txtcpf.Size = New System.Drawing.Size(144, 20)
        Me.txtcpf.TabIndex = 2
        '
        'CmdCancelar
        '
        Me.CmdCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdCancelar.FlatAppearance.BorderSize = 0
        Me.CmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdCancelar.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.CmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdCancelar.Location = New System.Drawing.Point(321, 400)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(97, 46)
        Me.CmdCancelar.TabIndex = 34
        Me.CmdCancelar.Text = "Cancelar"
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'CmdExcluir
        '
        Me.CmdExcluir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdExcluir.FlatAppearance.BorderSize = 0
        Me.CmdExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdExcluir.Image = Global.CrosDcokPhl.My.Resources.Resources.Apagar
        Me.CmdExcluir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdExcluir.Location = New System.Drawing.Point(218, 400)
        Me.CmdExcluir.Name = "CmdExcluir"
        Me.CmdExcluir.Size = New System.Drawing.Size(97, 46)
        Me.CmdExcluir.TabIndex = 33
        Me.CmdExcluir.Text = "Excluir"
        Me.CmdExcluir.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdExcluir.UseVisualStyleBackColor = True
        '
        'CmdPesquisar
        '
        Me.CmdPesquisar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CmdPesquisar.FlatAppearance.BorderSize = 0
        Me.CmdPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdPesquisar.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.CmdPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdPesquisar.Location = New System.Drawing.Point(115, 400)
        Me.CmdPesquisar.Name = "CmdPesquisar"
        Me.CmdPesquisar.Size = New System.Drawing.Size(97, 46)
        Me.CmdPesquisar.TabIndex = 32
        Me.CmdPesquisar.Text = "Pesquisar"
        Me.CmdPesquisar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdPesquisar.UseVisualStyleBackColor = True
        '
        'CmdAdd
        '
        Me.CmdAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CmdAdd.FlatAppearance.BorderSize = 0
        Me.CmdAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdAdd.Image = Global.CrosDcokPhl.My.Resources.Resources.Novo
        Me.CmdAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdAdd.Location = New System.Drawing.Point(12, 400)
        Me.CmdAdd.Name = "CmdAdd"
        Me.CmdAdd.Size = New System.Drawing.Size(97, 46)
        Me.CmdAdd.TabIndex = 31
        Me.CmdAdd.Text = "Novo"
        Me.CmdAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdAdd.UseVisualStyleBackColor = True
        '
        'Cad_Usuario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(500, 498)
        Me.Controls.Add(Me.txtcpf)
        Me.Controls.Add(Me.ChkConfig)
        Me.Controls.Add(Me.chkrelatorio)
        Me.Controls.Add(Me.gbp)
        Me.Controls.Add(Me.gbc)
        Me.Controls.Add(Me.gbs)
        Me.Controls.Add(Me.gbos)
        Me.Controls.Add(Me.gbcs)
        Me.Controls.Add(Me.gbce)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.CmdExcluir)
        Me.Controls.Add(Me.CmdPesquisar)
        Me.Controls.Add(Me.CmdAdd)
        Me.Controls.Add(Me.txtconfi)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtsenha)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtlogin)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtnome)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Cad_Usuario"
        Me.Text = "Cadastro de Usuario"
        Me.gbce.ResumeLayout(False)
        Me.gbce.PerformLayout()
        Me.gbcs.ResumeLayout(False)
        Me.gbcs.PerformLayout()
        Me.gbos.ResumeLayout(False)
        Me.gbos.PerformLayout()
        Me.gbs.ResumeLayout(False)
        Me.gbs.PerformLayout()
        Me.gbc.ResumeLayout(False)
        Me.gbc.PerformLayout()
        Me.gbp.ResumeLayout(False)
        Me.gbp.PerformLayout()
        CType(Me.EPSenha, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtnome As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtlogin As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtsenha As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtconfi As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents chkxce As CheckBox
    Friend WithEvents chkece As CheckBox
    Friend WithEvents chkpce As CheckBox
    Friend WithEvents chkace As CheckBox
    Friend WithEvents CmdAdd As Button
    Friend WithEvents CmdPesquisar As Button
    Friend WithEvents CmdExcluir As Button
    Friend WithEvents CmdCancelar As Button
    Friend WithEvents gbce As GroupBox
    Friend WithEvents gbcs As GroupBox
    Friend WithEvents chkxcs As CheckBox
    Friend WithEvents chkacs As CheckBox
    Friend WithEvents chkecs As CheckBox
    Friend WithEvents chkpcs As CheckBox
    Friend WithEvents gbos As GroupBox
    Friend WithEvents chkxos As CheckBox
    Friend WithEvents chkaos As CheckBox
    Friend WithEvents chkeos As CheckBox
    Friend WithEvents chkpos As CheckBox
    Friend WithEvents gbs As GroupBox
    Friend WithEvents chkxs As CheckBox
    Friend WithEvents chkas As CheckBox
    Friend WithEvents chkes As CheckBox
    Friend WithEvents chkps As CheckBox
    Friend WithEvents gbc As GroupBox
    Friend WithEvents chkxc As CheckBox
    Friend WithEvents chkac As CheckBox
    Friend WithEvents chkec As CheckBox
    Friend WithEvents chkpc As CheckBox
    Friend WithEvents gbp As GroupBox
    Friend WithEvents chkxp As CheckBox
    Friend WithEvents chkap As CheckBox
    Friend WithEvents chkep As CheckBox
    Friend WithEvents chkpp As CheckBox
    Friend WithEvents chkrelatorio As CheckBox
    Friend WithEvents ChkConfig As CheckBox
    Friend WithEvents EPSenha As ErrorProvider
    Friend WithEvents txtcpf As MaskedTextBox
End Class
