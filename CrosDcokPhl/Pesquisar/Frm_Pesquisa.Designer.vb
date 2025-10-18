<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Pesquisa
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
        Me.DtgPesq = New System.Windows.Forms.DataGridView()
        Me.Col_Id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Nota = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Cliente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Qtd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Situacao = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ColEnd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_norde = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_fin = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Col_Hora = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_HF = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtNota = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Cmb_Cliente = New System.Windows.Forms.ComboBox()
        Me.CmdTransf = New System.Windows.Forms.Button()
        Me.CmdPesquisar = New System.Windows.Forms.Button()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        CType(Me.DtgPesq, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DtgPesq
        '
        Me.DtgPesq.AllowUserToAddRows = False
        Me.DtgPesq.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DtgPesq.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DtgPesq.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DtgPesq.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Col_Id, Me.Col_Nota, Me.Col_Cliente, Me.Col_Qtd, Me.Col_Situacao, Me.ColEnd, Me.Col_norde, Me.Col_fin, Me.Col_Hora, Me.Col_HF})
        Me.DtgPesq.Location = New System.Drawing.Point(0, 54)
        Me.DtgPesq.Name = "DtgPesq"
        Me.DtgPesq.ReadOnly = True
        Me.DtgPesq.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DtgPesq.Size = New System.Drawing.Size(718, 432)
        Me.DtgPesq.TabIndex = 0
        '
        'Col_Id
        '
        Me.Col_Id.HeaderText = "id"
        Me.Col_Id.Name = "Col_Id"
        Me.Col_Id.ReadOnly = True
        Me.Col_Id.Visible = False
        '
        'Col_Nota
        '
        Me.Col_Nota.HeaderText = "Nota Fiscal"
        Me.Col_Nota.Name = "Col_Nota"
        Me.Col_Nota.ReadOnly = True
        '
        'Col_Cliente
        '
        Me.Col_Cliente.HeaderText = "Cliente"
        Me.Col_Cliente.Name = "Col_Cliente"
        Me.Col_Cliente.ReadOnly = True
        '
        'Col_Qtd
        '
        Me.Col_Qtd.HeaderText = "Qtd"
        Me.Col_Qtd.Name = "Col_Qtd"
        Me.Col_Qtd.ReadOnly = True
        '
        'Col_Situacao
        '
        Me.Col_Situacao.HeaderText = "Situacao"
        Me.Col_Situacao.Name = "Col_Situacao"
        Me.Col_Situacao.ReadOnly = True
        '
        'ColEnd
        '
        Me.ColEnd.HeaderText = "Endereço"
        Me.ColEnd.Name = "ColEnd"
        Me.ColEnd.ReadOnly = True
        '
        'Col_norde
        '
        Me.Col_norde.HeaderText = "Numero da Ordem"
        Me.Col_norde.Name = "Col_norde"
        Me.Col_norde.ReadOnly = True
        '
        'Col_fin
        '
        Me.Col_fin.HeaderText = "Finalização"
        Me.Col_fin.Name = "Col_fin"
        Me.Col_fin.ReadOnly = True
        '
        'Col_Hora
        '
        Me.Col_Hora.HeaderText = "Horario de Entrada"
        Me.Col_Hora.Name = "Col_Hora"
        Me.Col_Hora.ReadOnly = True
        '
        'Col_HF
        '
        Me.Col_HF.HeaderText = "Horario Final"
        Me.Col_HF.Name = "Col_HF"
        Me.Col_HF.ReadOnly = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(85, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Numero da Nota"
        '
        'TxtNota
        '
        Me.TxtNota.Location = New System.Drawing.Point(19, 25)
        Me.TxtNota.Name = "TxtNota"
        Me.TxtNota.Size = New System.Drawing.Size(158, 20)
        Me.TxtNota.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(213, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(39, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Cliente"
        '
        'Cmb_Cliente
        '
        Me.Cmb_Cliente.FormattingEnabled = True
        Me.Cmb_Cliente.Location = New System.Drawing.Point(216, 25)
        Me.Cmb_Cliente.Name = "Cmb_Cliente"
        Me.Cmb_Cliente.Size = New System.Drawing.Size(121, 21)
        Me.Cmb_Cliente.TabIndex = 8
        '
        'CmdTransf
        '
        Me.CmdTransf.FlatAppearance.BorderSize = 0
        Me.CmdTransf.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdTransf.Image = Global.CrosDcokPhl.My.Resources.Resources.Finalizar
        Me.CmdTransf.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdTransf.Location = New System.Drawing.Point(390, -1)
        Me.CmdTransf.Name = "CmdTransf"
        Me.CmdTransf.Size = New System.Drawing.Size(122, 46)
        Me.CmdTransf.TabIndex = 9
        Me.CmdTransf.Text = "Transferencia"
        Me.CmdTransf.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdTransf.UseVisualStyleBackColor = True
        '
        'CmdPesquisar
        '
        Me.CmdPesquisar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdPesquisar.FlatAppearance.BorderSize = 0
        Me.CmdPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdPesquisar.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.CmdPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdPesquisar.Location = New System.Drawing.Point(518, -1)
        Me.CmdPesquisar.Name = "CmdPesquisar"
        Me.CmdPesquisar.Size = New System.Drawing.Size(97, 46)
        Me.CmdPesquisar.TabIndex = 2
        Me.CmdPesquisar.Text = "Pesquisar"
        Me.CmdPesquisar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdPesquisar.UseVisualStyleBackColor = True
        '
        'CmdCancelar
        '
        Me.CmdCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdCancelar.FlatAppearance.BorderSize = 0
        Me.CmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdCancelar.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.CmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdCancelar.Location = New System.Drawing.Point(621, 2)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(97, 46)
        Me.CmdCancelar.TabIndex = 1
        Me.CmdCancelar.Text = "Cancelar"
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'Frm_Pesquisa
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(730, 498)
        Me.Controls.Add(Me.CmdTransf)
        Me.Controls.Add(Me.Cmb_Cliente)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TxtNota)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CmdPesquisar)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.DtgPesq)
        Me.Name = "Frm_Pesquisa"
        Me.Text = "Pesquisar Itens no Estoque"
        CType(Me.DtgPesq, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DtgPesq As DataGridView
    Friend WithEvents CmdCancelar As Button
    Friend WithEvents CmdPesquisar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtNota As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Cmb_Cliente As ComboBox
    Friend WithEvents CmdTransf As Button
    Friend WithEvents Col_Id As DataGridViewTextBoxColumn
    Friend WithEvents Col_Nota As DataGridViewTextBoxColumn
    Friend WithEvents Col_Cliente As DataGridViewTextBoxColumn
    Friend WithEvents Col_Qtd As DataGridViewTextBoxColumn
    Friend WithEvents Col_Situacao As DataGridViewTextBoxColumn
    Friend WithEvents ColEnd As DataGridViewTextBoxColumn
    Friend WithEvents Col_norde As DataGridViewTextBoxColumn
    Friend WithEvents Col_fin As DataGridViewCheckBoxColumn
    Friend WithEvents Col_Hora As DataGridViewTextBoxColumn
    Friend WithEvents Col_HF As DataGridViewTextBoxColumn
End Class
