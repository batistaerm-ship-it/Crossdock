Public Class Frm_doca
    Public id As Integer
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim agenda As New Grav_agenda
        If CmbDoca.Text <> "" Then
            DialogResult = DialogResult.OK
            agenda.doca = CmbDoca.Text
            agenda.atividade = "Carga"
            agenda.CriagendamentoPelaOrdem(id)
        Else
            MsgBox("Necessario selecionar a doca", MsgBoxStyle.Exclamation, "Score Tecnologia")
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class