<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Pesquisar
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
        Me.DtgPesq = New System.Windows.Forms.DataGridView()
        Me.Col_Id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_nome = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Cpf = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col_Login = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CmdPesquisar = New System.Windows.Forms.Button()
        Me.TxtNome = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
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
        Me.DtgPesq.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Col_Id, Me.Col_nome, Me.Col_Cpf, Me.Col_Login})
        Me.DtgPesq.Location = New System.Drawing.Point(12, 61)
        Me.DtgPesq.Name = "DtgPesq"
        Me.DtgPesq.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DtgPesq.Size = New System.Drawing.Size(462, 224)
        Me.DtgPesq.TabIndex = 0
        '
        'Col_Id
        '
        Me.Col_Id.HeaderText = "Id"
        Me.Col_Id.Name = "Col_Id"
        Me.Col_Id.Visible = False
        '
        'Col_nome
        '
        Me.Col_nome.HeaderText = "Nome"
        Me.Col_nome.Name = "Col_nome"
        '
        'Col_Cpf
        '
        Me.Col_Cpf.HeaderText = "Cpf"
        Me.Col_Cpf.Name = "Col_Cpf"
        Me.Col_Cpf.Visible = False
        '
        'Col_Login
        '
        Me.Col_Login.HeaderText = "Login"
        Me.Col_Login.Name = "Col_Login"
        '
        'CmdPesquisar
        '
        Me.CmdPesquisar.FlatAppearance.BorderSize = 0
        Me.CmdPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdPesquisar.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.CmdPesquisar.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.CmdPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdPesquisar.Location = New System.Drawing.Point(377, 9)
        Me.CmdPesquisar.Name = "CmdPesquisar"
        Me.CmdPesquisar.Size = New System.Drawing.Size(97, 46)
        Me.CmdPesquisar.TabIndex = 33
        Me.CmdPesquisar.Text = "Pesquisar"
        Me.CmdPesquisar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdPesquisar.UseVisualStyleBackColor = True
        '
        'TxtNome
        '
        Me.TxtNome.Location = New System.Drawing.Point(12, 23)
        Me.TxtNome.Name = "TxtNome"
        Me.TxtNome.Size = New System.Drawing.Size(263, 20)
        Me.TxtNome.TabIndex = 34
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(9, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 13)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "Nome"
        '
        'Frm_Pesquisar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SteelBlue
        Me.ClientSize = New System.Drawing.Size(495, 298)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtNome)
        Me.Controls.Add(Me.CmdPesquisar)
        Me.Controls.Add(Me.DtgPesq)
        Me.Name = "Frm_Pesquisar"
        Me.Text = "Pesquisar Usuarios"
        CType(Me.DtgPesq, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DtgPesq As DataGridView
    Friend WithEvents CmdPesquisar As Button
    Friend WithEvents TxtNome As TextBox
    Friend WithEvents Col_Id As DataGridViewTextBoxColumn
    Friend WithEvents Col_nome As DataGridViewTextBoxColumn
    Friend WithEvents Col_Cpf As DataGridViewTextBoxColumn
    Friend WithEvents Col_Login As DataGridViewTextBoxColumn
    Friend WithEvents Label1 As Label
End Class
