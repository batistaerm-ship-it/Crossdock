Imports System.Data.SqlClient

Public Class usuario
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos

    Public Property nome As String
    Public Property datas As Date = DateTime.Now
    Public Property cpf As String
    Public Property login As String
    Public Property senha As String
    Public Function GRAVAR(ByVal Id As Integer) As Integer
        Dim retorno As Integer = Id
        Try
            If Id = 0 Then

                sql = " insert into Cadusuario ("
                sqltemp = " ) values ( "

                If Not IsNothing(nome) Then
                    sql += "nome"
                    sqltemp += "@nome"
                    Par.Add(New SqlParameter("@nome", nome))
                End If
                If Not IsNothing(cpf) Then
                    sql += ", cpf"
                    sqltemp += ", @cpf"
                    Par.Add(New SqlParameter("@cpf", cpf))
                End If
                sql += ", datas"
                sqltemp += ", @datas"
                Par.Add(New SqlParameter("@datas", datas))
                If Not IsNothing(login) Then
                    sql += ", login"
                    sqltemp += ", @login"
                    Par.Add(New SqlParameter("@login", login))
                End If
                If Not IsNothing(senha) Then
                    sql += ", senha"
                    sqltemp += ", @senha"
                    Par.Add(New SqlParameter("@senha", senha))
                End If

                sql += sqltemp & ") SELECT SCOPE_IDENTITY()"
                retorno = sqlcomm.SqlComandoRetorno(sql, Par)

            Else
                sql = " update Cadusuario set "
                If Not IsNothing(nome) Then
                    sql += "nome = @nome"
                    Par.Add(New SqlParameter("@nome", nome))
                End If
                If Not IsNothing(cpf) Then
                    sql += ", cpf = @cpf"
                    Par.Add(New SqlParameter("@cpf", cpf))
                End If
                sql += ", datas = @datas"
                Par.Add(New SqlParameter("@datas", datas))
                If Not IsNothing(login) Then
                    sql += ", login =@login"
                    Par.Add(New SqlParameter("@login", login))
                End If
                If Not IsNothing(senha) Then
                    sql += ", senha = @senha"
                    Par.Add(New SqlParameter("@senha", senha))
                End If

                sql += "  where id=@id"
                Par.Add(New SqlParameter("@id", Id))
                sqlcomm.SqlComando(sql, Par)
            End If
            Return retorno
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
    End Function
End Class
