<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_SaidaOrd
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
        Me.Dtgview = New System.Windows.Forms.DataGridView()
        Me.UsuarioBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CmdFinal = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.CmdCancelar = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        CType(Me.Dtgview, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsuarioBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Dtgview
        '
        Me.Dtgview.AllowUserToAddRows = False
        Me.Dtgview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.Dtgview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Dtgview.Location = New System.Drawing.Point(12, 12)
        Me.Dtgview.Name = "Dtgview"
        Me.Dtgview.ReadOnly = True
        Me.Dtgview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.Dtgview.Size = New System.Drawing.Size(686, 369)
        Me.Dtgview.TabIndex = 0
        '
        'UsuarioBindingSource
        '
        Me.UsuarioBindingSource.DataSource = GetType(CrosDcokPhl.usuario)
        '
        'CmdFinal
        '
        Me.CmdFinal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CmdFinal.FlatAppearance.BorderSize = 0
        Me.CmdFinal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmdFinal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdFinal.ForeColor = System.Drawing.Color.White
        Me.CmdFinal.Image = Global.CrosDcokPhl.My.Resources.Resources.Finalizar
        Me.CmdFinal.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CmdFinal.Location = New System.Drawing.Point(215, 390)
        Me.CmdFinal.Name = "CmdFinal"
        Me.CmdFinal.Size = New System.Drawing.Size(122, 49)
        Me.CmdFinal.TabIndex = 206
        Me.CmdFinal.Text = "&Finalizar"
        Me.CmdFinal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdFinal.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button1.Location = New System.Drawing.Point(12, 387)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(128, 49)
        Me.Button1.TabIndex = 204
        Me.Button1.Text = "&Atualizar"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.UseVisualStyleBackColor = True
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
        Me.CmdCancelar.Location = New System.Drawing.Point(570, 387)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Size = New System.Drawing.Size(128, 49)
        Me.CmdCancelar.TabIndex = 203
        Me.CmdCancelar.Text = "&Cancelar"
        Me.CmdCancelar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CmdCancelar.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Button2.FlatAppearance.BorderSize = 0
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Image = Global.CrosDcokPhl.My.Resources.Resources.Relatorio
        Me.Button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button2.Location = New System.Drawing.Point(379, 387)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(157, 49)
        Me.Button2.TabIndex = 207
        Me.Button2.Text = "&Inconsistencia"
        Me.Button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Frm_SaidaOrd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.ClientSize = New System.Drawing.Size(710, 451)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.CmdFinal)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.Dtgview)
        Me.Name = "Frm_SaidaOrd"
        Me.Text = "Ordens de Separação"
        CType(Me.Dtgview, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsuarioBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Dtgview As DataGridView
    Friend WithEvents CmdCancelar As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents CmdFinal As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents UsuarioBindingSource As BindingSource
End Class
