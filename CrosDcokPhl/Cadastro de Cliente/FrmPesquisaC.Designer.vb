<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPesquisaC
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
        Me.DtgCliente = New System.Windows.Forms.DataGridView()
        Me.ColId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ColRazão = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ColFantasia = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Cnpj = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ColCep = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TxtRazao = New System.Windows.Forms.TextBox()
        Me.TxtCnpj = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CmdPesquisa = New System.Windows.Forms.Button()
        CType(Me.DtgCliente, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DtgCliente
        '
        Me.DtgCliente.AllowUserToAddRows = False
        Me.DtgCliente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DtgCliente.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DtgCliente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DtgCliente.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ColId, Me.ColRazão, Me.ColFantasia, Me.Col_Cnpj, Me.ColCep})
        Me.DtgCliente.Location = New System.Drawing.Point(12, 67)
        Me.DtgCliente.Name = "DtgCliente"
        Me.DtgCliente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DtgCliente.Size = New System.Drawing.Size(530, 167)
        Me.DtgCliente.TabIndex = 0
        '
        'ColId
        '
        Me.ColId.HeaderText = "Id"
        Me.ColId.Name = "ColId"
        Me.ColId.Visible = False
        '
        'ColRazão
        '
        Me.ColRazão.HeaderText = "Razão Social"
        Me.ColRazão.Name = "ColRazão"
        '
        'ColFantasia
        '
        Me.ColFantasia.HeaderText = "Nome Fantasia"
        Me.ColFantasia.Name = "ColFantasia"
        '
        'Col_Cnpj
        '
        Me.Col_Cnpj.HeaderText = "Cnpj"
        Me.Col_Cnpj.Name = "Col_Cnpj"
        '
        'ColCep
        '
        Me.ColCep.HeaderText = "Cep"
        Me.ColCep.Name = "ColCep"
        '
        'TxtRazao
        '
        Me.TxtRazao.Location = New System.Drawing.Point(12, 41)
        Me.TxtRazao.Name = "TxtRazao"
        Me.TxtRazao.Size = New System.Drawing.Size(100, 20)
        Me.TxtRazao.TabIndex = 1
        '
        'TxtCnpj
        '
        Me.TxtCnpj.Location = New System.Drawing.Point(177, 41)
        Me.TxtCnpj.Name = "TxtCnpj"
        Me.TxtCnpj.Size = New System.Drawing.Size(100, 20)
        Me.TxtCnpj.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(12, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Razão Social"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label2.Location = New System.Drawing.Point(174, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Cnpj"
        '
        'CmdPesquisa
        '
        Me.CmdPesquisa.FlatAppearance.BorderSize = 0
        Me.CmdPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdPesquisa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdPesquisa.ForeColor = System.Drawing.Color.White
        Me.CmdPesquisa.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.CmdPesquisa.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdPesquisa.Location = New System.Drawing.Point(430, 7)
        Me.CmdPesquisa.Name = "CmdPesquisa"
        Me.CmdPesquisa.Size = New System.Drawing.Size(112, 49)
        Me.CmdPesquisa.TabIndex = 199
        Me.CmdPesquisa.Text = "&Pesquisar"
        Me.CmdPesquisa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdPesquisa.UseVisualStyleBackColor = True
        '
        'FrmPesquisaC
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SteelBlue
        Me.ClientSize = New System.Drawing.Size(554, 246)
        Me.Controls.Add(Me.CmdPesquisa)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtCnpj)
        Me.Controls.Add(Me.TxtRazao)
        Me.Controls.Add(Me.DtgCliente)
        Me.Name = "FrmPesquisaC"
        Me.Text = "Pesquisar Clientes"
        CType(Me.DtgCliente, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DtgCliente As DataGridView
    Friend WithEvents ColId As DataGridViewTextBoxColumn
    Friend WithEvents ColRazão As DataGridViewTextBoxColumn
    Friend WithEvents ColFantasia As DataGridViewTextBoxColumn
    Friend WithEvents Col_Cnpj As DataGridViewTextBoxColumn
    Friend WithEvents ColCep As DataGridViewTextBoxColumn
    Friend WithEvents TxtRazao As TextBox
    Friend WithEvents TxtCnpj As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents CmdPesquisa As Button
End Class
