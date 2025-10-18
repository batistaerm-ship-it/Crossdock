Imports System.Data.SqlClient
Imports System.Net.WebRequestMethods
Public Class Frm_Saida
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private dr As IDataReader
    Public idorden As Integer
    Private Sub limpar()
        txtobs.Clear()
        txtmoto.Clear()
        dtpage.Value = DateTime.Now

        LbTotal.Text = ""
        DtgOrdem.Rows.Clear()

    End Sub
    Private Sub abl(ByVal cond As Boolean)
        dtpage.Enabled = cond
        txtobs.Enabled = cond
        txtmoto.Enabled = cond
        DtgOrdem.Enabled = cond

    End Sub
    Private Sub DtgOrdem_GotFocus(sender As Object, e As EventArgs) Handles DtgOrdem.GotFocus
        Dim valor As Integer
        valor = DtgOrdem.Rows(0).Cells(0).Value
    End Sub

    Private Sub DtgOrdem_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DtgOrdem.CellEndEdit
        Dim TotalColunas As Integer = DtgOrdem.ColumnCount
        Dim TotalLinhas As Integer = DtgOrdem.RowCount
        Dim LinhaActual As DataGridViewCell = DtgOrdem.CurrentCell
        Dim gent As New GEntrada
        Dim total As Integer
        Dim resposta As String
        Try
            If LinhaActual.ColumnIndex = 0 Then
                Dim valor As String
                valor = DtgOrdem.Rows(LinhaActual.RowIndex).Cells(0).Value
                resposta = gent.PesquisaNotas(valor)
                DtgOrdem.Rows(LinhaActual.RowIndex).Cells(5).Value = gent.Qtd
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(4).Value = gent.Cliente
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(6).Value = gent.ids
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(1).Value = dtpage.Value
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(2).Value = txtmoto.Text
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(3).Value = txtobs.Text


                If Not IsNothing(resposta) Then
                    DtgOrdem.Rows.RemoveAt(LinhaActual.RowIndex)

                    MsgBox(resposta, MsgBoxStyle.Information, "Score Tecnologia")
                    Exit Sub
                Else

                End If

            End If
            For Each row As DataGridViewRow In DtgOrdem.Rows
                total += row.Cells(5).Value
                LbTotal.Text = total
            Next
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub Frm_Saida_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LbTotal.Text = ""
    End Sub




    Private Sub Cmd_Gerar_Click(sender As Object, e As EventArgs) Handles Cmd_Gerar.Click
        Dim g As New GOrdem
        Dim idOrd As Integer
        Dim gen As New GEntrada
        Dim Ids As New ArrayList
        Dim aut As New Auditoria
        Try
            If Cmd_Gerar.Text = "Novo" Then
                idorden = 0
                limpar()
                abl(True)
                Cmd_Gerar.Text = "Salvar"
                Cmd_Gerar.Image = My.Resources.Salvar
                CmdExcluirG.Enabled = True
            ElseIf Cmd_Gerar.Text = "Salvar" Then
                If idorden = 0 Then
                    g.Agendamento = dtpage.Value
                    If Not IsNothing(txtmoto.Text) Then g.Motorista = txtmoto.Text
                    If Not IsNothing(txtobs.Text) Then g.obs = txtobs.Text
                    g.total = LbTotal.Text
                    idOrd = g.gravarOrd
                    For Each row As DataGridViewRow In DtgOrdem.Rows

                        If Not IsNothing(row.Cells(6).Value) Then Ids = row.Cells(6).Value

                        For Each id As Integer In Ids
                            gen.Situacao = 2
                            gen.NOrdem = idOrd
                            gen.AtualizarInfo(id)
                        Next
                    Next
                    MsgBox("Ordem gerada com Sucesso", MsgBoxStyle.Information, "Score Tecnologia")
                    DtgOrdem.Rows.Clear()

                    txtmoto.Clear()
                    txtobs.Clear()
                    LbTotal.Text = ""

                    aut.modulo = "AOS"
                    aut.idIten = idOrd
                    aut.Gravar()
                    Call Cmd_cancel_Click(sender, e)
                Else
                    g.obs = txtobs.Text
                    g.Agendamento = dtpage.Value
                    g.Motorista = txtmoto.Text
                    g.total = LbTotal.Text
                    g.aalterarord(idorden)

                    For Each row As DataGridViewRow In DtgOrdem.Rows
                        gen.NOrdem = idorden
                        gen.Situacao = 2
                        gen.AtualizarInfo(row.Cells(7).Value)
                        If Not IsNothing(row.Cells(6).Value) Then Ids = row.Cells(6).Value
                        For Each id As Integer In Ids
                            gen.Situacao = 2
                            gen.NOrdem = idorden
                            gen.AtualizarInfo(id)
                        Next
                    Next
                    DtgOrdem.GridColor = Color.DarkGray
                    aut.modulo = "EOS"
                    aut.idIten = idorden
                    aut.Gravar()
                    Call Cmd_cancel_Click(sender, e)
                    MsgBox("Ordem gerada com sucesso numero:" & idOrd, MsgBoxStyle.Information, "Score Tecnologia")
                End If
            End If
        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub


    Private Sub CmdPesquisa_Click(sender As Object, e As EventArgs) Handles CmdPesquisa.Click
        Try
            Dim gen As New GEntrada
            Dim dr As IDataReader
            Dim cond As Boolean
            If CmdPesquisa.Text = "Pesquisar" Then
                If Frm_PesqOrdens.ShowDialog = DialogResult.OK Then
                    sql = "select * from CadOrd where id='" & idorden & "'"
                    dr = sqlcomm.RetornaDataRader(sql, Par)
                    While dr.Read
                        dtpage.Value = dr("Agendamento")
                        txtmoto.Text = dr("Motorista")
                        txtobs.Text = dr("Obs")
                        LbTotal.Text = dr("Total")
                    End While
                    sql = "select * from CadNota where nordem ='" & idorden & "'"
                    dr = sqlcomm.RetornaDataRader(sql, Par)
                    While dr.Read
                        gen = New GEntrada
                        Dim qtd As Integer
                        cond = True
                        qtd = dr("Qtd")
                        For Each row As DataGridViewRow In DtgOrdem.Rows
                            If Not IsDBNull(dr("Nota")) Then
                                If row.Cells(0).Value = dr("Nota") Then
                                    cond = False

                                End If
                            End If
                        Next
                        If cond = True Then
                            gen.PesquisaNotasPesquisa(dr("Nota"))
                            DtgOrdem.Rows.Add(dr("nota"), dtpage.Value, "", "", dr("Cliente"), gen.Qtd, gen.ids, dr("id"))
                        End If
                    End While

                    CmdPesquisa.Text = "Editar"
                    CmdPesquisa.Image = My.Resources.Editar
                    CmdExcluir.Enabled = True
                    CmdExcluirG.Enabled = False
                End If
            Else
                gen.NOrdem = 0
                gen.Situacao = 1
                For Each row As DataGridViewRow In DtgOrdem.Rows
                    gen.AtualizarInfo(row.Cells(7).Value)
                Next
                Cmd_Gerar.Text = "Salvar"
                Cmd_Gerar.Image = My.Resources.Salvar
                CmdExcluir.Enabled = True
                CmdPesquisa.Text = "Pesquisar"
                CmdPesquisa.Image = My.Resources.Pesquisa
                CmdExcluirG.Enabled = True
                abl(True)
                DtgOrdem.GridColor = Color.Red
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub Cmd_cancel_Click(sender As Object, e As EventArgs) Handles Cmd_cancel.Click
        Cmd_Gerar.Text = "Novo"
        Cmd_Gerar.Image = My.Resources.Novo
        CmdPesquisa.Text = "Pesquisar"
        CmdPesquisa.Image = My.Resources.Pesquisa
        CmdExcluir.Enabled = False
        CmdExcluirG.Enabled = False
        limpar()
        abl(False)
    End Sub

    Private Sub CmdExcluir_Click(sender As Object, e As EventArgs) Handles CmdExcluir.Click
        Dim sql As String
        Dim gen As New GEntrada
        Dim sqlcomm As New SqlComandos
        Dim Par As New List(Of SqlParameter)
        Dim recurso As New Recursos
        Try


            Select Case CmdExcluir.Text
                Case "Excluir"
                    Select Case MsgBox("Tem Certeza que gostaria de excluir a ordem " & idorden, MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "Pdv Score Tecnologia")
                        Case MsgBoxResult.Yes
                            sql = "delete from CadOrd where id=@id"
                            Par.Add(New SqlParameter("@Id", idorden))
                            sqlcomm.SqlComando(sql, Par)
                            gen.NOrdem = 0
                            gen.Situacao = 1
                            For Each row As DataGridViewRow In DtgOrdem.Rows
                                gen.excluirOrdem(idorden)
                            Next
                            abl(False)
                            Call Cmd_cancel_Click(sender, e)
                        Case MsgBoxResult.No
                            Exit Sub
                    End Select
            End Select
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub DtgOrdem_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgOrdem.CellContentClick

    End Sub

    Private Sub CmdExcluirG_Click(sender As Object, e As EventArgs) Handles CmdExcluirG.Click
        Dim gen As New GEntrada
        Dim ids As ArrayList
        Dim nota As String
        gen.Situacao = 1
        ids = DtgOrdem.Rows(DtgOrdem.CurrentRow.Index).Cells(6).Value
        nota = DtgOrdem.Rows(DtgOrdem.CurrentRow.Index).Cells(0).Value
        LbTotal.Text -= DtgOrdem.Rows(DtgOrdem.CurrentRow.Index).Cells(5).Value
        For Each id As Integer In ids
            gen.NOrdem = 0
            gen.Situacao = 1
            gen.atualizarnota(nota, id)
        Next
        ' gen.AtualizarInfo(id)
        DtgOrdem.Rows.RemoveAt(DtgOrdem.CurrentRow.Index)
    End Sub

    Private Sub dtpage_ValueChanged(sender As Object, e As EventArgs) Handles dtpage.ValueChanged

    End Sub
End Class