Imports System.Data.SqlClient
Imports System.Security.Cryptography.X509Certificates

Public Class Form1
    Private recurso As New Recursos
    Public idusuario As Integer
    Public usuario As String
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Public perm As New Permissions

    Private Sub SaidaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaidaToolStripMenuItem.Click
        recurso.AbrirForm(True, Frm_SaidaOrd, Me)
    End Sub

    Private Sub CadastroDeEntradaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CadastroDeEntradaToolStripMenuItem.Click
        recurso.AbrirForm(True, Cad_Entrada, Me)

    End Sub

    Private Sub CadastroDeClienteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CadastroDeClienteToolStripMenuItem.Click
        recurso.AbrirForm(True, Cad_Cliente, Me)
    End Sub

    Private Sub ConfiguraçãoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfiguraçãoToolStripMenuItem.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim ds As New DataSet

        sql = "select * from Cadusuario inner join permision on(cadusuario.id=permision.idusuario)
        where cadusuario.id='" & idusuario & "'"
        ds = sqlcomm.RetornaDataSet(sql, Par)
        usuario = ds.Tables(0).Rows.Item(0).Item(1).ToString
        perm.idUsuario = idusuario
        perm.Pesquisar()
        If perm.Auditoria = False Then RelatorioDeAuditoriaToolStripMenuItem.Visible = False
        If perm.config = False Then ConfiguraçãoDeProgramaToolStripMenuItem.Visible = False
        If perm.ace = False And perm.pce = False And perm.ece = False And perm.xce = False Then CadastroDeEntradaToolStripMenuItem.Visible = False
        If perm.Acs = False And perm.pcs = False And perm.ecs = False And perm.xcs = False Then OrdemSaidaToolStripMenuItem.Visible = False
        If perm.aos = False And perm.pos = False And perm.eos = False And perm.xos = False Then SaidaToolStripMenuItem.Visible = False
        If perm.ac = False And perm.pc = False And perm.ec = False And perm.xc = False Then CadastroDeClienteToolStripMenuItem.Visible = False
        If perm.ap = False And perm.pp = False And perm.ep = False And perm.xp = False Then PesquisaToolStripMenuItem.Visible = False
        If perm.ass = False And perm.ps = False And perm.es = False And perm.xs = False Then CadastroDeUsuarioToolStripMenuItem.Visible = False

        Label1.Text = DateTime.Now
        Label2.Text = usuario
        Timer1.Start()
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label1.Text = DateTime.Now
    End Sub

    Private Sub OrdemSaidaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OrdemSaidaToolStripMenuItem.Click
        recurso.AbrirForm(True, Frm_Saida, Me)
    End Sub

    Private Sub PesquisaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PesquisaToolStripMenuItem.Click
        recurso.AbrirForm(True, Frm_Pesquisa, Me)
    End Sub

    Private Sub ConfiguraçãoDeProgramaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfiguraçãoDeProgramaToolStripMenuItem.Click
        recurso.AbrirForm(True, Frm_Conf, Me)
    End Sub

    Private Sub CadastroDeUsuarioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CadastroDeUsuarioToolStripMenuItem.Click
        recurso.AbrirForm(True, Cad_Usuario, Me)
    End Sub

    Private Sub Form1_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        LoginForm1.Close()
    End Sub

    Private Sub MudarSenhaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MudarSenhaToolStripMenuItem.Click
        recurso.AbrirForm(True, Frm_Mudarsenha, Me)
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        AboutBox1.Show()
    End Sub

    Private Sub UtilizToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UtilizToolStripMenuItem.Click
        recurso.AbrirForm(True, Frm_guia, Me)
    End Sub

    Private Sub VerificarStatusDeServiçoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerificarStatusDeServiçoToolStripMenuItem.Click
        If sqlcomm.verificarConexao() Then
            MsgBox("Conexão Ok", MsgBoxStyle.Information, "Score Tecnologia")
        End If

    End Sub

    Private Sub CadastroToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CadastroToolStripMenuItem.Click
        recurso.AbrirForm(True, Frm_cadastr, Me)
    End Sub

    Private Sub CarregamentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CarregamentoToolStripMenuItem.Click
        recurso.AbrirForm(True, EscolherAgenda, Me)
    End Sub

    Private Sub RelatorioDeAuditoriaToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TesteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TesteToolStripMenuItem.Click
        DashBord.Show()
    End Sub

    Private Sub HistoricoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HistoricoToolStripMenuItem.Click
        Frm_Historico.Show()
    End Sub

    Private Sub RelatorioPorEndToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelatorioPorEndToolStripMenuItem.Click
        Relatorio.local = "end"
        Relatorio.Endereco = InputBox("Qual o endereço de pesquisa", "Score Tecnologia")
        Relatorio.ShowDialog()

    End Sub
End Class
