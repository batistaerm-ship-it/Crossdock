Imports System.Data.SqlClient

Public Class Cad_Cliente
    Private recurso As New Recursos
    Public id As Integer
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)


    Private Sub TxtCep_LostFocus(sender As Object, e As EventArgs) Handles TxtCep.LostFocus
        If TxtCep.TextLength = 8 Then
            EpValida.SetError(TxtCep, "")
            recurso.BuscaCep(TxtCep.Text)
            TxtEnd.Text = recurso.Ht.Item("tipologradouro") & ": " & recurso.Ht.Item("logradouro")
            TxtCidade.Text = recurso.Ht.Item("cidade")
            TxtBairro.Text = recurso.Ht.Item("bairro")
            CmbUf.SelectedItem = recurso.Ht.Item("UF")
        Else
            EpValida.SetError(TxtCep, "Cep Invalido")
            TxtCep.Focus()
        End If
    End Sub

    Private Sub Limpar()
        TxtBairro.Clear()
        TxtRazao.Clear()
        TxtFantasia.Clear()
        TxtCep.Clear()
        TxtEnd.Clear()
        TxtNumero.Clear()
        TxtCompl.Clear()
        TxtBairro.Clear()
        TxtCidade.Clear()
        CmbUf.Text = ""
        TxtTelefone.Clear()
        TxtCnpj.Clear()
        TxtInscEstadual.Clear()
        TxtInscMunicipal.Clear()
    End Sub
    Private Sub Abl(ByVal ab As Boolean)
        TxtBairro.Enabled = ab
        TxtRazao.Enabled = ab
        TxtFantasia.Enabled = ab
        TxtCep.Enabled = ab
        TxtEnd.Enabled = ab
        TxtNumero.Enabled = ab
        TxtCompl.Enabled = ab
        TxtBairro.Enabled = ab
        TxtCidade.Enabled = ab
        CmbUf.Enabled = ab
        TxtTelefone.Enabled = ab
        TxtCnpj.Enabled = ab
        TxtInscEstadual.Enabled = ab
        TxtInscMunicipal.Enabled = ab

    End Sub

    Private Sub CmdNovo_Click(sender As Object, e As EventArgs) Handles CmdNovo.Click

        Dim gravar As New GCliente
        Try
            If CmdNovo.Text = "&Novo" Then
                CmdNovo.Text = "&Salvar"
                Limpar()
                Abl(True)
                id = 0
                CmdNovo.Image = My.Resources.Salvar
            ElseIf CmdNovo.Text = "&Salvar" Then
                gravar.numero = TxtNumero.Text
                gravar.razao = TxtRazao.Text
                gravar.fantasia = TxtFantasia.Text
                gravar.cep = TxtCep.Text
                gravar.Endereco = TxtEnd.Text
                gravar.compl = TxtCompl.Text
                gravar.bairro = TxtBairro.Text
                gravar.cidade = TxtCidade.Text
                gravar.estado = CmbUf.Text
                gravar.Telefone = TxtTelefone.Text
                gravar.cnpj = TxtCnpj.Text
                gravar.inscrEst = TxtInscEstadual.Text
                gravar.InscrMun = TxtInscMunicipal.Text
                gravar.Gravar(id)
                Call CmdCancelar_Click(sender, e)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try

    End Sub

    Private Sub CmdPesquisa_Click(sender As Object, e As EventArgs) Handles CmdPesquisa.Click
        Try
            If CmdPesquisa.Text = "Pesquisar" Then
                If FrmPesquisaC.ShowDialog() = DialogResult.OK Then
                    Dim dr As IDataReader
                    Dim sql As String
                    sql = "select * from empresa where id='" & id & "'"
                    dr = sqlcomm.RetornaDataRader(sql, Par)
                    While dr.Read
                        If Not IsDBNull(dr("razao")) Then TxtRazao.Text = dr("razao")
                        If Not IsDBNull(dr("fantasia")) Then TxtFantasia.Text = dr("fantasia")
                        If Not IsDBNull(dr("cep")) Then TxtCep.Text = dr("cep")
                        If Not IsDBNull(dr("endereco")) Then TxtEnd.Text = dr("endereco")
                        If Not IsDBNull(dr("numero")) Then TxtNumero.Text = dr("numero")
                        If Not IsDBNull(dr("compl")) Then TxtCompl.Text = dr("compl")
                        If Not IsDBNull(dr("bairro")) Then TxtBairro.Text = dr("bairro")
                        If Not IsDBNull(dr("cidade")) Then TxtCidade.Text = dr("cidade")
                        If Not IsDBNull(dr("estado")) Then CmbUf.Text = dr("estado")
                        If Not IsDBNull(dr("cnpj")) Then TxtCnpj.Text = dr("cnpj")
                        If Not IsDBNull(dr("IncrMun")) Then TxtInscMunicipal.Text = dr("IncrMun")
                        If Not IsDBNull(dr("inscrEst")) Then TxtInscEstadual.Text = dr("inscrEst")
                        If Not IsDBNull(dr("Telefone")) Then TxtTelefone.Text = dr("Telefone")

                    End While
                    If Form1.perm.pc = True Then
                        CmdPesquisa.Text = "Editar"
                        CmdPesquisa.Image = My.Resources.Editar
                    End If
                    If Form1.perm.xc = True Then
                        CmdExcluir.Enabled = True
                    End If
                End If

            Else
                CmdNovo.Text = "&Salvar"
                Abl(True)
                CmdNovo.Image = My.Resources.Salvar
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub CmdCancelar_Click(sender As Object, e As EventArgs) Handles CmdCancelar.Click
        CmdPesquisa.Text = "Pesquisar"
        CmdPesquisa.Image = My.Resources.Pesquisa
        CmdExcluir.Enabled = False
        CmdNovo.Text = "&Novo"
        CmdNovo.Image = My.Resources.Novo
        Abl(False)
        Limpar()
    End Sub

    Private Sub CmdExcluir_Click(sender As Object, e As EventArgs) Handles CmdExcluir.Click
        Dim sql As String
        Select Case CmdExcluir.Text
            Case "Excluir"
                Select Case MsgBox("Tem Certeza que gostaria de excluir o Cliente " & TxtRazao.Text, MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "Pdv Score Tecnologia")
                    Case MsgBoxResult.Yes
                        Sql = "delete from Empresa where id=@id"
                        Par.Add(New SqlParameter("@Id", id))
                        sqlcomm.SqlComando(sql, Par)
                        Limpar()
                        Abl(False)
                        Call CmdCancelar_Click(sender, e)
                    Case MsgBoxResult.No
                        Exit Sub
                End Select
        End Select
    End Sub

    Private Sub Cad_Cliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CmdNovo.Enabled = Form1.perm.ac
        CmdPesquisa.Enabled = Form1.perm.pc
        CmdExcluir.Enabled = Form1.perm.xc


    End Sub
End Class