Public Class Relatorio
    Public idPesq As String = 3
    Public local As String
    Public Endereco As String
    Dim ds As Microsoft.Reporting.WinForms.ReportDataSource
    Private Sub Relatorio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim resul As New PesqOrdCliente
        If local = "Saida" Then
            ReportViewer1.LocalReport.DataSources.Clear()
            resul.idOrd = idPesq
            ds = New Microsoft.Reporting.WinForms.ReportDataSource("Banco", resul.Pesquisar().Tables(0))
        ElseIf local = "end" Then
            ReportViewer1.LocalReport.DataSources.Clear()
            resul.Endereco = Endereco
            ds = New Microsoft.Reporting.WinForms.ReportDataSource("Banco", resul.PesqEnd.Tables(0))
        End If

        ReportViewer1.LocalReport.DataSources.Add(ds)
        'ds.Value = resul
        ReportViewer1.LocalReport.Refresh()
        ReportViewer1.RefreshReport()


        Me.ReportViewer1.RefreshReport()
        'Me.ReportViewer2.RefreshReport
    End Sub
End Class