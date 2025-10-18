Imports System.Data.SqlClient


Public Class Auditoria
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Public Property Idusuario As Integer = Form1.idusuario
    Public Property usuario As String = Form1.usuario
    Public Property modulo As String
    Public Property idIten As Integer
    Public Property data As Date = DateTime.Now
    Public Property Obs As String

    Public Sub Gravar()
        Try

            sql = " insert into auditoria ("
            sqltemp = " ) values ( "
            If Not IsNothing(Idusuario) Then
                sql += "Idusuario"
                sqltemp += "@Idusuario"
                Par.Add(New SqlParameter("@Idusuario", Idusuario))
            End If
            If Not IsNothing(usuario) Then
                sql += ", usuario"
                sqltemp += ", @usuario"
                Par.Add(New SqlParameter("@usuario", usuario))
            End If
            If Not IsNothing(modulo) Then
                sql += ", modulo"
                sqltemp += ", @modulo"
                Par.Add(New SqlParameter("@modulo", modulo))
            End If
            If idIten > 0 Then
                sql += ", idItem"
                sqltemp += ", @idItem"
                Par.Add(New SqlParameter("@idItem", idIten))
            End If

            If Not IsNothing(Obs) Then
                sql += ", Obs"
                sqltemp += ", @Obs"
                Par.Add(New SqlParameter("@Obs", Obs))
            End If
            sql += ", data"
            sqltemp += ", @data"
            Par.Add(New SqlParameter("@data", data))

            sql += sqltemp & ")"
            sqlcomm.SqlComando(sql, Par)
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
    End Sub

End Class
