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
                DtgPesq.Rows.Add(dr("nota"), dr("cliente"), dr("qTD"), dr("Situacao"), dr("Endereco"), dr("NOrdem"), dr("Nfinal"), dr("dataAtual"), dr("HoraFinal"))
                total += dr("qTD")
            End While

            DtgPesq.Rows.Add("", "", total)
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            MsgBox(ex.Message)
        End Try


    End Sub
    Private Sub Frm_Pesquisa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql = "select * from empresa"

        ds = sqlcomm.RetornaDataSet(Sql, Par)
        Cmb_Cliente.DataSource = ds.Tables(0)
        Cmb_Cliente.DisplayMember = "Fantasia"
        Cmb_Cliente.ValueMember = "id"
        Pesquisa("")

    End Sub

    Private Sub CmdPesquisar_Click(sender As Object, e As EventArgs) Handles CmdPesquisar.Click
        Pesquisa("where nota like '" & TxtNota.Text & "'")
    End Sub

    Private Sub Cmb_Cliente_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb_Cliente.SelectedIndexChanged
        Pesquisa("where cliente like '" & Cmb_Cliente.Text & "'")
    End Sub
End Class