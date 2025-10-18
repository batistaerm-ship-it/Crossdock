Public Class Frm_guia
    Private Sub Frm_guia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim local As String = My.Application.Info.DirectoryPath
        RichTextBox1.LoadFile(local & "\SISTEMA.Tg")
    End Sub
End Class