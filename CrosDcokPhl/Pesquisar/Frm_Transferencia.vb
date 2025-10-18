Imports System.Data.SqlClient

Public Class Frm_Transferencia
    Public id As Integer
    Dim sql As String
    Dim sqlcomm As New SqlComandos
    Dim recurso As New Recursos
    Private Par As New List(Of SqlParameter)
    Private situacao As Integer
    Private Sub Frm_Transferencia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        sql = "select * from CadNota where id='" & id & "'"
        ds = sqlcomm.RetornaDataSet(sql, Par)
        txtnota.Text = ds.Tables(0).Rows.Item(0).Item(1).ToString
        txtend.Text = ds.Tables(0).Rows.Item(0).Item(3).ToString
        txtqtd.Text = ds.Tables(0).Rows.Item(0).Item(4).ToString
        situacao = ds.Tables(0).Rows.Item(0).Item(7).ToString
        txtnotam.Text = txtnota.Text
        txtendm.Clear()
        txtqtdm.Clear()
        TxtObs.Clear()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim gen As New GEntrada
        Dim at As New Auditoria
        If TxtObs.TextLength <= 2 Then
            MsgBox("Não é possivel fazer alterações sem uma um motivo na Observações", MsgBoxStyle.Critical, "Score Tecnologia")
            Exit Sub
        End If
        gen.Situacao = situacao
        If txtendm.TextLength > 0 Then
            gen.Endereco = txtendm.Text
        Else
            gen.Endereco = Nothing
        End If

        If Not IsNothing(txtqtdm.Text) Then
            If txtqtdm.TextLength > 0 Then
                gen.Qtd = txtqtdm.Text
            End If
        End If
            If gen.AtualizarInfo(id) Then
            at.modulo = "EP"
            at.idIten = id

            at.Obs = TxtObs.Text
            at.Gravar()
            MsgBox("Modificações feitas com exito", MsgBoxStyle.Information, "Score Tecnologia")
            txtendm.Clear()
            txtqtd.Clear()

            Me.Close()
        End If
    End Sub

    Private Sub cmdFechar_Click(sender As Object, e As EventArgs) Handles cmdFechar.Click
        Me.Close()
    End Sub
End Class