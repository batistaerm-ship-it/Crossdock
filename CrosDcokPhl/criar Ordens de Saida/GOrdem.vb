Imports System.Data.SqlClient

Public Class GOrdem
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos

    Public Property Nota As String

    Public Property Motorista As String
    Public Property Agendamento As Date
    Public Property Qta As Integer
    Public Property separador As String
    Public Property obs As String
    Public Property IdsEntrada As Integer()
    Public Property idOrd As Integer
    Public Property total As Integer
    Public Property DataInicial As DateTime
    Public Property DataFinal As DateTime
    Public Property Inicializado As Boolean = False
    Public Property finalizado As Boolean = False
    Public Property inconsistencia As Boolean = False


    Public Function gravarOrd() As Integer
        Dim retorno As Integer
        Try

            sql = " insert into CadOrd ("
            sqltemp = " ) values ( "
            sql += "Agendamento, Inicializado, finalizado, Incon"
            sqltemp += "@Agendamento, @Inicializado, @finalizado, @Incon"
            Par.Add(New SqlParameter("@Agendamento", Agendamento))
            Par.Add(New SqlParameter("@Inicializado", Inicializado))
            Par.Add(New SqlParameter("@finalizado", finalizado))
            Par.Add(New SqlParameter("@Incon", inconsistencia))
            If Not IsNothing(Motorista) Then
                sql += ", Motorista"
                sqltemp += ", @Motorista"
                Par.Add(New SqlParameter("@Motorista", Motorista))
            End If

            If Not IsNothing(obs) Then
                sql += ", obs"
                sqltemp += ", @obs"
                Par.Add(New SqlParameter("@obs", obs))
            End If
            If Not IsNothing(total) Then
                sql += ", total"
                sqltemp += ", @total"
                Par.Add(New SqlParameter("@total", total))
            End If
            sql += sqltemp & ") SELECT SCOPE_IDENTITY()"
            retorno = sqlcomm.SqlComandoRetorno(sql, Par)
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
        Return retorno
    End Function
    Public Function Alterar(ByVal ID As Integer) As Boolean
        Dim retorno As Boolean
        Try
            sql = " update CadOrd set "
            sql += "Inicializado = @Inicializado"
            Par.Add(New SqlParameter("@Inicializado", Inicializado))

            If Not IsNothing(separador) Then
                sql += ", separador = @separador"
                Par.Add(New SqlParameter("@separador", separador))
            End If

            sql += ", Incon = @Incon"
            Par.Add(New SqlParameter("@Incon", inconsistencia))
            If finalizado = True Then
                sql += ", finalizado=@finalizado"
                Par.Add(New SqlParameter("@finalizado", finalizado))
                sql += "  where id=@id"
                Par.Add(New SqlParameter("@id", ID))
                retorno = sqlcomm.SqlComando(sql, Par)
            Else
                sql += "  where id=@id"
                Par.Add(New SqlParameter("@id", ID))
                retorno = sqlcomm.SqlComando(sql, Par)
            End If


        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
        Return retorno
    End Function
    Public Sub aalterarord(ByVal idOrd As Integer)
        Try


            sql = " update CadOrd set "
            sql += "Agendamento = @Agendamento, Inicializado = @Inicializado, finalizado = @finalizado"
            Par.Add(New SqlParameter("@Agendamento", Agendamento))
            Par.Add(New SqlParameter("@Inicializado", Inicializado))
            Par.Add(New SqlParameter("@finalizado", finalizado))
            If Not IsNothing(Motorista) Then
                sql += ", Motorista = @Motorista"
                Par.Add(New SqlParameter("@Motorista", Motorista))
            End If
            If Not IsNothing(total) Then
                sql += ", total = @total"
                Par.Add(New SqlParameter("@total", total))
            End If
            If Not IsNothing(obs) Then
                sql += ", obs = @obs"
                Par.Add(New SqlParameter("@obs", obs))
            End If
            sql += "  where id=@id"
            Par.Add(New SqlParameter("@id", idOrd))
            sqlcomm.SqlComando(sql, Par)

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
    End Sub
End Class
