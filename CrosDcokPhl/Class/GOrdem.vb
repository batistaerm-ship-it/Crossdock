Imports System.Data.SqlClient

Public Class GOrdem
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos

    Public Property Nota As String
    Public Property Cliente As String
    Public Property Motorista As String
    Public Property Agendamento As Date
    Public Property Qta As Integer
    Public Property obs As String
    Public Property IdsEntrada As Integer()
    Public Property idOrd As Integer
    Public Property total As Integer
    Public Property Inicializado As Boolean = False
    Public Property finalizado As Boolean = False
    Public Property liberado As Boolean = False

    Public Function gravarOrd() As Integer
        Dim retorno As Integer
        Try

            sql = " insert into CadOrd ("
            sqltemp = " ) values ( "
            If Not IsNothing(Cliente) Then
                sql += "Cliente"
                sqltemp += "@Cliente"
                Par.Add(New SqlParameter("@Cliente", Cliente))
            End If
            If Not IsNothing(Motorista) Then
                sql += ", Motorista"
                sqltemp += ", @Motorista"
                Par.Add(New SqlParameter("@Motorista", Motorista))
            End If
            sql += ", Agendamento, Inicializado, finalizado"
            sqltemp += ", @Agendamento, @Inicializado, @finalizado"
            Par.Add(New SqlParameter("@Agendamento", Agendamento))
            Par.Add(New SqlParameter("@Inicializado", Inicializado))
            Par.Add(New SqlParameter("@finalizado", finalizado))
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
            sql += "Inicializado = @Inicializado,liberado =@liberado"
            Par.Add(New SqlParameter("@Inicializado", Inicializado))
            Par.Add(New SqlParameter("@liberado", liberado))
            If finalizado = True Then
                sql += ", finalizado=@finalizado"
                Par.Add(New SqlParameter("@finalizado", finalizado))
                sql += "  where id=@id and liberado='true'"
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
End Class
