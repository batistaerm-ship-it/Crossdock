<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Saida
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
        Me.DtgOrdem = New System.Windows.Forms.DataGridView()
        Me.Col_Nota = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Data = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_motorista = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_obs = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_cliente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Qtd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_Ids = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dtpage = New System.Windows.Forms.DateTimePicker()
        Me.txtmoto = New System.Windows.Forms.TextBox()
        Me.txtobs = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LbTotal = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.CmdExcluirG = New System.Windows.Forms.Button()
        Me.CmdExcluir = New System.Windows.Forms.Button()
        Me.CmdPesquisa = New System.Windows.Forms.Button()
        Me.Cmd_cancel = New System.Windows.Forms.Button()
        Me.Cmd_Gerar = New System.Windows.Forms.Button()
        CType(Me.DtgOrdem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DtgOrdem
        '
        Me.DtgOrdem.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DtgOrdem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DtgOrdem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DtgOrdem.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Col_Nota, Me.Col_Data, Me.col_motorista, Me.col_obs, Me.Col_cliente, Me.Col_Qtd, Me.col_Ids, Me.col_id})
        Me.DtgOrdem.Enabled = False
        Me.DtgOrdem.GridColor = System.Drawing.Color.DarkGray
        Me.DtgOrdem.Location = New System.Drawing.Point(12, 100)
        Me.DtgOrdem.Name = "DtgOrdem"
        Me.DtgOrdem.Size = New System.Drawing.Size(803, 246)
        Me.DtgOrdem.StandardTab = True
        Me.DtgOrdem.TabIndex = 9
        '
        'Col_Nota
        '
        Me.Col_Nota.HeaderText = "Nota"
        Me.Col_Nota.Name = "Col_Nota"
        '
        'Col_Data
        '
        Me.Col_Data.HeaderText = "Agendamento"
        Me.Col_Data.Name = "Col_Data"
        Me.Col_Data.ReadOnly = True
        '
        'col_motorista
        '
        Me.col_motorista.HeaderText = "Motorista"
        Me.col_motorista.Name = "col_motorista"
        Me.col_motorista.Visible = False
        '
        'col_obs
        '
        Me.col_obs.HeaderText = "Observação"
        Me.col_obs.Name = "col_obs"
        Me.col_obs.Visible = False
        '
        'Col_cliente
        '
        Me.Col_cliente.HeaderText = "Cliente"
        Me.Col_cliente.Name = "Col_cliente"
        Me.Col_cliente.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'Col_Qtd
        '
        Me.Col_Qtd.HeaderText = "Quantidade"
        Me.Col_Qtd.Name = "Col_Qtd"
        Me.Col_Qtd.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'col_Ids
        '
        Me.col_Ids.HeaderText = "Ids"
        Me.col_Ids.Name = "col_Ids"
        Me.col_Ids.Visible = False
        '
        'col_id
        '
        Me.col_id.HeaderText = "id"
        Me.col_id.Name = "col_id"
        Me.col_id.Visible = False
        '
        'dtpage
        '
        Me.dtpage.CustomFormat = "dd/MM/yy HH:mm"
        Me.dtpage.Enabled = False
        Me.dtpage.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpage.Location = New System.Drawing.Point(19, 27)
        Me.dtpage.Name = "dtpage"
        Me.dtpage.Size = New System.Drawing.Size(114, 20)
        Me.dtpage.TabIndex = 10
        '
        'txtmoto
        '
        Me.txtmoto.Enabled = False
        Me.txtmoto.Location = New System.Drawing.Point(16, 74)
        Me.txtmoto.Name = "txtmoto"
        Me.txtmoto.Size = New System.Drawing.Size(100, 20)
        Me.txtmoto.TabIndex = 11
        '
        'txtobs
        '
        Me.txtobs.Enabled = False
        Me.txtobs.Location = New System.Drawing.Point(210, 24)
        Me.txtobs.Multiline = True
        Me.txtobs.Name = "txtobs"
        Me.txtobs.Size = New System.Drawing.Size(199, 70)
        Me.txtobs.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(13, 58)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 16)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Motorista"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(207, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 16)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Obs.."
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label3.Location = New System.Drawing.Point(16, 8)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(103, 16)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Agendamento"
        '
        'LbTotal
        '
        Me.LbTotal.AutoSize = True
        Me.LbTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbTotal.Location = New System.Drawing.Point(491, 69)
        Me.LbTotal.Name = "LbTotal"
        Me.LbTotal.Size = New System.Drawing.Size(29, 24)
        Me.LbTotal.TabIndex = 21
        Me.LbTotal.Text = "Cl"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label6.Location = New System.Drawing.Point(430, 69)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(43, 16)
        Me.Label6.TabIndex = 20
        Me.Label6.Text = "Total"
        '
        'CmdExcluirG
        '
        Me.CmdExcluirG.BackgroundImage = Global.CrosDcokPhl.My.Resources.Resources.excluir
        Me.CmdExcluirG.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.CmdExcluirG.Enabled = False
        Me.CmdExcluirG.FlatAppearance.BorderSize = 0
        Me.CmdExcluirG.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdExcluirG.Location = New System.Drawing.Point(785, 69)
        Me.CmdExcluirG.Name = "CmdExcluirG"
        Me.CmdExcluirG.Size = New System.Drawing.Size(31, 28)
        Me.CmdExcluirG.TabIndex = 23
        Me.CmdExcluirG.UseVisualStyleBackColor = True
        '
        'CmdExcluir
        '
        Me.CmdExcluir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdExcluir.Enabled = False
        Me.CmdExcluir.FlatAppearance.BorderSize = 0
        Me.CmdExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdExcluir.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.CmdExcluir.Image = Global.CrosDcokPhl.My.Resources.Resources.Apagar
        Me.CmdExcluir.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdExcluir.Location = New System.Drawing.Point(495, 352)
        Me.CmdExcluir.Name = "CmdExcluir"
        Me.CmdExcluir.Size = New System.Drawing.Size(122, 46)
        Me.CmdExcluir.TabIndex = 22
        Me.CmdExcluir.Text = "Excluir"
        Me.CmdExcluir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdExcluir.UseVisualStyleBackColor = True
        '
        'CmdPesquisa
        '
        Me.CmdPesquisa.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CmdPesquisa.FlatAppearance.BorderSize = 0
        Me.CmdPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdPesquisa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.CmdPesquisa.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.CmdPesquisa.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdPesquisa.Location = New System.Drawing.Point(238, 352)
        Me.CmdPesquisa.Name = "CmdPesquisa"
        Me.CmdPesquisa.Size = New System.Drawing.Size(122, 46)
        Me.CmdPesquisa.TabIndex = 16
        Me.CmdPesquisa.Text = "Pesquisar"
        Me.CmdPesquisa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdPesquisa.UseVisualStyleBackColor = True
        '
        'Cmd_cancel
        '
        Me.Cmd_cancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cmd_cancel.FlatAppearance.BorderSize = 0
        Me.Cmd_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Cmd_cancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Cmd_cancel.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.Cmd_cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cmd_cancel.Location = New System.Drawing.Point(693, 352)
        Me.Cmd_cancel.Name = "Cmd_cancel"
        Me.Cmd_cancel.Size = New System.Drawing.Size(122, 46)
        Me.Cmd_cancel.TabIndex = 8
        Me.Cmd_cancel.Text = "Cancelar"
        Me.Cmd_cancel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_cancel.UseVisualStyleBackColor = True
        '
        'Cmd_Gerar
        '
        Me.Cmd_Gerar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Cmd_Gerar.FlatAppearance.BorderSize = 0
        Me.Cmd_Gerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Cmd_Gerar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Cmd_Gerar.Image = Global.CrosDcokPhl.My.Resources.Resources.Novo
        Me.Cmd_Gerar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cmd_Gerar.Location = New System.Drawing.Point(12, 352)
        Me.Cmd_Gerar.Name = "Cmd_Gerar"
        Me.Cmd_Gerar.Size = New System.Drawing.Size(104, 46)
        Me.Cmd_Gerar.TabIndex = 6
        Me.Cmd_Gerar.Text = "Novo"
        Me.Cmd_Gerar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_Gerar.UseVisualStyleBackColor = True
        '
        'Frm_Saida
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(827, 410)
        Me.Controls.Add(Me.CmdExcluirG)
        Me.Controls.Add(Me.CmdExcluir)
        Me.Controls.Add(Me.LbTotal)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.CmdPesquisa)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtobs)
        Me.Controls.Add(Me.txtmoto)
        Me.Controls.Add(Me.dtpage)
        Me.Controls.Add(Me.DtgOrdem)
        Me.Controls.Add(Me.Cmd_cancel)
        Me.Controls.Add(Me.Cmd_Gerar)
        Me.Name = "Frm_Saida"
        Me.Text = "Gerar Ordem Saida"
        CType(Me.DtgOrdem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Cmd_cancel As Button
    Friend WithEvents Cmd_Gerar As Button
    Friend WithEvents DtgOrdem As DataGridView
    Friend WithEvents dtpage As DateTimePicker
    Friend WithEvents txtmoto As TextBox
    Friend WithEvents txtobs As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents CmdPesquisa As Button
    Friend WithEvents LbTotal As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents CmdExcluir As Button
    Friend WithEvents CmdExcluirG As Button
    Friend WithEvents Col_Nota As DataGridViewTextBoxColumn
    Friend WithEvents Col_Data As DataGridViewTextBoxColumn
    Friend WithEvents col_motorista As DataGridViewTextBoxColumn
    Friend WithEvents col_obs As DataGridViewTextBoxColumn
    Friend WithEvents Col_cliente As DataGridViewTextBoxColumn
    Friend WithEvents Col_Qtd As DataGridViewTextBoxColumn
    Friend WithEvents col_Ids As DataGridViewTextBoxColumn
    Friend WithEvents col_id As DataGridViewTextBoxColumn
End Class
