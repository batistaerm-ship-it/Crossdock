Imports System.Data.SqlClient
Public Class GCliente
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Public Property razao As String
    Public Property fantasia As String
    Public Property Endereco As String
    Public Property numero As String
    Public Property compl As String
    Public Property cep As String
    Public Property bairro As String
    Public Property cidade As String
    Public Property estado As String
    Public Property cnpj As String
    Public Property inscrEst As String
    Public Property InscrMun As String
    Public Property Telefone As String
    Public Property DataAtual As Date
    Public Property IdUsuario As Integer

    Public Sub Gravar(ByVal Id As Integer)
        Try
            If Id <= 0 Then
                sql = " insert into Empresa ("
                sqltemp = " ) values ( "
                If Not IsNothing(razao) Then
                    sql += "razao"
                    sqltemp += "@razao"
                    Par.Add(New SqlParameter("@razao", razao))
                End If
                If Not IsNothing(fantasia) Then
                    sql += ", fantasia"
                    sqltemp += ", @fantasia"
                    Par.Add(New SqlParameter("@fantasia", fantasia))
                End If
                If Not IsNothing(Endereco) Then
                    sql += ", endereco"
                    sqltemp += ", @endereco"
                    Par.Add(New SqlParameter("@endereco", Endereco))
                End If
                If Not IsNothing(numero) Then
                    sql += ", numero"
                    sqltemp += ", @numero"
                    Par.Add(New SqlParameter("@numero", numero))
                End If
                If Not IsNothing(compl) Then
                    sql += ", Compl"
                    sqltemp += ", @Compl"
                    Par.Add(New SqlParameter("@Compl", compl))
                End If
                If Not IsNothing(cep) Then
                    sql += ", cep"
                    sqltemp += ", @cep"
                    Par.Add(New SqlParameter("@cep", cep))
                End If
                If Not IsNothing(bairro) Then
                    sql += ", Bairro"
                    sqltemp += ", @Bairro"
                    Par.Add(New SqlParameter("@Bairro", bairro))
                End If
                If Not IsNothing(cidade) Then
                    sql += ", Cidade"
                    sqltemp += ", @Cidade"
                    Par.Add(New SqlParameter("@Cidade", cidade))
                End If
                If Not IsNothing(estado) Then
                    sql += ", estado"
                    sqltemp += ", @estado"
                    Par.Add(New SqlParameter("@estado", estado))
                End If
                If Not IsNothing(cnpj) Then
                    sql += ", cnpj"
                    sqltemp += ", @cnpj"
                    Par.Add(New SqlParameter("@cnpj", cnpj))
                End If
                If Not IsNothing(inscrEst) Then
                    sql += ", InscrEst"
                    sqltemp += ", @InscrEst"
                    Par.Add(New SqlParameter("@InscrEst", inscrEst))
                End If
                If Not IsNothing(InscrMun) Then
                    sql += ", IncrMun"
                    sqltemp += ", @IncrMun"
                    Par.Add(New SqlParameter("@IncrMun", InscrMun))
                End If
                If Not IsNothing(IdUsuario) Then
                    sql += ", IdUsuario"
                    sqltemp += ", @IdUsuario"
                    Par.Add(New SqlParameter("@IdUsuario", IdUsuario))
                End If
                If Not IsNothing(Telefone) Then
                    sql += ", Telefone"
                    sqltemp += ", @Telefone"
                    Par.Add(New SqlParameter("@Telefone", Telefone))
                End If
                sql += ", dataAtual"
                sqltemp += ", @dataAtual"
                Par.Add(New SqlParameter("@dataAtual", DateTime.Now))
                sql += sqltemp & ")"
                sqlcomm.SqlComando(sql, Par)
            Else
                sql = " update Empresa set "
                If Not IsNothing(razao) Then
                    sql += "razao = @razao"
                    Par.Add(New SqlParameter("@razao", razao))
                End If
                If Not IsNothing(fantasia) Then
                    sql += ", fantasia = @fantasia"
                    Par.Add(New SqlParameter("@fantasia", fantasia))
                End If
                If Not IsNothing(Endereco) Then
                    sql += ", endereco = @endereco"
                    Par.Add(New SqlParameter("@endereco", Endereco))
                End If
                If Not IsNothing(numero) Then
                    sql += ", numero = @numero"
                    Par.Add(New SqlParameter("@numero", numero))
                End If
                If Not IsNothing(compl) Then
                    sql += ", Compl = @Compl"
                    Par.Add(New SqlParameter("@Compl", compl))
                End If
                If Not IsNothing(cep) Then
                    sql += ", cep = @cep"
                    Par.Add(New SqlParameter("@cep", cep))
                End If
                If Not IsNothing(bairro) Then
                    sql += ", Bairro = @Bairro"
                    Par.Add(New SqlParameter("@Bairro", bairro))
                End If
                If Not IsNothing(cidade) Then
                    sql += ", Cidade = @Cidade"
                    Par.Add(New SqlParameter("@Cidade", cidade))
                End If
                If Not IsNothing(estado) Then
                    sql += ", estado = @estado"
                    Par.Add(New SqlParameter("@estado", estado))
                End If
                If Not IsNothing(cnpj) Then
                    sql += ", cnpj = @cnpj"
                    Par.Add(New SqlParameter("@cnpj", cnpj))
                End If
                If Not IsNothing(inscrEst) Then
                    sql += ", InscrEst = @InscrEst"
                    Par.Add(New SqlParameter("@InscrEst", inscrEst))
                End If
                If Not IsNothing(InscrMun) Then
                    sql += ", IncrMun = @IncrMun"
                    Par.Add(New SqlParameter("@IncrMun", InscrMun))
                End If
                If Not IsNothing(IdUsuario) Then
                    sql += ", IdUsuario = @IdUsuario"
                    Par.Add(New SqlParameter("@IdUsuario", IdUsuario))
                End If
                If Not IsNothing(Telefone) Then
                    sql += ", Telefone = @Telefone"
                    Par.Add(New SqlParameter("@Telefone", Telefone))
                End If
                sql += ", dataAtual = @dataAtual"
                Par.Add(New SqlParameter("@dataAtual", DateTime.Now))
                sql += "  where id=@id"
                Par.Add(New SqlParameter("@id", Id))
                sqlcomm.SqlComando(sql, Par)
            End If
        Catch ex As Exception
            recurso.GravarLog(ex.Message)
            Throw ex
        End Try

    End Sub

    Public Function Pesquisar(ByVal Sql As String) As Integer
        Dim dr As IDataReader
        Dim retorno As Integer
        dr = sqlcomm.RetornaDataRader(Sql, Par)
        While dr.Read
            retorno = True
            If Not IsDBNull(dr("id")) Then retorno = dr("id")
            If Not IsDBNull(dr("razao")) Then razao = dr("razao")
            If Not IsDBNull(dr("Fantasia")) Then fantasia = dr("Fantasia")
            If Not IsDBNull(dr("endereco")) Then Endereco = dr("endereco")
            If Not IsDBNull(dr("numero")) Then numero = dr("numero")
            If Not IsDBNull(dr("compl")) Then compl = dr("compl")
            If Not IsDBNull(dr("cep")) Then cep = dr("cep")
            If Not IsDBNull(dr("Bairro")) Then bairro = dr("Bairro")
            If Not IsDBNull(dr("cidade")) Then cidade = dr("cidade")
            If Not IsDBNull(dr("estado")) Then estado = dr("estado")
            If Not IsDBNull(dr("cnpj")) Then cnpj = dr("cnpj")
            If Not IsDBNull(dr("InscrEst")) Then inscrEst = dr("InscrEst")
            If Not IsDBNull(dr("IncrMun")) Then InscrMun = dr("IncrMun")

            If Not IsDBNull(dr("Telefone")) Then Telefone = dr("Telefone")

        End While
        Return retorno
    End Function

End Class
