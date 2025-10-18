Imports System.Data.SqlClient

Public Class Frm_Separador
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private ds As New DataSet
    Private Sub Frm_Separador_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try


            sql = "select * from Cadusuario"
        ds = sqlcomm.RetornaDataSet(sql, Par)
            CMB_Separador.DisplayMember = "Nome"
            CMB_Separador.ValueMember = "ID"
            CMB_Separador.DataSource = ds.Tables(0)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DialogResult = DialogResult.OK
        Frm_SaidaOrd.separador = CMB_Separador.Text
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class