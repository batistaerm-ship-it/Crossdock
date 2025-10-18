<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Cad_Entrada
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
        Me.DtgInfo = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CmbCliente = New System.Windows.Forms.ComboBox()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.Col_NotaFiscal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_cliente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_qtd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_End = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Usuario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DtgInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DtgInfo
        '
        Me.DtgInfo.AllowUserToOrderColumns = True
        Me.DtgInfo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DtgInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DtgInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DtgInfo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Col_NotaFiscal, Me.col_cliente, Me.Col_qtd, Me.Col_End, Me.Col_Usuario, Me.col_id})
        Me.DtgInfo.Location = New System.Drawing.Point(12, 68)
        Me.DtgInfo.Name = "DtgInfo"
        Me.DtgInfo.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        Me.DtgInfo.Size = New System.Drawing.Size(524, 229)
        Me.DtgInfo.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Cliente"
        '
        'CmbCliente
        '
        Me.CmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCliente.FormattingEnabled = True
        Me.CmbCliente.Location = New System.Drawing.Point(13, 26)
        Me.CmbCliente.Name = "CmbCliente"
        Me.CmbCliente.Size = New System.Drawing.Size(154, 21)
        Me.CmbCliente.TabIndex = 2
        '
        'CmdCancelar
        '
        Me.CmdCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmdCancelar.FlatAppearance.BorderSize = 0
        Me.CmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdCancelar.ForeColor = System.Drawing.Color.White
        Me.CmdCancelar.Image = Global.CrosDcokPhl.My.Resources.Resources.Cancelar
        Me.CmdCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdCancelar.Location = New System.Drawing.Point(408, 8)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(128, 49)
        Me.CmdCancelar.TabIndex = 202
        Me.CmdCancelar.Text = "&Cancelar"
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'Col_NotaFiscal
        '
        Me.Col_NotaFiscal.HeaderText = "Nota Fiscal"
        Me.Col_NotaFiscal.Name = "Col_NotaFiscal"
        '
        'col_cliente
        '
        Me.col_cliente.HeaderText = "Cliente"
        Me.col_cliente.Name = "col_cliente"
        Me.col_cliente.ReadOnly = True
        '
        'Col_qtd
        '
        Me.Col_qtd.HeaderText = "Quantidade"
        Me.Col_qtd.Name = "Col_qtd"
        '
        'Col_End
        '
        Me.Col_End.HeaderText = "Endereço"
        Me.Col_End.Name = "Col_End"
        '
        'Col_Usuario
        '
        Me.Col_Usuario.HeaderText = "Usuario"
        Me.Col_Usuario.Name = "Col_Usuario"
        Me.Col_Usuario.ReadOnly = True
        '
        'col_id
        '
        Me.col_id.HeaderText = "Id"
        Me.col_id.Name = "col_id"
        Me.col_id.Visible = False
        '
        'Cad_Entrada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.OrangeRed
        Me.ClientSize = New System.Drawing.Size(557, 309)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.CmbCliente)
        Me.Controls.Add(Me.DtgInfo)
        Me.Controls.Add(Me.Label2)
        Me.Name = "Cad_Entrada"
        Me.Text = "Cadastro de Entrada"
        CType(Me.DtgInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DtgInfo As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents CmbCliente As ComboBox
    Friend WithEvents CmdCancelar As Button
    Friend WithEvents Col_NotaFiscal As DataGridViewTextBoxColumn
    Friend WithEvents col_cliente As DataGridViewTextBoxColumn
    Friend WithEvents Col_qtd As DataGridViewTextBoxColumn
    Friend WithEvents Col_End As DataGridViewTextBoxColumn
    Friend WithEvents Col_Usuario As DataGridViewTextBoxColumn
    Friend WithEvents col_id As DataGridViewTextBoxColumn
End Class
