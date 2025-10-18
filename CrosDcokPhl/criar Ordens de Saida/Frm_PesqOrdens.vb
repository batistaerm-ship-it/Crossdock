Imports System.Data.SqlClient

Public Class Frm_PesqOrdens

    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private Sub pesquisa(ByVal sql As String)
        Try
            DtgPesquisa.DataSource = Nothing
            Dim ds As New DataSet
            ds = sqlcomm.RetornaDataSet(sql, Par)
            DtgPesquisa.DataSource = ds.Tables(0)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub
    Private Sub TxtOrdem_KeyUp(sender As Object, e As KeyEventArgs) Handles TxtOrdem.KeyUp
        Dim sql As String
        Try

            If e.KeyCode = 13 Then
                sql = "select * from CadOrd where id='" & TxtOrdem.Text & "' and Finalizado= 'false'"
                pesquisa(sql)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub Frm_PesqOrdens_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim sql As String
        sql = "select * from CadOrd where  Finalizado= 'false'"
        pesquisa(Sql)
    End Sub

    Private Sub DtgPesquisa_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgPesquisa.CellContentClick

    End Sub

    Private Sub DtgPesquisa_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DtgPesquisa.CellMouseDoubleClick
        Try
            Dim Selecao As DataGridViewSelectedRowCollection = DtgPesquisa.SelectedRows
            For i As Integer = 0 To Selecao.Count - 1
                Frm_Saida.idorden = Selecao(i).Cells(0).Value
                DialogResult = DialogResult.OK
                Me.Close()
            Next
        Catch ex As Exception
            Throw ex
            recurso.GravarLog(ex.Message)
        End Try
    End Sub

    Private Sub Frm_PesqOrdens_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        DtgPesquisa.DataSource = ""
    End Sub

    Private Sub CmdPesquisa_Click(sender As Object, e As EventArgs) Handles CmdPesquisa.Click

    End Sub
End Class