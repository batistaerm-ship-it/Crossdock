Imports System.Data.SqlClient

Public Class FrmPesquisaC

    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private Sub FrmPesquisaC_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Pesquisa("select * from empresa")

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub
    Private Sub Pesquisa(ByVal Sql As String)
        Try
            Dim dr As IDataReader
            DtgCliente.Rows.Clear()
            If Not IsNothing(Sql) Then
                dr = sqlcomm.RetornaDataRader(Sql, Par)
                While dr.Read
                    DtgCliente.Rows.Add(dr("id"), dr("razao"), dr("fantasia"), dr("cnpj"), dr("cep"))
                End While
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try

    End Sub

    Private Sub CmdPesquisa_Click(sender As Object, e As EventArgs) Handles CmdPesquisa.Click
        If TxtRazao.TextLength > 0 And TxtCnpj.TextLength > 0 Then
            Pesquisa("select * from empresa where razao like '%" & TxtRazao.Text & "%' AND cnpj like '% " & TxtCnpj.Text & "%'")

        ElseIf TxtRazao.TextLength > 0 And TxtCnpj.TextLength = 0 Then
            Pesquisa("select * from empresa where razao like '%" & TxtRazao.Text & "%'")

        ElseIf TxtRazao.TextLength = 0 And TxtCnpj.TextLength > 0 Then
            Pesquisa("select * from empresa where cnpj like '%" & TxtCnpj.Text & "%'")

        End If
    End Sub

    Private Sub DtgCliente_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DtgCliente.CellMouseDoubleClick
        Try
            Dim Selecao As DataGridViewSelectedRowCollection = DtgCliente.SelectedRows
            For i As Integer = 0 To Selecao.Count - 1
                Cad_Cliente.id = Selecao(i).Cells(0).Value
                DialogResult = DialogResult.OK
            Next

        Catch ex As Exception
            Throw ex
            recurso.GravarLog(ex.Message)
        End Try
    End Sub

    Private Sub DtgCliente_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgCliente.CellContentClick

    End Sub
End Class