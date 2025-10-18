Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Public Class Cad_Entrada
    Dim Id As Integer
    Dim recurso As New Recursos
    Dim ds As DataSet
    Dim sql As String
    Dim sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)

    Dim datainicial As Date = DateTime.Now
    Private WithEvents dgvTextBox As TextBox
    Private Sub Cad_Entrada_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            sql = "select * from empresa"
            ds = sqlcomm.RetornaDataSet(sql, Par)
            If ds.Tables.Count = 0 Then
                Exit Sub
            End If
            CmbCliente.DataSource = ds.Tables(0)
            CmbCliente.DisplayMember = "Fantasia"
            CmbCliente.ValueMember = "id"
            DtgInfo.Rows.Clear()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub gravar()
        Dim LinhaActual As DataGridViewCell = DtgInfo.CurrentCell
        Dim grav As New GEntrada
        Dim er As Control = DtgInfo.EditingControl

        Try
            grav.Usuario = Form1.usuario
            If Not IsNothing(DtgInfo.Rows(LinhaActual.RowIndex).Cells(0).Value) Then
                grav.nota = DtgInfo.Rows(LinhaActual.RowIndex).Cells(0).Value
                DtgInfo.Rows(LinhaActual.RowIndex).ErrorText = ""

            Else

                DtgInfo.Rows(LinhaActual.RowIndex).Cells(0).Style.ForeColor = Color.White
                MsgBox("O Campo nota Não pode estar Vazio", MsgBoxStyle.Information, "Score Tecnologia")
                DtgInfo.Rows(LinhaActual.RowIndex).ErrorText = "O Campo nota Não pode estar Vazio"
                DtgInfo.Rows.RemoveAt(LinhaActual.RowIndex)
                Exit Sub
            End If
            If Not IsDBNull(DtgInfo.Rows(LinhaActual.RowIndex).Cells(1).Value) Then
                grav.Cliente = DtgInfo.Rows(LinhaActual.RowIndex).Cells(1).Value
            Else
                grav.Cliente = CmbCliente.Text
            End If
            If Not IsDBNull(DtgInfo.Rows(LinhaActual.RowIndex).Cells(2).Value) Then grav.Qtd = DtgInfo.Rows(LinhaActual.RowIndex).Cells(2).Value
            If Not IsDBNull(DtgInfo.Rows(LinhaActual.RowIndex).Cells(3).Value) Then grav.Endereco = DtgInfo.Rows(LinhaActual.RowIndex).Cells(3).Value
            If Not IsDBNull(DtgInfo.Rows(LinhaActual.RowIndex).Cells(4).Value) Then grav.Usuario = DtgInfo.Rows(LinhaActual.RowIndex).Cells(4).Value
            DtgInfo.Rows(LinhaActual.RowIndex).Cells(5).Value = grav.gravar(DtgInfo.Rows(LinhaActual.RowIndex).Cells(5).Value)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub DtgInfo_KeyUp(sender As Object, e As KeyEventArgs) Handles DtgInfo.KeyUp

        Try
            If e.KeyCode = 13 Then
                'SendKeys.Send("{TAB}")
                Dim TotalColunas As Integer = DtgInfo.ColumnCount
                Dim TotalLinhas As Integer = DtgInfo.RowCount
                Dim LinhaActual As DataGridViewCell = DtgInfo.CurrentCell
                If LinhaActual.ColumnIndex = 0 Then
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(1).Value = CmbCliente.Text
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(4).Value = Form1.Label2.Text
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex).Style.BackColor = Color.Green
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex + 1).Style.BackColor = Color.Green
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex).Style.ForeColor = Color.White
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex + 1).Style.ForeColor = Color.White
                    DtgInfo.CurrentCell = sender.Item(LinhaActual.ColumnIndex + 2, LinhaActual.RowIndex - 1)
                    LinhaActual = DtgInfo.CurrentCell
                    datainicial = DateAndTime.Now

                ElseIf LinhaActual.ColumnIndex < 3 Then

                    DtgInfo.CurrentCell = sender.Item(LinhaActual.ColumnIndex + 1, LinhaActual.RowIndex - 1)
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex).Style.BackColor = Color.Green
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex).Style.ForeColor = Color.White
                ElseIf LinhaActual.ColumnIndex = 3 Then


                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex).Style.BackColor = Color.Green
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex + 1).Style.BackColor = Color.Green
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex).Style.ForeColor = Color.White
                    DtgInfo.Rows(LinhaActual.RowIndex - 1).Cells(LinhaActual.ColumnIndex + 1).Style.ForeColor = Color.White



                    DtgInfo.Refresh()
                    DtgInfo.ClearSelection()
                    DtgInfo.CurrentCell = sender.Item(0, LinhaActual.RowIndex)
                End If

                gravar()

                e.Handled = True
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub
    Private Sub DtgInfo_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DtgInfo.EditingControlShowing
        ' Verifica se a coluna é a "Col_NotaFiscal"
        If DtgInfo.CurrentCell.ColumnIndex = DtgInfo.Columns("Col_NotaFiscal").Index Then
            dgvTextBox = TryCast(e.Control, TextBox)
        Else
            dgvTextBox = Nothing
        End If
    End Sub
    Private Sub dgvTextBox_TextChanged(sender As Object, e As EventArgs) Handles dgvTextBox.TextChanged
        If dgvTextBox Is Nothing Then Exit Sub

        Dim tb As TextBox = DirectCast(sender, TextBox)

        ' Se for o primeiro caractere e for letra minúscula -> converte para maiúscula
        If tb.Text.Length = 1 AndAlso Char.IsLetter(tb.Text(0)) Then
            tb.Text = tb.Text.ToUpper()
            tb.SelectionStart = tb.Text.Length ' mantém o cursor no final
        End If

        ' Regex: primeira letra MAIÚSCULA obrigatória + depois números e pontos
        Dim regex As New Regex("^[A-Z]{1}[0-9.]*$")

        ' Se não seguir o padrão, remove o último caractere inválido
        If Not regex.IsMatch(tb.Text) AndAlso tb.Text <> "" Then
            Dim pos As Integer = tb.SelectionStart - 1
            If pos >= 0 Then
                tb.Text = tb.Text.Remove(pos, 1)
                tb.SelectionStart = pos
            End If
        End If
    End Sub
    Private Sub DtgInfo_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DtgInfo.CellEndEdit
        gravar()
    End Sub
End Class