Imports System.Data.SqlClient

Public Class PesqOrdCliente
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos

    Public Property Nota As String
    Public Property Cliente As String
    Public Property Motorista As String
    Public Property separador As String
    Public Property Endereco As String
    Public Property Agendamento As Date
    Public Property Qtd As Integer
    Public Property NOrdem As Integer
    Public Property obs As String
    Public Property IdsEntrada As Integer()
    Public Property idOrd As Integer
    Public Property id As Integer
    Public Property total As Integer

    Public Function Pesquisar() As DataSet
        Dim retorno As DataSet
        sql = "select * from CadOrd 
 inner join CadNota on(CadNota.NOrdem=CadOrd.id) 
 where CadOrd.id='" & idOrd & "' ORDER BY cliente"
        retorno = sqlcomm.RetornaDataSet(sql, Par)
        Return retorno
    End Function
    Public Function PesqEnd() As DataSet
        Dim retorno As DataSet
        sql = "select * from Cadnota  
 where Endereco LIKE '" & Endereco & "' and nfinal <> '1' ORDER BY Endereco"
        retorno = sqlcomm.RetornaDataSet(sql, Par)
        Return retorno
    End Function
End Class
