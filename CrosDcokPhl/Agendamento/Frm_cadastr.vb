Imports System.ComponentModel
Imports System.Data.SqlClient

Public Class Frm_cadastr
    Dim Dtp As New DateTimePicker
    Dim Rect As Rectangle
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private Sub Frm_cadastr_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim sql As String
        Dim ds As New DataSet
        Dim dr As IDataReader
        Try
            sql = "select * from Empresa"
            ds = sqlcomm.RetornaDataSet(sql, Par)
            Me.Col_cliente.DataSource = ds.Tables(0)
            Me.Col_cliente.DisplayMember = "Fantasia"

            DtgAgenda.Controls.Add(Dtp)
            Dtp.Format = DateTimePickerFormat.Custom
            Dtp.CustomFormat = "dd/MM/yy HH:mm"
            Dtp.Visible = False
            sql = "select * from CadAgenda where situacao < 4"
            dr = sqlcomm.RetornaDataRader(sql, Par)
            While dr.Read
                DtgAgenda.Rows.Add(dr("id"), dr("Motorista"), dr("Volume"), dr("Veiculo"), dr("Atividade"), dr("cliente"), dr("Agenda"), dr("Previsao"), dr("Doca"))
            End While
            AddHandler Dtp.TextChanged, AddressOf dtp_textChange

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Score Tecnologia")
        End Try
    End Sub
    Private Sub dtp_textChange(sender As Object, e As EventArgs)
        DtgAgenda.CurrentCell.Value = Dtp.Text.ToString()
    End Sub

    Private Sub DtgAgenda_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgAgenda.CellClick
        Select Case DtgAgenda.Columns(e.ColumnIndex).Name
            Case "col_agenda"
                Rect = DtgAgenda.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, True)
                Dtp.Size = New Size(Rect.Width, Rect.Height)
                Dtp.Location = New Point(Rect.X, Rect.Y)
                Dtp.Visible = True
            Case "Col_previsao"
                Rect = DtgAgenda.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, True)
                Dtp.Size = New Size(Rect.Width, Rect.Height)
                Dtp.Location = New Point(Rect.X, Rect.Y)
                Dtp.Visible = True

        End Select
    End Sub

    Private Sub DtgAgenda_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DtgAgenda.CellPainting
        Try


            If e.ColumnIndex = 8 And e.RowIndex >= 0 Then


                e.Paint(e.CellBounds, DataGridViewPaintParts.All)
                e.Graphics.DrawImage(My.Resources.excluir, e.CellBounds.Left + 6, e.CellBounds.Top + 3)
                e.Handled = True
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub



    Private Sub DtgAgenda_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DtgAgenda.CellEndEdit
        Dim LinhaActual As DataGridViewCell = DtgAgenda.CurrentCell
        Dim grav As New Grav_agenda
        Try


            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(1).Value) Then grav.Motorista = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(1).Value
            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(2).Value) Then grav.Volume = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(2).Value
            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(3).Value) Then grav.Veiculo = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(3).Value
            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(4).Value) Then grav.atividade = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(4).Value
            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(5).Value) Then grav.cliente = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(5).Value
            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(6).Value) Then grav.Agenda = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(6).Value
            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(7).Value) Then grav.previsao = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(7).Value
            If Not IsDBNull(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(8).Value) Then grav.doca = DtgAgenda.Rows(LinhaActual.RowIndex).Cells(8).Value

            DtgAgenda.Rows(LinhaActual.RowIndex).Cells(0).Value = grav.GRAVAR(DtgAgenda.Rows(LinhaActual.RowIndex).Cells(0).Value)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub DtgAgenda_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DtgAgenda.CellContentClick

    End Sub
End Class