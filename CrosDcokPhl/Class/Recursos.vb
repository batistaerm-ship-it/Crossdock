Imports System.Xml
Imports System.Security.Cryptography
Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms
Public Class Recursos
    Public Ht As System.Collections.Hashtable
    Private sql As String
    Public RetornoGoogle As System.Collections.Hashtable

    Dim ds As DataSet
    Private TripleDes As New TripleDESCryptoServiceProvider
    Public Property Img_Status As Image

    Public Function MoedaText(ByVal valor As String) As String
        Dim Retorno As String
        Dim valorc As Double
        If valor <> "" Then
            If IsNumeric(valor) Then

                valorc = Decimal.Parse(valor.ToString())
                Retorno = valorc.ToString("c")
            Else
                Retorno = ""
            End If
        End If
        Return Retorno
    End Function
    Public Function BuscaCep(ByVal cep As String) As Hashtable
        Dim ds As DataSet
        Dim _resultado As String
        Try
            ds = New DataSet()
            ds.ReadXml("http://cep.republicavirtual.com.br/web_cep.php?cep=" + cep.Replace("-", "").Trim() + "&formato=xml")
            If Not IsNothing(ds) Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    _resultado = ds.Tables(0).Rows(0).Item("resultado").ToString()
                    Ht = New Hashtable
                    Select Case _resultado
                        Case "1"
                            Ht.Add("UF", ds.Tables(0).Rows(0).Item("uf").ToString().Trim())
                            Ht.Add("cidade", ds.Tables(0).Rows(0).Item("cidade").ToString().Trim())
                            Ht.Add("bairro", ds.Tables(0).Rows(0).Item("bairro").ToString().Trim())
                            Ht.Add("tipologradouro", ds.Tables(0).Rows(0).Item("tipo_logradouro").ToString().Trim())
                            Ht.Add("logradouro", ds.Tables(0).Rows(0).Item("logradouro").ToString().Trim())
                            Ht.Add("tipo", 1)
                        Case "2"
                            Ht.Add("UF", ds.Tables(0).Rows(0).Item("uf").ToString().Trim())
                            Ht.Add("cidade", ds.Tables(0).Rows(0).Item("cidade").ToString().Trim())
                            Ht.Add("tipo", 2)
                        Case Else
                            Ht.Add("tipo", 0)
                    End Select
                End If
            End If
            Return Ht
        Catch ex As Exception
            Throw New Exception("Falha ao Buscar o Cep" & vbCrLf & ex.ToString)
            Return Nothing
        End Try
    End Function

    Private Function TruncateHash(
    ByVal key As String,
    ByVal length As Integer) As Byte()

        Dim sha1 As New SHA1CryptoServiceProvider

        ' Hash the key.
        Dim keyBytes() As Byte =
            System.Text.Encoding.Unicode.GetBytes(key)
        Dim hash() As Byte = sha1.ComputeHash(keyBytes)

        ' Truncate or pad the hash.
        ReDim Preserve hash(length - 1)
        Return hash
    End Function
    Sub CodigoEncrypt(ByVal key As String)
        ' Initialize the crypto provider.
        TripleDes.Key = TruncateHash(key, TripleDes.KeySize \ 8)
        TripleDes.IV = TruncateHash("", TripleDes.BlockSize \ 8)
    End Sub
    Public Function EncryptData(
    ByVal plaintext As String) As String

        ' Convert the plaintext string to a byte array.
        Dim plaintextBytes() As Byte =
            System.Text.Encoding.Unicode.GetBytes(plaintext)

        ' Create the stream.
        Dim ms As New System.IO.MemoryStream
        ' Create the encoder to write to the stream.
        Dim encStream As New CryptoStream(ms,
            TripleDes.CreateEncryptor(),
            System.Security.Cryptography.CryptoStreamMode.Write)

        ' Use the crypto stream to write the byte array to the stream.
        encStream.Write(plaintextBytes, 0, plaintextBytes.Length)
        encStream.FlushFinalBlock()

        ' Convert the encrypted stream to a printable string.
        Return Convert.ToBase64String(ms.ToArray)
    End Function
    Public Function DecryptData(
    ByVal encryptedtext As String) As String

        ' Convert the encrypted text string to a byte array.
        Dim encryptedBytes() As Byte = Convert.FromBase64String(encryptedtext)

        ' Create the stream.
        Dim ms As New System.IO.MemoryStream
        ' Create the decoder to write to the stream.
        Dim decStream As New CryptoStream(ms,
            TripleDes.CreateDecryptor(),
            System.Security.Cryptography.CryptoStreamMode.Write)

        ' Use the crypto stream to write the byte array to the stream.
        decStream.Write(encryptedBytes, 0, encryptedBytes.Length)
        decStream.FlushFinalBlock()

        ' Convert the plaintext stream to a string.
        Return System.Text.Encoding.Unicode.GetString(ms.ToArray)
    End Function
    Public Function ParseYMDHMS(theText As String) As DateTime
        Try
            If IsNothing(theText) Then Exit Function
            Dim textParts As String() = theText.Split(" "c)
            Dim textDate As String() = textParts(0).Split("-"c)
            Dim textTime As String() = textParts(1).Split(":"c)
            Return New String(textDate(2) & "/" & textDate(1) & "/" & textDate(0) & " " & textTime(0) & ":" &
                              textTime(1) & ":" & textTime(2))

            'Return New DateTime(CInt(textDate(0)), CInt(textDate(1)), CInt(textDate(2)),
            '              CInt(textTime(0)), CInt(textTime(1)), CInt(textTime(2)))
        Catch ex As Exception
            Return theText
        End Try
    End Function
    Public Function Moeda(Valor As Decimal) As String
        Dim Strvalos As String
        Try
            If Valor > 0 Then
                Strvalos = Valor.ToString("R$ #,##0.00")
            End If
        Catch ex As Exception
            Return Valor
        End Try
        Return Strvalos
    End Function
    Public Sub AbrirForm(ByVal FormUnico As Boolean, ByVal FormAbrir As Object, ByRef FormPai As Object)
        If FormUnico Then
            For x As Integer = 0 To FormPai.MdiChildren.Length() - 1
                If FormPai.MdiChildren(x).Name = FormAbrir.Name Then
                    Exit Sub
                End If
            Next
        End If
        FormAbrir.MdiParent = FormPai
        FormAbrir.Show()
    End Sub
    Public Sub GravarLog(ByVal New01 As String)
        Dim Nome_Arquivo As String = String.Format("{0}\Logs\{1}.log", Application.StartupPath.ToString, FormatDateTime(Date.Today, Microsoft.VisualBasic.DateFormat.ShortDate).Replace("/", "").ToString)
        'Se não existe cria o Diretorio Logs
        If Not Directory.Exists(Application.StartupPath & "\Logs\") Then
            Directory.CreateDirectory(Application.StartupPath & "\Logs\")
        End If
        'Cria o arquivo de Log
        Using fs As FileStream = New FileStream(Nome_Arquivo, FileMode.OpenOrCreate, FileAccess.ReadWrite)
            Dim s As StreamWriter = New StreamWriter(fs)
            s.Close()
        End Using
        'Adiciona o texto dentro do arquivo
        Using File As FileStream = New FileStream(Nome_Arquivo, FileMode.Append, FileAccess.Write)
            Using sw As StreamWriter = New StreamWriter(File)
                sw.Write("Data/Hora: " & DateTime.Now.ToString() & vbCrLf)
                sw.Write("" & vbCrLf)
                sw.Write("Mensagem: " & New01 & vbCrLf)
                sw.Write("==============================================" &
           "==============================================" &
           "==============================================" & vbCrLf)
            End Using
        End Using
    End Sub

    Public Function ImageToBase64(ByVal image As Image, ByVal format As Imaging.ImageFormat) As String
        Using ms As New MemoryStream()
            ' Convert Image to byte[]
            image.Save(ms, format)
            Dim imageBytes As Byte() = ms.ToArray() ' Convert byte[] to Base64 String
            Dim base64String As String = Convert.ToBase64String(imageBytes)
            Return base64String
        End Using
    End Function

    Public Function Base64ToImage(ByVal base64String As String) As Image
        ' Convert Base64 String to byte[]
        Dim imageBytes As Byte() = Convert.FromBase64String(base64String)
        Dim ms As New MemoryStream(imageBytes, 0, imageBytes.Length)

        ' Convert byte[] to Image
        ms.Write(imageBytes, 0, imageBytes.Length)
        Dim ConvertedBase64Image As Image = Image.FromStream(ms, True)
        Return ConvertedBase64Image
    End Function
End Class
