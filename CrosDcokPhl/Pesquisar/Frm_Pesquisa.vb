Imports System.Data.SqlClient
Imports System.Linq
Public Class Frm_Pesquisa
    Dim sql As String
    Dim sqlcomm As New SqlComandos
    Dim recurso As New Recursos
    Private Par As New List(Of SqlParameter)
    Dim ds As DataSet
    Private Sub Pesquisa(ByVal Pesq_ As String)
        Dim dr As IDataReader
        DtgPesq.Rows.Clear()
        Dim total As Integer = 0
        Try
            sql = "select * from CadNota " & Pesq_
            dr = sqlcomm.RetornaDataRader(sql, Par)
            While dr.Read
                DtgPesq.Rows.Add(dr("id"), dr("nota"), dr("cliente"), dr("qTD"), dr("Situacao"), dr("Endereco"), dr("NOrdem"), dr("Nfinal"), dr("dataAtual"), dr("HoraFinal"))
                total += dr("qTD")
            End While

            DtgPesq.Rows.Add("", "", "", total)
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            MsgBox(ex.Message)
        End Try


    End Sub
    Private Sub Frm_Pesquisa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try

            sql = "select * from empresa"

        ds = sqlcomm.RetornaDataSet(Sql, Par)
        Cmb_Cliente.DataSource = ds.Tables(0)
        Cmb_Cliente.DisplayMember = "Fantasia"
            Cmb_Cliente.ValueMember = "id"
            Pesquisa("where Nfinal = 'false'")
            CmdTransf.Enabled = Form1.perm.ep

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "score Tecnolgoai")
        End Try
    End Sub

    Private Sub CmdPesquisar_Click(sender As Object, e As EventArgs) Handles CmdPesquisar.Click
        If TxtNota.TextLength > 0 Then
            Pesquisa("where nota like '" & TxtNota.Text & "'")
        Else
            Pesquisa("where Nfinal = 'false'")
        End If
    End Sub

    Private Sub Cmb_Cliente_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_Cliente.SelectedIndexChanged

    End Sub

    Private Sub CmdTransf_Click(sender As Object, e As EventArgs) Handles CmdTransf.Click

        Dim Selecao As DataGridViewSelectedRowCollection = DtgPesq.SelectedRows
        For i As Integer = 0 To Selecao.Count - 1
            Frm_Transferencia.id = Selecao(i).Cells(0).Value
            Frm_Transferencia.ShowDialog()
            Pesquisa("where Nfinal = 'false'")
        Next
    End Sub

    Private Sub CmdCancelar_Click(sender As Object, e As EventArgs) Handles CmdCancelar.Click
        Try
            Dim text As String
            Dim aut As New Auditoria
            Dim Selecao As DataGridViewSelectedRowCollection = DtgPesq.SelectedRows
            For i As Integer = 0 To Selecao.Count - 1
                Select Case MsgBox("Tem Certeza que gostaria de excluir a nota " & Selecao(i).Cells(1).Value, MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "Pdv Score Tecnologia")
                    Case MsgBoxResult.Yes
                        text = InputBox("Digite a Observação", "Score Tecnologia")
                        If text.Length < 3 Then
                            MsgBox("Não foi possivel excluir sem uma observaçãao")
                            Exit Sub
                        End If
                        aut.idIten = Selecao(i).Cells(0).Value
                        aut.modulo = "Xp"
                        aut.Obs = text
                        aut.Gravar()
                        sql = "delete from CadNota where id=@id"
                        Par.Add(New SqlParameter("@Id", Selecao(i).Cells(0).Value))
                        sqlcomm.SqlComando(sql, Par)
                        Pesquisa("where Nfinal = 'false'")
                End Select
            Next

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub Cmb_Cliente_DropDownClosed(sender As Object, e As EventArgs) Handles Cmb_Cliente.DropDownClosed
        Pesquisa("where cliente like '" & sender.Text & "'")
    End Sub



End Class