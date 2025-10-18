Imports System.Data.SqlClient
'situação
'0 cadastrado
'1 atrazado
'2 iniciado
'3 finalizado
Public Class EscolherAgenda

    Private sqlcomm As New SqlComandos
    Private Par As New List(Of SqlParameter)
    Private recurso As New Recursos
    Private corD As New Color
    Private CorBt As New Color
    Dim id As Integer
    Dim bt As Button
    Public Iduser As Integer
    Private Sub PreencherBox(ByVal sql As String)
        Dim dr As IDataReader
        Dim texto As String

        Dim doca As String
        Try

            Carga.Visible = True
            Descarga.Visible = True
            PDados.Visible = False
            flpagenda.Controls.Clear()
            Flpdescarga.Controls.Clear()
            dr = sqlcomm.RetornaDataRader(sql, Par)
            While dr.Read
                If Not IsDBNull(dr("doca")) Then
                    doca = dr("doca")
                Else
                    doca = "Sem Doca"
                End If
                Verificarcor(dr("Situacao"), doca)
                texto = "Moto.: " & dr("Motorista") & vbCrLf &
                   "Ag: " & dr("Previsao") & vbCrLf & "Veiculo: " & dr("veiculo") & vbCrLf &
                   " Doca: " & doca
                If Not IsDBNull(dr("atividade")) Then
                    Select Case dr("atividade")
                        Case "Carga"
                            criar_Botão(texto, dr("Id"), CorBt, flpagenda)
                        Case "Descarga"
                            criar_Botão(texto, dr("Id"), CorBt, Flpdescarga)
                    End Select


                End If

            End While

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub
    Private Sub limpar()
        TxtMotorista.Clear()
        TxtVolume.Clear()
        txtVeiculo.Clear()
        Txtcliente.Clear()
        TxtDoca.Clear()
        txtatividade.Clear()
        txtagendado.Clear()
        txtprevisao.Clear()
        TxtMotorista.DataBindings.Clear()
        TxtVolume.DataBindings.Clear()
        txtVeiculo.DataBindings.Clear()
        Txtcliente.DataBindings.Clear()
        TxtDoca.DataBindings.Clear()
        txtatividade.DataBindings.Clear()
        txtagendado.DataBindings.Clear()
        txtprevisao.DataBindings.Clear()
    End Sub
    Private Sub Pesquisa_Unica(ByVal sql As String)
        Dim ds As New DataSet
        Try
            limpar()

            Carga.Visible = False
            Descarga.Visible = False
            PDados.Visible = True
            ds = sqlcomm.RetornaDataSet(sql, Par)
            TxtMotorista.DataBindings.Add("text", ds.Tables(0), "Motorista")
            TxtVolume.DataBindings.Add("text", ds.Tables(0), "Volume")
            txtVeiculo.DataBindings.Add("text", ds.Tables(0), "veiculo")
            Txtcliente.DataBindings.Add("text", ds.Tables(0), "cliente")
            TxtDoca.DataBindings.Add("text", ds.Tables(0), "doca")
            txtatividade.DataBindings.Add("text", ds.Tables(0), "atividade")
            txtagendado.DataBindings.Add("text", ds.Tables(0), "Agenda")
            txtprevisao.DataBindings.Add("text", ds.Tables(0), "previsao")
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub
    Private Sub Verificarcor(ByVal situacao As Integer, ByVal doca As String)
        corD = Color.GreenYellow
        CorBt = Color.Silver
        Select Case situacao
            Case 0
                corD = Color.GreenYellow
                CorBt = Color.Green
            Case 1
                CorBt = Color.Orange
            Case 2
                corD = Color.Red
                CorBt = Color.Gold
            Case 3
                corD = Color.GreenYellow
                CorBt = Color.Silver
        End Select
        Select Case doca
            Case "D-49"
                d49.BackColor = corD
            Case "D-50"
                d50.BackColor = corD
            Case "D-51"
                d51.BackColor = corD
            Case "D-52"
                d52.BackColor = corD
            Case "D-53"
                d53.BackColor = corD
            Case "D-54"
                d54.BackColor = corD
            Case "D-55"
                d55.BackColor = corD
            Case "D-56"
                d56.BackColor = corD
            Case "D-57"
                d57.BackColor = corD
            Case "D-58"
                d58.BackColor = corD
            Case "D-59"
                d59.BackColor = corD
            Case "D-60"
                d60.BackColor = corD
        End Select
    End Sub
    Private Sub EscolherAgenda_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim sql As String
        Dim DTP As New DateTimePicker

        DTP.Format = DateTimePickerFormat.Short
        DTP.Size = New Size(80, 20)
        DTP.Name = "DtpPesquisa"
        AddHandler DTP.ValueChanged, AddressOf Tsdtp_click
        Dim TSDTP As New ToolStripControlHost(DTP)
        TSDTP.Alignment = ToolStripItemAlignment.Right
        TsEstatus.Items.Add(TSDTP)

        sql = "select * from CadAgenda where situacao < '4' ORDER by previsao "
        PreencherBox(sql)


    End Sub
    Private Sub Tsdtp_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim sql As String
        sql = "select * from CadAgenda where situacao < '4' and previsao = '" & sender.value & "' ORDER by previsao "
        PreencherBox(sql)
    End Sub
    Private Sub criar_Botão(ByVal texto As String, ByVal nome As String, ByVal cor As Color, ByVal flp As FlowLayoutPanel)
        bt = New Button
        bt.Text = texto
        bt.Name = nome
        bt.ForeColor = Color.Black
        bt.BackColor = cor
        bt.Size = New Size(150, 70)
        bt.Font = New Font("Verdana", 8, FontStyle.Bold)
        bt.FlatStyle = FlatStyle.Flat
        bt.FlatAppearance.BorderSize = 0
        AddHandler bt.Click, AddressOf botao_Click
        flp.Controls.Add(bt)
    End Sub
    Private Sub botao_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim sql As String
        sql = "select * from CadAgenda where id= '" & sender.name & "'"
        Pesquisa_Unica(sql)
        id = sender.name

    End Sub

    Private Sub gbcarga_Enter(sender As Object, e As EventArgs)

    End Sub

    Private Sub EscolherAgenda_MouseCaptureChanged(sender As Object, e As EventArgs) Handles Me.MouseCaptureChanged
        '   gbcarga.Size = New Drawing.Size(sender.Size.Width, sender.Size.Height / 2)
        '   GbDescarga.Size = New Drawing.Size(sender.Size.Width, sender.Size.Height / 2)
    End Sub

    Private Sub CmdVoltar_Click(sender As Object, e As EventArgs) Handles CmdVoltar.Click
        Dim sql As String
        sql = "select * from CadAgenda where situacao < '4' ORDER by previsao "
        PreencherBox(sql)
        id = 0
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim grav As New Grav_agenda
        Dim sql As String
        If LoginAg.ShowDialog = DialogResult.OK Then
            grav.Situacao = 2
            grav.IdUsuarioInicial = Iduser
            grav.Inicio(id)
            sql = "select * from CadAgenda where situacao < '4' ORDER by previsao "
            PreencherBox(sql)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim grav As New Grav_agenda
        Dim sql As String
        If LoginAg.ShowDialog = DialogResult.OK Then
            grav.Situacao = 3
            grav.idusuariofinal = Iduser
            grav.Final(id)
            Verificarcor(3, TxtDoca.Text)

            sql = "select * from CadAgenda where situacao < '4' ORDER by previsao "
            PreencherBox(Sql)
        End If
    End Sub
End Class