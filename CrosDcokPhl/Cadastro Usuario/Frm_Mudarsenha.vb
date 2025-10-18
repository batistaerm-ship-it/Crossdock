Imports System.Data.SqlClient

Public Class Frm_Mudarsenha
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private Sub Frm_Mudarsenha_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        sql = "select * from Cadusuario where id='" & Form1.idusuario & "'"
        ds = sqlcomm.RetornaDataSet(sql, Par)
        Label1.Text = ds.Tables(0).Rows.Item(0).Item(4).ToString
    End Sub

    Private Sub CmdAdd_Click(sender As Object, e As EventArgs) Handles CmdAdd.Click
        Try


            Dim gs As New usuario
            recurso.CodigoEncrypt("16^32 = 3,4028236692093846346337460743177e+38")
            If txtsenha.Text = txtconfi.Text Then
                gs.senha = recurso.EncryptData(txtsenha.Text)
            Else
                EPSenha.SetError(txtsenha, "Senha Não São Iguais")
                txtsenha.Focus()
                Exit Sub
            End If
            gs.GRAVAR(Form1.idusuario)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub
End Class