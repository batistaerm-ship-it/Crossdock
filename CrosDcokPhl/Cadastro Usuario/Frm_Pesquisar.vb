Imports System.Data.SqlClient

Public Class Frm_Pesquisar
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private Sub Frm_Pesquisar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql = "select * from Cadusuario"
        Pesquisar(sql)
    End Sub
    Private Sub Pesquisar(ByVal sql_ As String)
        Dim dr As IDataReader
        Try
            DtgPesq.Rows.Clear()

            dr = sqlcomm.RetornaDataRader(sql_, Par)
            While dr.Read
                DtgPesq.Rows.Add(dr("id"), dr("Nome"), dr("Cpf"), dr("Login"))
            End While
        Catch ex As Exception
            Throw ex
            recurso.GravarLog(ex.Message)
        End Try
    End Sub

    Private Sub CmdPesquisar_Click(sender As Object, e As EventArgs) Handles CmdPesquisar.Click
        Pesquisar("select * from Cadusuario where nome ='" & TxtNome.Text & "'")
    End Sub

    Private Sub DtgPesq_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgPesq.CellContentClick

    End Sub

    Private Sub DtgPesq_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgPesq.CellDoubleClick
        Try


            Dim Selecao As DataGridViewSelectedRowCollection = DtgPesq.SelectedRows
            For i As Integer = 0 To Selecao.Count - 1
                Cad_Usuario.id = Selecao(i).Cells(0).Value
                DialogResult = DialogResult.OK
                Me.Close()
            Next
        Catch ex As Exception
            Throw ex
            recurso.GravarLog(ex.Message)
        End Try
    End Sub
End Class