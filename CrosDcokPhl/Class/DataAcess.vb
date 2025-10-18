Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.Security.Policy

Public Class DataAcess
    Private conexao As SqlConnection
    Private comando As SqlCommand
    Private conexaooldb As OleDbConnection
    Private comandooldb As OleDbCommand
    Private Da As SqlDataAdapter
    Private Dr As SqlDataReader
    Private droldb As OleDbDataReader

    Public caminho As String
    Public Banco As String
    Dim User As String
    Dim senha As String
    Dim metodo As Integer
    Dim ds As New DataSet("Config")
    Dim recurso As New Recursos

#Region "Função"
    Public Function VerificarBanco() As Boolean
        Dim retorno As Boolean = True

        Try
            If Ler() = True Then
                retorno = VeirificaConection()
            Else
                retorno = False
            End If
            Return retorno
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Function
    Public Function Ler() As Boolean
        Dim retorno As Boolean = True
        Try

            recurso.CodigoEncrypt("16^32 = 3,4028236692093846346337460743177e+38")

            Dim LocalSave As String = My.Application.Info.DirectoryPath
            ds.ReadXml(LocalSave & "\Config.sco")
            For Each tb As DataTable In ds.Tables
                For Each dados As DataRow In tb.Rows
                    If tb.TableName = "Sql" Then
                        metodo = dados("Metodo")
                        caminho = dados("Caminho")
                        Banco = dados("Banco")
                        User = dados("User")
                        senha = dados("Senha")
                    End If
                Next
            Next
            If User = "1" And recurso.DecryptData(senha) = "novo" Then
                retorno = False
            End If

        Catch ex As Exception
            Exit Function

        End Try
        Return retorno
    End Function
    Public Sub New()
        If Ler() = True Then
            If caminho = Nothing Then
                Exit Sub
            ElseIf senha.Length > 1 Then


                senha = recurso.DecryptData(senha)
            End If
            If metodo = 0 Then
                caminho = "server=" & caminho
                Banco = ";Database=" & Banco
                User = ";User Id=" & User
                senha = ";pwd=" & senha
                caminho = caminho & Banco & User & senha
            ElseIf metodo = 1 Then
                caminho = "server=" & caminho
                Banco = ";Database=" & Banco
                User = ";Trusted_Connection=yes"
                caminho = caminho & Banco & User
            End If
            ' caminho = caminho & Banco & User & senha
            conexao = New SqlConnection(caminho)
            'conexao = New SqlConnection("Server=NOTE-ROGERIO\SQLEXPRESS;Database=Tecnologia;Trusted_Connection=yes")
        End If
    End Sub
    Public Sub CloseConection()
        Try

            If IsNothing(conexao) Then
                If conexao.State = ConnectionState.Open Then
                    conexao.Close()
                End If
            End If
        Catch ex As Exception

            Throw ex
        End Try
    End Sub
    Public Function VeirificaConection() As Boolean
        Dim retorno As Boolean
        Try
            conexao.Open()

            If conexao.State = ConnectionState.Open Then
                retorno = True
            Else
                retorno = False
            End If

        Catch ex As Exception
            retorno = False
        End Try
        Return retorno
    End Function
    Public Function ExecuteProcedure(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As Boolean
        Dim retorno As Boolean = True
        Try
            comando = New SqlCommand(Sql, conexao)
            For Each p As SqlParameter In Parametros
                comando.Parameters.Add(p)
            Next
            comando.CommandType = CommandType.StoredProcedure
            conexao.Open()
            comando.ExecuteNonQuery()
        Catch ex As Exception
            retorno = 0
            Throw ex
        Finally
            conexao.Close()
            comando = Nothing
        End Try
        Return retorno
    End Function
    Public Function ExecuteQuery(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As Boolean
        Dim retorno As Boolean = True
        Try
            comando = New SqlCommand(Sql, conexao)
            For Each p As SqlParameter In Parametros
                comando.Parameters.Add(p)
            Next
            conexao.Open()
            retorno = comando.ExecuteNonQuery()

        Catch ex As Exception
            retorno = 0
            Throw ex
        Finally
            conexao.Close()
            comando = Nothing
        End Try
        Return retorno
    End Function
    Public Function ExecuteQueryRetorno(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As Integer
        Dim retorno As Integer
        Try
            comando = New SqlCommand(Sql, conexao)
            For Each p As SqlParameter In Parametros
                comando.Parameters.Add(p)
            Next
            conexao.Open()
            ' comando.ExecuteNonQuery()
            retorno = Convert.ToInt32(comando.ExecuteScalar())
        Catch ex As Exception
            retorno = False
            Throw ex
        Finally
            comando = Nothing
        End Try
        Return retorno
    End Function
    Public Function ExecuteQueryRetornoV(ByVal Sql As String) As Boolean
        Dim retorno As Boolean
        Try
            comando = New SqlCommand(Sql, conexao)
            conexao.Open()
            ' comando.ExecuteNonQuery()
            retorno = Convert.ToInt32(comando.ExecuteScalar())
        Catch ex As Exception
            retorno = False
            Throw ex
        Finally
            comando = Nothing
        End Try
        Return retorno
    End Function

    Public Function Executedataset(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As DataSet
        Dim ds As New DataSet
        Try
            comando = New SqlCommand(Sql, conexao)
            For Each p As SqlParameter In Parametros
                comando.Parameters.Add(p)
            Next
            conexao.Open()
            Da = New SqlDataAdapter(comando)
            Da.Fill(ds)
        Catch ex As Exception
            Throw ex
        Finally
            comando = Nothing
        End Try
        Return ds
    End Function
    Public Function ExecuteDataReder(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As IDataReader
        Try
            If IsNothing(conexao) Then
                comando = Nothing
                Exit Function
            End If
            comando = New SqlCommand(Sql, conexao)
            For Each p As SqlParameter In Parametros
                comando.Parameters.Add(p)
            Next
            conexao.Open()
            Dr = comando.ExecuteReader
        Catch ex As Exception
            Throw ex
        Finally
            comando = Nothing
        End Try
        Return Dr
    End Function
#End Region
#Region "OLDB"
    Public Function ExecuteQueryOldb(ByVal Sql As String, ByVal Parametros As List(Of OleDbParameter), ByVal caminhoold As String) As Boolean
        Dim retorno As Boolean = True
        Dim stcr = "provider=microsoft.ace.oledb.12.0 data source= " & caminhoold & "extended properties=""excel 12.0;hdr=yes;imex=0"""
        conexaooldb = New OleDbConnection(stcr)
        Try
            comandooldb = New OleDbCommand(Sql, conexaooldb)
            For Each p As OleDbParameter In Parametros
                comandooldb.Parameters.Add(p)
            Next
            conexaooldb.Open()
            retorno = comandooldb.ExecuteNonQuery()

        Catch ex As Exception
            retorno = 0
            Throw ex
        Finally
            conexaooldb.Close()
            comandooldb = Nothing
        End Try
        Return retorno
    End Function

    Public Function ExecuteDataRederOldb(ByVal Sql As String, ByVal Parametros As List(Of OleDbParameter), ByVal caminhoold As String) As OleDbDataReader
        Try
            Dim stcr = "provider=Microsoft.ACE.OLEDB.12.0;data source=" & caminhoold & ";extended properties=""excel 12.0;HDR=Yes;IMEX=0"""
            conexaooldb = New OleDbConnection(stcr)
            If IsNothing(conexaooldb) Then
                comandooldb = Nothing
                Exit Function
            End If
            comandooldb = New OleDbCommand(Sql, conexaooldb)
            For Each p As OleDbParameter In Parametros
                comandooldb.Parameters.Add(p)
            Next
            conexaooldb.Open()
            droldb = comandooldb.ExecuteReader
        Catch ex As Exception
            Throw ex
        Finally
            comandooldb = Nothing
        End Try
        Return droldb
    End Function

#End Region
End Class
