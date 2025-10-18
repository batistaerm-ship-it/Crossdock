Imports System.Data.SqlClient

Public Class Grav_agenda
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos

    Public Property Motorista As String
    Public Property Agenda As Date
    Public Property previsao As Date
    Public Property Volume As String
    Public Property IdOrdem As Integer
    Public Property Veiculo As String
    Public Property atividade As String
    Public Property idsepara As Integer
    Public Property cliente As String
    Public Property doca As String
    Public Property IdUsuarioInicial As Integer
    Public Property idusuariofinal As Integer
    Public Property Situacao As Integer = 0
    Public Property obs As String
    Public Function GRAVAR(ByVal Id As Integer) As Integer
        Dim retorno As Integer
        Try
            If Id = 0 Then

                sql = " insert into CadAgenda ("
                sqltemp = " ) values ( "

                If Not IsNothing(Motorista) Then
                    sql += "Motorista"
                    sqltemp += "@Motorista"
                    Par.Add(New SqlParameter("@Motorista", Motorista))
                End If
                If Not IsNothing(Volume) Then
                    sql += ", Volume"
                    sqltemp += ", @Volume"
                    Par.Add(New SqlParameter("@Volume", Volume))
                End If
                If Not IsNothing(Veiculo) Then
                    sql += ", Veiculo"
                    sqltemp += ", @Veiculo"
                    Par.Add(New SqlParameter("@Veiculo", Veiculo))
                End If
                If Not IsNothing(atividade) Then
                    sql += ", atividade"
                    sqltemp += ", @atividade"
                    Par.Add(New SqlParameter("@atividade", atividade))
                End If
                If Not IsNothing(doca) Then
                    sql += ", doca"
                    sqltemp += ", @doca"
                    Par.Add(New SqlParameter("@doca", doca))
                End If
                If Not IsNothing(obs) Then
                    sql += ", obs"
                    sqltemp += ", @obs"
                    Par.Add(New SqlParameter("@obs", obs))
                End If
                If Not IsNothing(cliente) Then
                    sql += ", cliente"
                    sqltemp += ", @cliente"
                    Par.Add(New SqlParameter("@cliente", cliente))
                End If
                sql += ", idusuario, situacao"
                sqltemp += ", @Idusuario, @situacao"
                Par.Add(New SqlParameter("@Idusuario", Form1.idusuario))
                Par.Add(New SqlParameter("@situacao", Situacao))
                If previsao <= "1/1/2000 12:00:00 AM" And Agenda <= "1/1/2000 12:00:00 AM" Then
                    sql += ", previsao"
                    sqltemp += ", @previsao"
                    Par.Add(New SqlParameter("@previsao", DateTime.Now))
                ElseIf previsao <= "1/1/2000 12:00:00 AM" And Agenda > "1/1/2000 12:00:00 AM" Then
                    sql += ", previsao"
                    sqltemp += ", @previsao"
                    Par.Add(New SqlParameter("@previsao", Agenda))
                ElseIf previsao > "1/1/2000 12:00:00 AM" Then
                    sql += ", previsao"
                    sqltemp += ", @previsao"
                    Par.Add(New SqlParameter("@previsao", previsao))
                End If
                If Agenda <= "1/1/2000 12:00:00 AM" Then
                    sql += ", Agenda"
                    sqltemp += ", @Agenda"
                    Par.Add(New SqlParameter("@Agenda", DateTime.Now))
                Else
                    sql += ", Agenda"
                    sqltemp += ", @Agenda"
                    Par.Add(New SqlParameter("@Agenda", Agenda))
                End If
                If idsepara > 0 Then
                    sql += ", idsepara"
                    sqltemp += ", @idsepara"
                    Par.Add(New SqlParameter("@idsepara", idsepara))
                End If
                sql += sqltemp & ") SELECT SCOPE_IDENTITY()"
                retorno = sqlcomm.SqlComandoRetorno(sql, Par)

            Else
                sql = " update CadAgenda set "
                If Not IsNothing(Motorista) Then
                    sql += "Motorista = @Motorista"
                    Par.Add(New SqlParameter("@Motorista", Motorista))
                End If
                If Not IsNothing(Volume) Then
                    sql += ", Volume = @Volume"
                    Par.Add(New SqlParameter("@Volume", Volume))
                End If
                If Not IsNothing(atividade) Then
                    sql += ", atividade = @atividade"

                    Par.Add(New SqlParameter("@atividade", atividade))
                End If
                If Not IsNothing(Veiculo) Then
                    sql += ", Veiculo=@Veiculo"

                    Par.Add(New SqlParameter("@Veiculo", Veiculo))
                End If
                If Not IsNothing(cliente) Then
                    sql += ", cliente = @cliente"
                    Par.Add(New SqlParameter("@cliente", cliente))
                End If
                If Not IsNothing(doca) Then
                    sql += ", doca = @doca"

                    Par.Add(New SqlParameter("@doca", doca))
                End If
                If Agenda > "1/1/2000 12:00:00 AM" Then
                    sql += ", Agenda = @Agenda"
                    Par.Add(New SqlParameter("@Agenda", Agenda))
                End If
                If previsao > "1/1/2000 12:00:00 AM" Then
                    sql += ", previsao = @previsao"
                    Par.Add(New SqlParameter("@previsao", previsao))
                End If
                If idsepara > 0 Then
                        sql += ", idsepara = @idsepara"

                        Par.Add(New SqlParameter("@idsepara", idsepara))
                    End If

                    sql += "  where id=@id"
                    Par.Add(New SqlParameter("@id", Id))
                sqlcomm.SqlComando(sql, Par)
                retorno = Id
            End If
                Return retorno
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
    End Function
    Public Sub Inicio(ByVal id As Integer)
        Try
            If id > 0 Then
                sql = " update CadAgenda set "

                sql += "Situacao = @Situacao, IdUsuarioInicial=@IdUsuarioInicial"
                Par.Add(New SqlParameter("@IdUsuarioInicial", Form1.idusuario))
                Par.Add(New SqlParameter("@Situacao", Situacao))
                sql += ", datainicial = @datainicial"
                Par.Add(New SqlParameter("@datainicial", DateTime.Now))
                sql += "  where id=@id"
                Par.Add(New SqlParameter("@id", id))
                sqlcomm.SqlComando(sql, Par)
            End If
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
    End Sub
    Public Sub Final(ByVal id As Integer)
        Try
            sql = " update CadAgenda set "

            sql += "Situacao = @Situacao , idusuariofinal=@idusuariofinal"
            Par.Add(New SqlParameter("@Situacao", Situacao))
            Par.Add(New SqlParameter("@idusuariofinal", idusuariofinal))
            sql += ", Datafinal = @Datafinal"
            Par.Add(New SqlParameter("@Datafinal", DateTime.Now))
            sql += "  where id=@id"
            Par.Add(New SqlParameter("@id", id))
            sqlcomm.SqlComando(sql, Par)
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
    End Sub

    Public Function CriagendamentoPelaOrdem(ByVal IdOrdem_ As String) As Boolean
        Dim retorno As Boolean = False
        Dim dr As IDataReader
        Try
            sql = "select TOP 1  a.motorista,a.agendamento,a.total,b.cliente, a.Obs from CadOrd a join CadNota b  on b.NOrdem=a.id where a.id='" & IdOrdem_ & "'"
            dr = sqlcomm.RetornaDataRader(sql, Par)
            While dr.Read
                If Not IsDBNull(dr("motorista")) Then Motorista = dr("motorista")
                If Not IsDBNull(dr("agendamento")) Then Agenda = dr("agendamento")

                If Not IsDBNull(dr("total")) Then Volume = dr("total")
                If Not IsDBNull(dr("cliente")) Then cliente = dr("cliente")
                If Not IsDBNull(dr("Obs")) Then obs = dr("Obs")
            End While
            IdOrdem = IdOrdem_
            If GRAVAR(0) > 0 Then
                retorno = True
            Else
                retorno = False
            End If

            Return retorno
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try

    End Function
End Class
