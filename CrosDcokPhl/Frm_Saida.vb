Imports System.Data.SqlClient
Imports System.Net.WebRequestMethods
Public Class Frm_Saida
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private dr As IDataReader



    Private Sub DtgOrdem_GotFocus(sender As Object, e As EventArgs) Handles DtgOrdem.GotFocus
        Dim valor As Integer
        valor = DtgOrdem.Rows(0).Cells(0).Value
    End Sub

    Private Sub DtgOrdem_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DtgOrdem.CellEndEdit
        Dim TotalColunas As Integer = DtgOrdem.ColumnCount
        Dim TotalLinhas As Integer = DtgOrdem.RowCount
        Dim LinhaActual As DataGridViewCell = DtgOrdem.CurrentCell
        Dim gent As New GEntrada
        Dim total As Integer
        Dim resposta As String
        Try
            If LinhaActual.ColumnIndex = 0 Then
                Dim valor As String
                valor = DtgOrdem.Rows(LinhaActual.RowIndex).Cells(0).Value
                resposta = gent.PesquisaNotas(valor)
                DtgOrdem.Rows(LinhaActual.RowIndex).Cells(5).Value = gent.Qtd
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(4).Value = gent.Cliente
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(6).Value = gent.ids
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(1).Value = dtpage.Value
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(2).Value = txtmoto.Text
                    DtgOrdem.Rows(LinhaActual.RowIndex).Cells(3).Value = txtobs.Text
                    LbCliente.Text = gent.Cliente

                If Not IsNothing(resposta) Then MsgBox(resposta, MsgBoxStyle.Information, "Score Tecnologia")


            End If

            For Each row As DataGridViewRow In DtgOrdem.Rows
                total += row.Cells(5).Value
                LbTotal.Text = total
            Next
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub Frm_Saida_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LbCliente.Text = ""
        LbTotal.Text = ""
    End Sub



    'Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged

    '    If DtgOrdem.RowCount > 0 Then 'JUST TO AVOID FORM LOAD CRASH

    '        DtgOrdem.CurrentCell.Value = DateTimePicker1.Value.ToShortDateString
    '        DateTimePicker1.Visible = False

    '    End If
    'End Sub

    'Private Sub DtgOrdem_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgOrdem.CellClick
    '    If e.ColumnIndex = 1 Then 'CHECK IF IT IS THE RIGHT COLUMN

    '        'SET SIZE AND LOCATION
    '        Dim rect = DtgOrdem.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, True)
    '        DateTimePicker1.Size = New Size(rect.Width, rect.Height)
    '        DateTimePicker1.Location = New Point(rect.X + 10, rect.Y + 76) 'USE YOU OFFSET HERE

    '        DateTimePicker1.Visible = True
    '        ActiveControl = DateTimePicker1

    '    End If
    'End Sub

    Private Sub Cmd_Gerar_Click(sender As Object, e As EventArgs) Handles Cmd_Gerar.Click
        Dim g As New GOrdem
        Dim idOrd As Integer
        Dim gen As New GEntrada
        Dim Ids As New ArrayList
        Try
            g.Agendamento = dtpage.Value
            If Not IsNothing(txtmoto.Text) Then g.Motorista = txtmoto.Text
            If Not IsNothing(LbCliente.Text) Then g.Cliente = LbCliente.Text
            If Not IsNothing(txtobs.Text) Then g.obs = txtobs.Text
            g.total = LbTotal.Text
            idOrd = g.gravarOrd
            For Each row As DataGridViewRow In DtgOrdem.Rows

                If Not IsNothing(row.Cells(6).Value) Then Ids = row.Cells(6).Value

                For Each id As Integer In Ids
                    gen.Situacao = 2
                    gen.NOrdem = idOrd
                    gen.AtualizarInfo(id)
                Next
            Next
                MsgBox("Ordem gerada com Sucesso", MsgBoxStyle.Information, "Score Tecnologia")
            DtgOrdem.Rows.Clear()
            LbCliente.Text = ""
            txtmoto.Clear()
            txtobs.Clear()
            LbTotal.Text = ""
        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub DtgOrdem_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgOrdem.CellContentClick

    End Sub
End Class