Imports System.Data.SqlClient
Imports System.Dynamic
Imports System.Windows.Controls.Primitives
Public Class Frm_SaidaOrd
    Private sql As String
    Private sqltemp As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private dr As IDataReader
    Public separador As String
    Private Sub Limpar()


        Dtgview.Rows.Clear()


        sql = "select * from CadOrd where Finalizado='false'"
        dr = sqlcomm.RetornaDataRader(sql, Par)
        While dr.Read

            Dtgview.Rows.Add(dr("id"), dr("agendamento"), dr("total"), dr("inicializado"), dr("Separador"), dr("incon"))
        End While
        For Each row As DataGridViewRow In Dtgview.Rows
            If row.Cells(3).Value = True Then
                row.Cells(0).Style.BackColor = Color.Yellow
                row.Cells(1).Style.BackColor = Color.Yellow
                row.Cells(2).Style.BackColor = Color.Yellow
                row.Cells(4).Style.BackColor = Color.Yellow
            End If
            If row.Cells(5).Value = True Then
                row.Cells(0).Style.BackColor = Color.Red
                row.Cells(1).Style.BackColor = Color.Red
                row.Cells(2).Style.BackColor = Color.Red
                row.Cells(4).Style.BackColor = Color.Red
            End If
        Next
    End Sub
    Private Sub Frm_SaidaOrd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        configuraDataGridView(Dtgview)
        Limpar()
    End Sub
    Private Sub configuraDataGridView(ByVal Nomedatagridview As DataGridView)
        Nomedatagridview.ColumnCount = 6
        Dim ds As New DataSet

        With Nomedatagridview.ColumnHeadersDefaultCellStyle
            .BackColor = Color.Tomato
            .ForeColor = Color.White
            .Font = New Font(Nomedatagridview.Font, FontStyle.Bold)
        End With
        'define o nome, tamanho , inclui colunas e linha no gridview
        With Nomedatagridview
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .CellBorderStyle = DataGridViewCellBorderStyle.Single
            .GridColor = Color.Black
            .RowHeadersVisible = False            'define 3 colunas : codigo, nome e nascimento
            .Columns(0).Name = "Id Ordem de Saida"
            .Columns(0).Width = 50
            .Columns(0).DefaultCellStyle.Font = New Font(Nomedatagridview.DefaultCellStyle.Font, FontStyle.Italic)
            .Columns(0).DefaultCellStyle.ForeColor = Color.Blue
            .Columns(0).ReadOnly = True
            .Columns(1).Name = "Data Precista de Saida"
            .Columns(1).ReadOnly = False
            .Columns(1).Width = 150
            .Columns(2).Name = "Qtd Caixa"
            .Columns(2).ReadOnly = False
            .Columns(2).Width = 50
            .Columns(3).Name = "Inicializado"
            .Columns(3).Visible = False
            .Columns(3).Width = 100
            .Columns(4).Name = "Separador"
            .Columns(4).Visible = True
            .Columns(4).Width = 150
            .Columns(5).Name = "Inconsistencia"
            .Columns(5).Visible = False
            .Columns(5).Width = 150
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = true
        End With
    End Sub
    Private Sub Dtgview_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles Dtgview.MouseDoubleClick
        Dim go As New GOrdem
        Dim aut As New Auditoria
        Dim info As MsgBoxResult
        Dim id As Integer
        Dim Selecao As DataGridViewSelectedRowCollection = Dtgview.SelectedRows
        For i As Integer = 0 To Selecao.Count - 1
            Relatorio.local = "Saida"
            Relatorio.idPesq = Selecao(i).Cells(0).Value
            id = Selecao(i).Cells(0).Value
            If Selecao(i).Cells(3).Value = True Then
                info = MsgBox("Ordem já impressa dejesa imprimir mais uma", MsgBoxStyle.OkCancel, "score Tecnologia")


            Else
                If Form1.perm.eos = True Then
                    If Frm_Separador.ShowDialog = False Then
                        Exit Sub
                    End If
                Else
                    separador = Form1.usuario
                End If
                Selecao(i).Cells(3).Value = True
                go.Inicializado = True
                go.finalizado = False
                go.separador = separador

                go.Alterar(id)
                aut.Obs = "Primeira"
                Relatorio.Show()
            End If

        Next
        If info = MsgBoxResult.Ok Then
            aut.Obs = InputBox("Digite o motivo da impressão", "Score Tecnologia")
            If aut.Obs.Length < 3 Then
                MsgBox("Não e possivel reeprimir o relatoria Falta de informações na Observação", MsgBoxStyle.Critical, "Score Tecnologia")
                Exit Sub
            End If
            If Form1.perm.eos = True Then
                If Frm_Separador.ShowDialog = False Then
                    Exit Sub
                End If
            Else
                separador = Form1.usuario
            End If

            go.Inicializado = True
            go.finalizado = False
            go.separador = separador

            go.Alterar(id)
            aut.Obs = "Primeira"
            Relatorio.Show()
        End If
        aut.modulo = "Ros"
        aut.idIten = id
        aut.Gravar()
        Limpar()
    End Sub

    Private Sub CmdFinal_Click(sender As Object, e As EventArgs) Handles CmdFinal.Click
        Dim go As New GOrdem
        Dim gen As New GEntrada
        Dim id As Integer
        Dim Selecao As DataGridViewSelectedRowCollection = Dtgview.SelectedRows
        Try
            For i As Integer = 0 To Selecao.Count - 1
                id = Selecao(i).Cells(0).Value

            Next
            gen.NOrdem = id
            gen.Nfinal = True
            gen.Atualizarpelaordem(id)
            go.finalizado = True
            Frm_doca.id = id
            If Frm_doca.ShowDialog = DialogResult.OK Then
                go.Alterar(id)
                MsgBox("Separação finalizada", MsgBoxStyle.Information, "Score Tecnologia")
            Else
                MsgBox("Não e possivel Finalizar sem informar a doca", MsgBoxStyle.Information, "Score Tecnologia")
            End If
            Limpar()


        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub Dtgview_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Dtgview.CellContentClick

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim id As Integer
            Dim Selecao As DataGridViewSelectedRowCollection = Dtgview.SelectedRows
            For i As Integer = 0 To Selecao.Count - 1
                id = Selecao(i).Cells(0).Value

            Next
            Dim go As New GOrdem
            go.inconsistencia = True
            go.Alterar(id)
            Limpar()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub
End Class