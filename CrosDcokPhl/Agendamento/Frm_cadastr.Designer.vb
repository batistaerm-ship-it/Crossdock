<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_cadastr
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
        Me.DtgAgenda = New System.Windows.Forms.DataGridView()
        Me.CmdExcluir = New System.Windows.Forms.Button()
        Me.Cmd_cancel = New System.Windows.Forms.Button()
        Me.col_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Moto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_volume = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_veiculo = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.col_ativi = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Col_cliente = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.col_agenda = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_previsao = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_doca = New System.Windows.Forms.DataGridViewComboBoxColumn()
        CType(Me.DtgAgenda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DtgAgenda
        '
        Me.DtgAgenda.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DtgAgenda.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DtgAgenda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DtgAgenda.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_id, Me.Col_Moto, Me.Col_volume, Me.Col_veiculo, Me.col_ativi, Me.Col_cliente, Me.col_agenda, Me.Col_previsao, Me.col_doca})
        Me.DtgAgenda.Location = New System.Drawing.Point(12, 12)
        Me.DtgAgenda.Name = "DtgAgenda"
        Me.DtgAgenda.Size = New System.Drawing.Size(911, 233)
        Me.DtgAgenda.TabIndex = 0
        '
        'CmdExcluir
        '
        Me.CmdExcluir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdExcluir.FlatAppearance.BorderSize = 0
        Me.CmdExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdExcluir.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.CmdExcluir.Image = Global.CrosDcokPhl.My.Resources.Resources.Apagar
        Me.CmdExcluir.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdExcluir.Location = New System.Drawing.Point(299, 256)
        Me.CmdExcluir.Name = "CmdExcluir"
        Me.CmdExcluir.Size = New System.Drawing.Size(122, 46)
        Me.CmdExcluir.TabIndex = 24
        Me.CmdExcluir.Text = "Excluir"
        Me.CmdExcluir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdExcluir.UseVisualStyleBackColor = True
        '
        'Cmd_cancel
        '
        Me.Cmd_cancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cmd_cancel.FlatAppearance.BorderSize = 0
        Me.Cmd_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Cmd_cancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Cmd_cancel.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.Cmd_cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Cmd_cancel.Location = New System.Drawing.Point(497, 256)
        Me.Cmd_cancel.Name = "Cmd_cancel"
        Me.Cmd_cancel.Size = New System.Drawing.Size(122, 46)
        Me.Cmd_cancel.TabIndex = 23
        Me.Cmd_cancel.Text = "Cancelar"
        Me.Cmd_cancel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Cmd_cancel.UseVisualStyleBackColor = True
        '
        'col_id
        '
        Me.col_id.FillWeight = 15.0!
        Me.col_id.HeaderText = "ID"
        Me.col_id.Name = "col_id"
        '
        'Col_Moto
        '
        Me.Col_Moto.FillWeight = 50.0!
        Me.Col_Moto.HeaderText = "Motorista"
        Me.Col_Moto.Name = "Col_Moto"
        '
        'Col_volume
        '
        Me.Col_volume.FillWeight = 50.0!
        Me.Col_volume.HeaderText = "Volume"
        Me.Col_volume.Name = "Col_volume"
        '
        'Col_veiculo
        '
        Me.Col_veiculo.FillWeight = 50.0!
        Me.Col_veiculo.HeaderText = "Veiculo"
        Me.Col_veiculo.Items.AddRange(New Object() {"fiorino", "vuc", "truck", "carreta"})
        Me.Col_veiculo.Name = "Col_veiculo"
        '
        'col_ativi
        '
        Me.col_ativi.FillWeight = 50.0!
        Me.col_ativi.HeaderText = "Atividade"
        Me.col_ativi.Items.AddRange(New Object() {"Carga", "Descarga"})
        Me.col_ativi.Name = "col_ativi"
        '
        'Col_cliente
        '
        Me.Col_cliente.FillWeight = 50.0!
        Me.Col_cliente.HeaderText = "Cliente"
        Me.Col_cliente.Name = "Col_cliente"
        '
        'col_agenda
        '
        Me.col_agenda.HeaderText = "Agenda"
        Me.col_agenda.Name = "col_agenda"
        Me.col_agenda.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.col_agenda.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'Col_previsao
        '
        Me.Col_previsao.HeaderText = "Previsão"
        Me.Col_previsao.Name = "Col_previsao"
        Me.Col_previsao.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Col_previsao.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'col_doca
        '
        Me.col_doca.FillWeight = 50.0!
        Me.col_doca.HeaderText = "Doca"
        Me.col_doca.Items.AddRange(New Object() {"D-49", "D-50", "D-51", "D-52", "D-53", "D-54", "D-55", "D-56", "D-57", "D-58", "D-59", "D-60"})
        Me.col_doca.Name = "col_doca"
        Me.col_doca.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.col_doca.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Frm_cadastr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(935, 314)
        Me.Controls.Add(Me.CmdExcluir)
        Me.Controls.Add(Me.Cmd_cancel)
        Me.Controls.Add(Me.DtgAgenda)
        Me.Name = "Frm_cadastr"
        Me.Text = "Cadastro de Agendamento"
        CType(Me.DtgAgenda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DtgAgenda As DataGridView
    Friend WithEvents CmdExcluir As Button
    Friend WithEvents Cmd_cancel As Button
    Friend WithEvents col_id As DataGridViewTextBoxColumn
    Friend WithEvents Col_Moto As DataGridViewTextBoxColumn
    Friend WithEvents Col_volume As DataGridViewTextBoxColumn
    Friend WithEvents Col_veiculo As DataGridViewComboBoxColumn
    Friend WithEvents col_ativi As DataGridViewComboBoxColumn
    Friend WithEvents Col_cliente As DataGridViewComboBoxColumn
    Friend WithEvents col_agenda As DataGridViewTextBoxColumn
    Friend WithEvents Col_previsao As DataGridViewTextBoxColumn
    Friend WithEvents col_doca As DataGridViewComboBoxColumn
End Class
