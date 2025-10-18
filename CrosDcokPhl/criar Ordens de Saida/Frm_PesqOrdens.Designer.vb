<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_PesqOrdens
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
        Me.DtgPesquisa = New System.Windows.Forms.DataGridView()
        Me.TxtOrdem = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmdPesquisa = New System.Windows.Forms.Button()
        CType(Me.DtgPesquisa, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DtgPesquisa
        '
        Me.DtgPesquisa.AllowUserToAddRows = False
        Me.DtgPesquisa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DtgPesquisa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DtgPesquisa.Location = New System.Drawing.Point(12, 60)
        Me.DtgPesquisa.Name = "DtgPesquisa"
        Me.DtgPesquisa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DtgPesquisa.Size = New System.Drawing.Size(776, 378)
        Me.DtgPesquisa.TabIndex = 0
        '
        'TxtOrdem
        '
        Me.TxtOrdem.Location = New System.Drawing.Point(12, 34)
        Me.TxtOrdem.Name = "TxtOrdem"
        Me.TxtOrdem.Size = New System.Drawing.Size(141, 20)
        Me.TxtOrdem.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Numero da Ordem"
        '
        'CmdPesquisa
        '
        Me.CmdPesquisa.FlatAppearance.BorderSize = 0
        Me.CmdPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdPesquisa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold)
        Me.CmdPesquisa.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.CmdPesquisa.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdPesquisa.Location = New System.Drawing.Point(199, 8)
        Me.CmdPesquisa.Name = "CmdPesquisa"
        Me.CmdPesquisa.Size = New System.Drawing.Size(122, 46)
        Me.CmdPesquisa.TabIndex = 17
        Me.CmdPesquisa.Text = "Pesquisar"
        Me.CmdPesquisa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdPesquisa.UseVisualStyleBackColor = True
        '
        'Frm_PesqOrdens
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.CmdPesquisa)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtOrdem)
        Me.Controls.Add(Me.DtgPesquisa)
        Me.Name = "Frm_PesqOrdens"
        Me.Text = "Frm_PesqOrdens"
        CType(Me.DtgPesquisa, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DtgPesquisa As DataGridView
    Friend WithEvents TxtOrdem As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents CmdPesquisa As Button
End Class
