Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox
Imports System.Windows.Media.Animation

Public Class Frm_Historico
    Private sql As String
    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private corD As New Color
    Private CorBt As New Color
    Dim descconcluir As Integer = 0
    Dim descfalta As Integer = 0
    Dim cargaconcluir As Integer = 0
    Dim cargafalta As Integer = 0
    Dim sepconcluir As Integer = 0
    Dim sepfalta As Integer = 0
    Dim totalconcluir As Integer = 0
    Dim totalfalta As Integer = 0
    Dim tempo As TimeSpan
    Dim caltempo As Integer
    Private Sub Limparcor(ByVal root As Control)
        For Each Ctrl As Control In root.Controls

            If TypeOf Ctrl Is Label Then
                CType(Ctrl, Label).BackColor = Color.Silver
            End If
        Next
        corD = Color.WhiteSmoke
        CorBt = Color.Silver
    End Sub
    Private Function converthoras(ByVal tempo As TimeSpan, ByVal contador As Integer) As TimeSpan
        Dim media As New TimeSpan(0, 0, 0)
        If tempo.Ticks > 0 Then
            media = New TimeSpan(tempo.Ticks / contador)
        End If
        Return media
    End Function
    Private Sub calcular()

        For Each row As DataGridViewRow In DtgCarga.Rows
            Verificarcor(row.Cells(10).Value, row.Cells(6).Value)

            Select Case row.Cells(10).Value
                Case 0
                    cargafalta += row.Cells(3).Value
                Case 1
                    cargafalta += row.Cells(3).Value
                Case 2
                    cargafalta += row.Cells(3).Value
                Case 3
                    cargaconcluir += row.Cells(3).Value
            End Select
            For i As Integer = 0 To 9
                row.Cells(i).Style.BackColor = CorBt
            Next
        Next
        For Each row As DataGridViewRow In DtgDescarga.Rows
            Verificarcor(row.Cells(10).Value, row.Cells(6).Value)
            Select Case row.Cells(10).Value
                Case 0
                    descfalta += row.Cells(3).Value
                Case 1
                    descfalta += row.Cells(3).Value
                Case 2
                    descfalta += row.Cells(3).Value
                Case 3
                    descconcluir += row.Cells(3).Value
            End Select
            For i As Integer = 0 To 9
                row.Cells(i).Style.BackColor = CorBt
            Next
        Next

        LbDescargo.Text = descfalta & "/" & descconcluir + descfalta + 1
        LbCargo.Text = cargafalta & "/" & cargafalta + cargaconcluir + 1
        LbTotal.Text = cargaconcluir + descconcluir & "/" & cargafalta + cargaconcluir + descconcluir + descfalta + 1

        Pbcargo.Maximum = cargafalta + cargaconcluir + 1
        Pbcargo.Value = cargaconcluir

        Pbdescargo.Maximum = descconcluir + descfalta + 1
        Pbdescargo.Value = descconcluir

        Pbtotal.Maximum = cargafalta + cargaconcluir + descconcluir + descfalta + 1
        Pbtotal.Value = cargaconcluir + descconcluir

    End Sub
    Private Sub Verificarcor(ByVal situacao As Integer, ByVal doca As String)
        corD = Color.GreenYellow
        CorBt = Color.Silver
        Select Case situacao
            Case 0
                corD = Color.WhiteSmoke
                CorBt = Color.Silver
            Case 1
                CorBt = Color.Orange
            Case 2
                corD = Color.Yellow
                CorBt = Color.Gold
            Case 3
                corD = Color.WhiteSmoke
                CorBt = Color.YellowGreen
        End Select
        Select Case doca
            Case "D-49"
                lB49.BackColor = corD
            Case "D-50"
                lB50.BackColor = corD
            Case "D-51"
                lB51.BackColor = corD
            Case "D-52"
                lB52.BackColor = corD
            Case "D-53"
                lB53.BackColor = corD
            Case "D-54"
                lB54.BackColor = corD
            Case "D-55"
                lB55.BackColor = corD
            Case "D-56"
                lB56.BackColor = corD
            Case "D-57"
                lB57.BackColor = corD
            Case "D-58"
                lB58.BackColor = corD
            Case "D-59"
                lB59.BackColor = corD
            Case "D-60"
                lB60.BackColor = corD
        End Select
    End Sub
    Private Sub Frm_Historico_SizeChanged(sender As Object, e As EventArgs) Handles Me.SizeChanged
        gbcarga.Size = New Size(Me.Size.Width, (Me.Size.Height - PVisual.Size.Height) / 2)
        gbdescarga.Size = New Size(Me.Size.Width, (Me.Size.Height - PVisual.Size.Height) / 2)

    End Sub
    Private Sub preencher()

        Dim temp As TimeSpan
        Dim conf As String
        Dim t As DateTime
        Dim it As DateTime
        Dim dr As IDataReader
        Dim ds As New DataSet
        Try
            tempo = New TimeSpan
            caltempo = 0
            descfalta = 0
            descconcluir = 0
            cargaconcluir = 0
            cargafalta = 0
            totalconcluir = 0
            totalfalta = 0
            sepconcluir = 0
            sepfalta = 0
            DtgCarga.Rows.Clear()
            DtgDescarga.Rows.Clear()
            Limparcor(Me)
            sql = "select * from CadAgenda where cast(previsao as date) = '" & DTpData.Value.ToShortDateString & "'"
            dr = sqlcomm.RetornaDataRader(sql, Par)
            While dr.Read
                temp = Nothing
                If dr("Situacao") > 1 Then
                    sql = "select * from Cadusuario where id='" & dr("IdUsuarioInicial") & "'"
                    ds = sqlcomm.RetornaDataSet(sql, Par)
                Else
                    ds.Clear()
                    ds = Nothing
                End If
                If Not IsNothing(ds) Then
                    conf = ds.Tables(0).Rows(0).ItemArray(1).ToString()
                Else
                    conf = Nothing
                End If
                If Not IsDBNull(dr("Atividade")) Then
                    Select Case dr("Atividade")
                        Case "Carga"
                            If Not IsDBNull(dr("datainicial")) Then t = dr("datainicial")
                            If Not IsDBNull(dr("DataFinal")) Then
                                it = dr("DataFinal")
                                temp = it.Subtract(t)
                                tempo += temp
                                caltempo += 1
                            End If
                            DtgCarga.Rows.Add(dr("motorista"), dr("veiculo"), dr("Cliente"), dr("volume"), dr("datainicial"), dr("DataFinal"), dr("doca"), conf, dr("Previsao"), temp.ToString("hh\:mm\:ss"), dr("situacao"))

                        Case "Descarga"
                            If Not IsDBNull(dr("datainicial")) Then t = dr("datainicial")
                            If Not IsDBNull(dr("DataFinal")) Then
                                it = dr("DataFinal")
                                temp = it.Subtract(t)
                                tempo += temp
                                caltempo += 1
                            End If
                            DtgDescarga.Rows.Add(dr("motorista"), dr("veiculo"), dr("Cliente"), dr("volume"), dr("datainicial"), dr("DataFinal"), dr("doca"), conf, dr("Previsao"), temp.ToString("hh\:mm\:ss"), dr("situacao"))

                    End Select
                End If
            End While

            calcular()
            LbMedia.Text = converthoras(tempo, caltempo).ToString("hh\:mm\:ss")
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub
    Private Sub Frm_Historico_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DTpData.Value = "02/10/2024"
        preencher()
    End Sub
    Private Sub DTpData_ValueChanged(sender As Object, e As EventArgs) Handles DTpData.ValueChanged
        preencher()
    End Sub
    Private Sub DTpData_DropDown(sender As Object, e As EventArgs) Handles DTpData.DropDown

    End Sub
End Class