Imports System.Data.SqlClient
Imports System.IO

Public Class Frm_Conf
    Private recurso As New Recursos
    Dim sql As String
    Dim Tabelas As ArrayList
    Dim sqlcomm As New SqlComandos
    Dim Par As New List(Of SqlParameter)
    'Dim Tb As New CriarTabelas
    Dim caminho As String
    Dim user As String
    Dim banco As String
    Dim LocalSave As String = My.Application.Info.DirectoryPath
    Dim Dt As New DataTable
    Dim ds As New DataSet("Config")
    Public Property messagebox As Object
    Private SelImpr As New Windows.Forms.PrintDialog

    Private Sub CmdGravar_Click(sender As Object, e As EventArgs) Handles CmdGravar.Click
        Dim cipherText As String


        If TxtSenha.TextLength > 0 And TxtConfirmar.TextLength > 0 Then
            If TxtSenha.Text = TxtConfirmar.Text Then
                cipherText = recurso.EncryptData(TxtSenha.Text)
            Else
                messagebox.Show("A senha não confere", "Infomação")
                Exit Sub
            End If
        Else
            cipherText = "1"
        End If

        SalvarSql("Config")
    End Sub
    Public Sub Ler()
        For Each tb As DataTable In ds.Tables
            For Each dados As DataRow In tb.Rows
                If tb.TableName = "Sql" Then
                    CmbMetodo.SelectedIndex = dados("Metodo")
                    txtCaminho.Text = dados("Caminho")
                    TxtBanco.Text = dados("Banco")
                    TxtUsuario.Text = dados("User")
                    If Not IsDBNull(dados("Senha")) Then TxtSenha.Text = recurso.DecryptData(dados("Senha"))
                ElseIf tb.TableName = "Ifood" Then


                ElseIf tb.TableName = "Outros" Then
                    TxtImprimir.Text = dados("Impressora")

                End If
            Next
        Next
    End Sub


    Public Sub SalvarSql(ByVal NomeTabela As String)
        For Each tb As DataTable In ds.Tables
            For Each dr As DataRow In tb.Rows
                Select Case dr.Table.TableName
                    Case "Sql"
                        dr("Metodo") = CmbMetodo.SelectedIndex
                        dr("Caminho") = txtCaminho.Text
                        dr("Banco") = TxtBanco.Text
                        dr("User") = TxtUsuario.Text
                        dr("Senha") = recurso.EncryptData(TxtSenha.Text)

                    Case "Outros"
                        If TxtImprimir.TextLength > 0 Then
                            dr("Impressora") = TxtImprimir.Text
                        Else
                            dr("Impressora") = "iffo"
                        End If
                End Select

            Next
        Next
        ds.WriteXml(LocalSave & "\Config.sco")
    End Sub
    Private Sub FrmConfig_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        recurso.CodigoEncrypt("16^32 = 3,4028236692093846346337460743177e+38")
        Try
            ds.ReadXml(LocalSave & "\Config.sco")
            Dt = ds.Tables("Sql")
        Catch ex As FileNotFoundException
            Dt = New DataTable("Sql")
            Dt.Columns.Add("Metodo")
            Dt.Columns.Add("Caminho")
            Dt.Columns.Add("Banco")
            Dt.Columns.Add("User")
            Dt.Columns.Add("Senha")
            ds.Tables.Add(Dt)
            CmbMetodo.SelectedIndex = 0
            txtCaminho.Text = "1"
            TxtBanco.Text = "1"
            TxtUsuario.Text = "1"
            TxtSenha.Text = "novo"
            SalvarNovo("Sql")
            Dt = New DataTable("Outros")
            Dt.Columns.Add("Impressora")
            ds.Tables.Add(Dt)
            SalvarNovo("Outros")
            ds.WriteXml(LocalSave & "/Config.sco")
        End Try
        Ler()
    End Sub

    Private Sub CmbMetodo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbMetodo.SelectedIndexChanged
        If CmbMetodo.SelectedIndex = 1 Then
            TxtSenha.Enabled = False
            TxtConfirmar.Enabled = False
            TxtUsuario.Enabled = False
        ElseIf CmbMetodo.SelectedIndex = 0 Then
            TxtSenha.Enabled = True
            TxtConfirmar.Enabled = True
            TxtUsuario.Enabled = True
        End If
    End Sub

    Private Sub SalvarNovo(ByVal NomeTabela As String)
        Dim dr As DataRow = ds.Tables(NomeTabela).NewRow
        Select Case dr.Table.TableName
            Case "Sql"
                dr("Metodo") = CmbMetodo.SelectedIndex
                dr("Caminho") = txtCaminho.Text
                dr("Banco") = TxtBanco.Text
                dr("User") = TxtUsuario.Text
                dr("Senha") = recurso.EncryptData(TxtSenha.Text)

            Case "Outros"
                dr("Impressora") = "iffo"
        End Select
        Dt.Rows.Add(dr)
    End Sub
End Class