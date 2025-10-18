<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_ItnsSainda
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
        Me.LBEnd = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DtgInfo = New System.Windows.Forms.DataGridView()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.CmdNovo = New System.Windows.Forms.Button()
        Me.Col_End = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Qtd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_finaliza = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.Col_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DtgInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LBEnd
        '
        Me.LBEnd.FormattingEnabled = True
        Me.LBEnd.Location = New System.Drawing.Point(12, 25)
        Me.LBEnd.Name = "LBEnd"
        Me.LBEnd.Size = New System.Drawing.Size(167, 355)
        Me.LBEnd.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Notas"
        '
        'DtgInfo
        '
        Me.DtgInfo.AllowUserToOrderColumns = True
        Me.DtgInfo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DtgInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DtgInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DtgInfo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Col_End, Me.Col_Qtd, Me.col_finaliza, Me.Col_id})
        Me.DtgInfo.Location = New System.Drawing.Point(185, 25)
        Me.DtgInfo.Name = "DtgInfo"
        Me.DtgInfo.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        Me.DtgInfo.Size = New System.Drawing.Size(415, 355)
        Me.DtgInfo.TabIndex = 6
        '
        'CmdCancelar
        '
        Me.CmdCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdCancelar.FlatAppearance.BorderSize = 0
        Me.CmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdCancelar.ForeColor = System.Drawing.Color.White
        Me.CmdCancelar.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.CmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdCancelar.Location = New System.Drawing.Point(433, 389)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(128, 49)
        Me.CmdCancelar.TabIndex = 204
        Me.CmdCancelar.Text = "&Cancelar"
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'CmdNovo
        '
        Me.CmdNovo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CmdNovo.FlatAppearance.BorderSize = 0
        Me.CmdNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdNovo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdNovo.ForeColor = System.Drawing.Color.White
        Me.CmdNovo.Image = Global.CrosDcokPhl.My.Resources.Resources.Salvar
        Me.CmdNovo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdNovo.Location = New System.Drawing.Point(89, 389)
        Me.CmdNovo.Name = "CmdNovo"
        Me.CmdNovo.Size = New System.Drawing.Size(99, 49)
        Me.CmdNovo.TabIndex = 203
        Me.CmdNovo.Text = "&Salvar"
        Me.CmdNovo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdNovo.UseVisualStyleBackColor = True
        '
        'Col_End
        '
        Me.Col_End.HeaderText = "Endereço"
        Me.Col_End.Name = "Col_End"
        '
        'Col_Qtd
        '
        Me.Col_Qtd.HeaderText = "Quantidade"
        Me.Col_Qtd.Name = "Col_Qtd"
        '
        'col_finaliza
        '
        Me.col_finaliza.HeaderText = "Finalizado"
        Me.col_finaliza.Name = "col_finaliza"
        '
        'Col_id
        '
        Me.Col_id.HeaderText = "Id"
        Me.Col_id.Name = "Col_id"
        Me.Col_id.Visible = False
        '
        'Frm_ItnsSainda
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(612, 450)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.CmdNovo)
        Me.Controls.Add(Me.DtgInfo)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.LBEnd)
        Me.Name = "Frm_ItnsSainda"
        Me.Text = "Itens a Sair"
        CType(Me.DtgInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LBEnd As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents DtgInfo As DataGridView
    Friend WithEvents CmdCancelar As Button
    Friend WithEvents CmdNovo As Button
    Friend WithEvents Col_End As DataGridViewTextBoxColumn
    Friend WithEvents Col_Qtd As DataGridViewTextBoxColumn
    Friend WithEvents col_finaliza As DataGridViewCheckBoxColumn
    Friend WithEvents Col_id As DataGridViewTextBoxColumn
End Class
