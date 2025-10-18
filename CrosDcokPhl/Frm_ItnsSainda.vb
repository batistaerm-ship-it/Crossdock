Imports System.Data.SqlClient

Public Class Frm_ItnsSainda
    Public idordem As Integer
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private dr As IDataReader
    Private Sub Frm_ItnsSainda_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LBEnd.Items.Clear()
            sql = "select DISTINCT nota from CadNota where NOrdem='" & idordem & "' and Nfinal='false'"
            dr = sqlcomm.RetornaDataRader(sql, Par)
            While dr.Read
                LBEnd.Items.Add(dr("nota"))
            End While
        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub LBEnd_MouseClick(sender As Object, e As MouseEventArgs) Handles LBEnd.MouseClick
        pesqnotas()
    End Sub
    Private Sub pesqnotas()
        Try
            DtgInfo.Rows.Clear()
            sql = "select * from CadNota where nota='" & LBEnd.SelectedItem & "'"
            dr = sqlcomm.RetornaDataRader(sql, Par)
            While dr.Read
                DtgInfo.Rows.Add(dr("endereco"), dr("Qtd"), False, dr("id"))
            End While
        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub
    Private Sub CmdNovo_Click(sender As Object, e As EventArgs) Handles CmdNovo.Click
        Try
            Dim ge As New GEntrada

            For Each row As DataGridViewRow In DtgInfo.Rows
                If row.Cells(2).Value = True Then
                    ge.Situacao = 4
                    ge.Nfinal = True
                    ge.AtualizarInfo(row.Cells(3).Value)
                End If
            Next
            LBEnd.Items.Clear()
            DtgInfo.Rows.Clear()
            pesqnotas()
        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub LBEnd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LBEnd.SelectedIndexChanged

    End Sub

    Private Sub Frm_ItnsSainda_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Dim go As New GOrdem
        If LBEnd.Items.Count <= 0 Then
            go.Inicializado = True
            go.finalizado = False
            go.Alterar(idordem)
        End If
    End Sub
End Class