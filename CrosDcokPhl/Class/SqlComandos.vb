Imports System.Data.SqlClient
Public Class SqlComandos
    Public id As Integer
#Region "Funçoes"
    Public Function SqlComando(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As Boolean
        Dim Retorno As Boolean = True
        Dim Banco As New DataAcess
        Try
            Retorno = Banco.ExecuteQuery(Sql, Parametros)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        Finally
            Banco.CloseConection()
            Parametros.Clear()
        End Try
        Return Retorno
    End Function
    Public Function SqlComandoRetorno(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As Integer
        Dim Retorno As Integer
        Dim Banco As New DataAcess
        Try
            Retorno = Banco.ExecuteQueryRetorno(Sql, Parametros)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        Finally
            Banco.CloseConection()
            Parametros.Clear()
        End Try
        Return Retorno
    End Function
    Public Function SqlExistente(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As Boolean
        Dim ds As DataSet
        Dim banco As New DataAcess
        Dim Verifique As Boolean
        Try
            ds = banco.Executedataset(Sql, Parametros)
            If ds.Tables(0).Rows.Count = 0 Then
                Verifique = False
            Else
                Verifique = True
                id = ds.Tables(0).Rows.Item(0).Item(0).ToString
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        Finally
            Parametros.Clear()
        End Try
        Return Verifique
    End Function
    Public Function verificarConexao() As Boolean
        Dim retorno As Boolean
        Dim banco As New DataAcess
        Try
            retorno = banco.VeirificaConection

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        Finally

        End Try
        Return retorno
    End Function
    Public Function RetornaDataSet(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As DataSet
        Dim ds As DataSet
        Dim banco As New DataAcess
        Try
            ds = banco.Executedataset(Sql, Parametros)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        Finally
            Parametros.Clear()
        End Try
        Return ds
    End Function
    Public Function RetornaDataRader(ByVal Sql As String, ByVal Parametros As List(Of SqlParameter)) As IDataReader
        Dim dr As IDataReader
        Dim Banco As New DataAcess
        Try
            dr = Banco.ExecuteDataReder(Sql, Parametros)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        Finally
            Parametros.Clear()
        End Try
        Return dr
    End Function

    Public Function VerificarTb(ByVal NomeTabela As String, ByVal Parametros As List(Of SqlParameter)) As Boolean
        Dim sql As String
        Dim Banco As New DataAcess
        Dim ds As DataSet
        Dim retorno As Boolean

        sql = "SELECT * FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME = N'" & NomeTabela & "'"
        Try
            ds = Banco.Executedataset(sql, Parametros)
            If ds.Tables(0).Rows.Count = 0 Then
                retorno = False
            Else
                retorno = True
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        Finally
            Banco.CloseConection()
            Parametros.Clear()

        End Try
        Return retorno
    End Function
#End Region
End Class
