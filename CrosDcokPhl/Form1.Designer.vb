<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MenuToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CadastroDeEntradaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OrdemSaidaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaidaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PesquisaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CadastroDeClienteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AgendamentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CadastroToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CarregamentoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.TesteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HistoricoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RelatorioDeAuditoriaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConfiguraçãoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConfiguraçãoDeProgramaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CadastroDeUsuarioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MudarSenhaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AjudaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UtilizToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VerificarStatusDeServiçoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.RelatorioPorEndToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MenuToolStripMenuItem, Me.AgendamentoToolStripMenuItem, Me.ToolStripMenuItem1, Me.ConfiguraçãoToolStripMenuItem, Me.AjudaToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(725, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MenuToolStripMenuItem
        '
        Me.MenuToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CadastroDeEntradaToolStripMenuItem, Me.OrdemSaidaToolStripMenuItem, Me.SaidaToolStripMenuItem, Me.PesquisaToolStripMenuItem, Me.CadastroDeClienteToolStripMenuItem})
        Me.MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
        Me.MenuToolStripMenuItem.Size = New System.Drawing.Size(50, 20)
        Me.MenuToolStripMenuItem.Text = "Menu"
        '
        'CadastroDeEntradaToolStripMenuItem
        '
        Me.CadastroDeEntradaToolStripMenuItem.Image = Global.CrosDcokPhl.My.Resources.Resources.Novo
        Me.CadastroDeEntradaToolStripMenuItem.Name = "CadastroDeEntradaToolStripMenuItem"
        Me.CadastroDeEntradaToolStripMenuItem.Size = New System.Drawing.Size(222, 22)
        Me.CadastroDeEntradaToolStripMenuItem.Text = "Cadastro de Entrada"
        '
        'OrdemSaidaToolStripMenuItem
        '
        Me.OrdemSaidaToolStripMenuItem.Image = Global.CrosDcokPhl.My.Resources.Resources.Painel
        Me.OrdemSaidaToolStripMenuItem.Name = "OrdemSaidaToolStripMenuItem"
        Me.OrdemSaidaToolStripMenuItem.Size = New System.Drawing.Size(222, 22)
        Me.OrdemSaidaToolStripMenuItem.Text = "Criar Ordem para Separação"
        '
        'SaidaToolStripMenuItem
        '
        Me.SaidaToolStripMenuItem.Image = Global.CrosDcokPhl.My.Resources.Resources.Caixa
        Me.SaidaToolStripMenuItem.Name = "SaidaToolStripMenuItem"
        Me.SaidaToolStripMenuItem.Size = New System.Drawing.Size(222, 22)
        Me.SaidaToolStripMenuItem.Text = "Ordens de Separação"
        '
        'PesquisaToolStripMenuItem
        '
        Me.PesquisaToolStripMenuItem.Image = Global.CrosDcokPhl.My.Resources.Resources.Pesquisa
        Me.PesquisaToolStripMenuItem.Name = "PesquisaToolStripMenuItem"
        Me.PesquisaToolStripMenuItem.Size = New System.Drawing.Size(222, 22)
        Me.PesquisaToolStripMenuItem.Text = "Estoque-Crossdocking"
        '
        'CadastroDeClienteToolStripMenuItem
        '
        Me.CadastroDeClienteToolStripMenuItem.Image = Global.CrosDcokPhl.My.Resources.Resources.Novo
        Me.CadastroDeClienteToolStripMenuItem.Name = "CadastroDeClienteToolStripMenuItem"
        Me.CadastroDeClienteToolStripMenuItem.Size = New System.Drawing.Size(222, 22)
        Me.CadastroDeClienteToolStripMenuItem.Text = "Cadastro de Cliente"
        '
        'AgendamentoToolStripMenuItem
        '
        Me.AgendamentoToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CadastroToolStripMenuItem, Me.CarregamentoToolStripMenuItem})
        Me.AgendamentoToolStripMenuItem.Name = "AgendamentoToolStripMenuItem"
        Me.AgendamentoToolStripMenuItem.Size = New System.Drawing.Size(95, 20)
        Me.AgendamentoToolStripMenuItem.Text = "Agendamento"
        '
        'CadastroToolStripMenuItem
        '
        Me.CadastroToolStripMenuItem.Name = "CadastroToolStripMenuItem"
        Me.CadastroToolStripMenuItem.Size = New System.Drawing.Size(136, 22)
        Me.CadastroToolStripMenuItem.Text = "Cadastro"
        '
        'CarregamentoToolStripMenuItem
        '
        Me.CarregamentoToolStripMenuItem.Name = "CarregamentoToolStripMenuItem"
        Me.CarregamentoToolStripMenuItem.Size = New System.Drawing.Size(136, 22)
        Me.CarregamentoToolStripMenuItem.Text = "Status Doca"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TesteToolStripMenuItem, Me.HistoricoToolStripMenuItem, Me.RelatorioDeAuditoriaToolStripMenuItem, Me.RelatorioPorEndToolStripMenuItem})
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(71, 20)
        Me.ToolStripMenuItem1.Text = "Relatorios"
        '
        'TesteToolStripMenuItem
        '
        Me.TesteToolStripMenuItem.Image = Global.CrosDcokPhl.My.Resources.Resources.statistics_96x96
        Me.TesteToolStripMenuItem.Name = "TesteToolStripMenuItem"
        Me.TesteToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.TesteToolStripMenuItem.Text = "Horario X Doca"
        '
        'HistoricoToolStripMenuItem
        '
        Me.HistoricoToolStripMenuItem.Image = Global.CrosDcokPhl.My.Resources.Resources.bar_graph_96x96
        Me.HistoricoToolStripMenuItem.Name = "HistoricoToolStripMenuItem"
        Me.HistoricoToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.HistoricoToolStripMenuItem.Text = "DashBord"
        '
        'RelatorioDeAuditoriaToolStripMenuItem
        '
        Me.RelatorioDeAuditoriaToolStripMenuItem.Name = "RelatorioDeAuditoriaToolStripMenuItem"
        Me.RelatorioDeAuditoriaToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.RelatorioDeAuditoriaToolStripMenuItem.Text = "Relatorio de Auditoria"
        '
        'ConfiguraçãoToolStripMenuItem
        '
        Me.ConfiguraçãoToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ConfiguraçãoDeProgramaToolStripMenuItem, Me.CadastroDeUsuarioToolStripMenuItem, Me.MudarSenhaToolStripMenuItem})
        Me.ConfiguraçãoToolStripMenuItem.Name = "ConfiguraçãoToolStripMenuItem"
        Me.ConfiguraçãoToolStripMenuItem.Size = New System.Drawing.Size(91, 20)
        Me.ConfiguraçãoToolStripMenuItem.Text = "Configuração"
        '
        'ConfiguraçãoDeProgramaToolStripMenuItem
        '
        Me.ConfiguraçãoDeProgramaToolStripMenuItem.Name = "ConfiguraçãoDeProgramaToolStripMenuItem"
        Me.ConfiguraçãoDeProgramaToolStripMenuItem.Size = New System.Drawing.Size(217, 22)
        Me.ConfiguraçãoDeProgramaToolStripMenuItem.Text = "Configuração de Programa"
        '
        'CadastroDeUsuarioToolStripMenuItem
        '
        Me.CadastroDeUsuarioToolStripMenuItem.Name = "CadastroDeUsuarioToolStripMenuItem"
        Me.CadastroDeUsuarioToolStripMenuItem.Size = New System.Drawing.Size(217, 22)
        Me.CadastroDeUsuarioToolStripMenuItem.Text = "Cadastro de Usuario"
        '
        'MudarSenhaToolStripMenuItem
        '
        Me.MudarSenhaToolStripMenuItem.Name = "MudarSenhaToolStripMenuItem"
        Me.MudarSenhaToolStripMenuItem.Size = New System.Drawing.Size(217, 22)
        Me.MudarSenhaToolStripMenuItem.Text = "Mudar Senha"
        '
        'AjudaToolStripMenuItem
        '
        Me.AjudaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UtilizToolStripMenuItem, Me.VerificarStatusDeServiçoToolStripMenuItem, Me.AboutToolStripMenuItem})
        Me.AjudaToolStripMenuItem.Name = "AjudaToolStripMenuItem"
        Me.AjudaToolStripMenuItem.Size = New System.Drawing.Size(50, 20)
        Me.AjudaToolStripMenuItem.Text = "Ajuda"
        '
        'UtilizToolStripMenuItem
        '
        Me.UtilizToolStripMenuItem.Name = "UtilizToolStripMenuItem"
        Me.UtilizToolStripMenuItem.Size = New System.Drawing.Size(208, 22)
        Me.UtilizToolStripMenuItem.Text = "Guia de Introdução"
        '
        'VerificarStatusDeServiçoToolStripMenuItem
        '
        Me.VerificarStatusDeServiçoToolStripMenuItem.Name = "VerificarStatusDeServiçoToolStripMenuItem"
        Me.VerificarStatusDeServiçoToolStripMenuItem.Size = New System.Drawing.Size(208, 22)
        Me.VerificarStatusDeServiçoToolStripMenuItem.Text = "Verificar Status de Serviço"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(208, 22)
        Me.AboutToolStripMenuItem.Text = "Sobre"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 24)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(725, 51)
        Me.Panel1.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Rockwell", 24.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.ForestGreen
        Me.Label2.Location = New System.Drawing.Point(576, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(137, 39)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Usuario"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Rockwell", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(3, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(350, 39)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "12/07/2022 : 12:27:34"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.Text = "NotifyIcon1"
        Me.NotifyIcon1.Visible = True
        '
        'RelatorioPorEndToolStripMenuItem
        '
        Me.RelatorioPorEndToolStripMenuItem.Name = "RelatorioPorEndToolStripMenuItem"
        Me.RelatorioPorEndToolStripMenuItem.Size = New System.Drawing.Size(189, 22)
        Me.RelatorioPorEndToolStripMenuItem.Text = "Relatorio Por End"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.CrosDcokPhl.My.Resources.Resources.logo_empresafundo
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(725, 351)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Cross Docking Phllog"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CadastroDeEntradaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaidaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PesquisaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CadastroDeClienteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConfiguraçãoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents OrdemSaidaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AjudaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents UtilizToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VerificarStatusDeServiçoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConfiguraçãoDeProgramaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CadastroDeUsuarioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MudarSenhaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AgendamentoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CadastroToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CarregamentoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents TesteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HistoricoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelatorioDeAuditoriaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelatorioPorEndToolStripMenuItem As ToolStripMenuItem
End Class
