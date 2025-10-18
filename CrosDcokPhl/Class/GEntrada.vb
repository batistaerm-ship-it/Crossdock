Imports System.Data.SqlClient



Public Class GEntrada
#Region "Situação"
    '1 - entrada
    '2 - aguardando Separação
    '3 - em separação
    '4 - finalizado
#End Region
    ' NOrdem  colocar o numero da ordem gerada
    ' Nfinal  colocar o numero da finalização

    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private dr As IDataReader
    Public Property nota As String
    Public Property Cliente As String
    Public Property Endereco As String
    Public Property Qtd As Integer
    Public Property dataEnt As Date = DateTime.Now
    Public Property Usuario As String
    Public Property HoraFinal As Date = DateTime.Now
    Public Property Situacao As Integer = 0
    Public Property NOrdem As Integer = 0
    Public Property Nfinal As Integer = False

    Public Property ids As New ArrayList
    Public Function gravar(ByVal id As Integer) As Integer
        Dim retorno As Integer
        Try
            If id = 0 Then

                sql = " insert into CadNota ("
                sqltemp = " ) values ( "

                If Not IsNothing(nota) Then
                    sql += "nota"
                    sqltemp += "@nota"
                    Par.Add(New SqlParameter("@nota", nota))
                End If
                If Not IsNothing(Cliente) Then
                    sql += ", Cliente"
                    sqltemp += ", @Cliente"
                    Par.Add(New SqlParameter("@Cliente", Cliente))
                End If
                If Not IsNothing(Endereco) Then
                    sql += ", Endereco"
                    sqltemp += ", @Endereco"
                    Par.Add(New SqlParameter("@Endereco", Endereco))
                End If
                If Not IsNothing(Qtd) Then
                    sql += ", Qtd"
                    sqltemp += ", @Qtd"
                    Par.Add(New SqlParameter("@Qtd", Qtd))
                End If
                If Not IsNothing(dataEnt) Then
                    sql += ", dataAtual"
                    sqltemp += ", @dataAtual"
                    Par.Add(New SqlParameter("@dataAtual", dataEnt))
                End If
                If Not IsNothing(Usuario) Then
                    sql += ", Usuario"
                    sqltemp += ", @Usuario"
                    Par.Add(New SqlParameter("@Usuario", Usuario))
                End If
                sql += ", HoraFinal, Situacao,Nfinal"
                sqltemp += ", @HoraFinal, @Situacao,@Nfinal"
                Par.Add(New SqlParameter("@HoraFinal", HoraFinal))
                Par.Add(New SqlParameter("@Situacao", 1))
                Par.Add(New SqlParameter("@Nfinal", False))
                sql += sqltemp & ") SELECT SCOPE_IDENTITY()"
                retorno = sqlcomm.SqlComandoRetorno(sql, Par)
            Else
                sql = " update CadNota set "
                If Not IsNothing(nota) Then
                    sql += "nota = @nota"
                    Par.Add(New SqlParameter("@nota", nota))
                End If
                If Situacao > 0 Then
                    sql += ", Situacao = @Situacao"
                    Par.Add(New SqlParameter("@Situacao", Situacao))
                End If
                If NOrdem >= 0 Then
                    sql += ", NOrdem = @NOrdem"
                    Par.Add(New SqlParameter("@NOrdem", NOrdem))
                End If

                If Not IsNothing(Cliente) Then
                    sql += ", Cliente = @Cliente"

                    Par.Add(New SqlParameter("@Cliente", Cliente))
                End If
                sql += ", Nfinal = @Nfinal, HoraFinal = @HoraFinal"
                Par.Add(New SqlParameter("@Nfinal", Nfinal))
                Par.Add(New SqlParameter("@HoraFinal", HoraFinal))
                If Not IsNothing(Endereco) Then
                    sql += ", Endereco = @Endereco"
                    Par.Add(New SqlParameter("@Endereco", Endereco))
                End If
                If Qtd > 0 Then
                    sql += ", Qtd = @Qtd"
                    Par.Add(New SqlParameter("@Qtd", Qtd))
                End If
                sql += "  where id=@id"
                Par.Add(New SqlParameter("@id", id))
                sqlcomm.SqlComando(sql, Par)
                retorno = id
            End If

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
        Return retorno
    End Function
    Public Sub atualizarnota(ByVal nota As String, ByVal id As Integer)
        Try
            sql = " update CadNota set "

            If Situacao > 0 Then
                sql += "Situacao = @Situacao"
                Par.Add(New SqlParameter("@Situacao", Situacao))
            End If

            If NOrdem >= 0 Then
                sql += ", NOrdem = @NOrdem"
                Par.Add(New SqlParameter("@NOrdem", NOrdem))
            End If
            sql += ", Nfinal = @Nfinal"
            Par.Add(New SqlParameter("@Nfinal", Nfinal))
            If Not IsNothing(Endereco) Then
                sql += ", Endereco = @Endereco"
                Par.Add(New SqlParameter("@Endereco", Endereco))
            End If
            If Qtd > 0 Then
                sql += ", Qtd = @Qtd"
                Par.Add(New SqlParameter("@Qtd", Qtd))
            End If
            sql += "  where id=@id and nota=@nota"
            Par.Add(New SqlParameter("@id", id))
            Par.Add(New SqlParameter("@nota", nota))
            sqlcomm.SqlComando(sql, Par)

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try

    End Sub
    Public Function Atualizarpelaordem(ByVal IDOrdem As Integer) As Boolean
        Dim retorno As Boolean
        Try
            sql = " update CadNota set "
            sql += " Nfinal = @Nfinal"
            Par.Add(New SqlParameter("@Nfinal", Nfinal))
            If Situacao > 0 Then
                sql += ", Situacao = @Situacao"
                Par.Add(New SqlParameter("@Situacao", Situacao))
            End If



            If Not IsNothing(Endereco) Then
                sql += ", Endereco = @Endereco"
                Par.Add(New SqlParameter("@Endereco", Endereco))
            End If
            If Qtd > 0 Then
                sql += ", Qtd = @Qtd"
                Par.Add(New SqlParameter("@Qtd", Qtd))
            End If
            sql += "  where NOrdem=@NOrdem"
            Par.Add(New SqlParameter("@NOrdem", IDOrdem))
            retorno = sqlcomm.SqlComando(sql, Par)

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
        Return retorno
    End Function
    Public Function AtualizarInfo(ByVal ID As Integer) As Boolean
        Dim retorno As Boolean
        Try
            sql = " update CadNota set "

            If Situacao > 0 Then
                sql += "Situacao = @Situacao"
                Par.Add(New SqlParameter("@Situacao", Situacao))
            End If

            If NOrdem > 0 Then
                sql += ", NOrdem = @NOrdem"
                Par.Add(New SqlParameter("@NOrdem", NOrdem))
            End If
            sql += ", Nfinal = @Nfinal"
            Par.Add(New SqlParameter("@Nfinal", Nfinal))
            If Not IsNothing(Endereco) Then
                sql += ", Endereco = @Endereco"
                Par.Add(New SqlParameter("@Endereco", Endereco))
            End If
            If Qtd > 0 Then
                sql += ", Qtd = @Qtd"
                Par.Add(New SqlParameter("@Qtd", Qtd))
            End If
            sql += "  where id=@id"
            Par.Add(New SqlParameter("@id", ID))
            retorno = sqlcomm.SqlComando(sql, Par)

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
        Return retorno
    End Function
    Public Sub excluirOrdem(ByVal ID As Integer)

        Try
            sql = " update CadNota set "


            sql += "Situacao = @Situacao"
            Par.Add(New SqlParameter("@Situacao", 1))



            sql += ", NOrdem = @NOrdem"
            Par.Add(New SqlParameter("@NOrdem", 0))

            sql += ", Nfinal = @Nfinal"
            Par.Add(New SqlParameter("@Nfinal", False))
            Par.Add(New SqlParameter("@NOrde", ID))
            sql += "  where NOrdem=@NOrde"

            sqlcomm.SqlComando(sql, Par)

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try

    End Sub
    Public Function PesquisaNotas(ByVal nota As String) As String
        Dim RETORNO As String = "Nota não armazernada"
        Try


            sql = "select * from CadNota where nota ='" & nota & "'"
            dr = sqlcomm.RetornaDataRader(sql, Par)

            While dr.Read
                If dr("Situacao") = 1 Then
                    Qtd += dr("qtd")
                    If Not IsDBNull(("Cliente")) Then Cliente = dr("Cliente")
                    ids.Add(dr("id"))
                    RETORNO = Nothing

                ElseIf dr("Nfinal") = True Then
                    RETORNO = "Nota ja Finalizada"
                Else
                    RETORNO = "Nota ja em processo de separação"
                End If
            End While

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try
        Return RETORNO
    End Function
    Public Sub PesquisaNotasPesquisa(ByVal nota As String)

        Try


            sql = "select * from CadNota where nota ='" & nota & "'"
            dr = sqlcomm.RetornaDataRader(sql, Par)

            While dr.Read
                Qtd += dr("qtd")
                    If Not IsDBNull(("Cliente")) Then Cliente = dr("Cliente")
                ids.Add(dr("id"))
            End While

        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try

    End Sub
End Class
