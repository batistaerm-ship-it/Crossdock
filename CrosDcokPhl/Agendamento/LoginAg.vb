Imports System.Data.SqlClient

Public Class LoginAg
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos

    ' TODO: Inserir código para realizar autenticação personalizada utilizando o nome de usuário e senha fornecidos 
    ' (Consulte https://go.microsoft.com/fwlink/?LinkId=35339).  
    ' A entidade de segurança personalizada pode ser anexada à entidade de segurança da thread atual da seguinte forma: 
    '     My.User.CurrentPrincipal = CustomPrincipal
    ' onde CustomPrincipal é a implementação de IPrincipal usada para realizar a autenticação. 
    ' Subsequentemente, My.User irá retornar informações de identificação encapsuladas num objeto CustomPrincipal
    ' como nome de usuário, nome de exibição etc.

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        recurso.CodigoEncrypt("16^32 = 3,4028236692093846346337460743177e+38")
        Dim dr As IDataReader
        Sql = "select * from Cadusuario where login = @login and senha = @senha"
        Par.Add(New SqlParameter("@login", UsernameTextBox.Text))
        Par.Add(New SqlParameter("@senha", recurso.EncryptData(PasswordTextBox.Text)))
        If sqlcomm.SqlExistente(Sql, Par) Then
            DialogResult = DialogResult.OK
            EscolherAgenda.Iduser = sqlcomm.id
            Me.Close()
        Else
            MsgBox("Usuario ou Senha errado Tente Novamente", MsgBoxStyle.Information, "Score Tecnologia")
        End If
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Me.Close()
    End Sub

    Private Sub LoginAg_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UsernameTextBox.Clear()
        PasswordTextBox.Clear()

    End Sub
End Class
