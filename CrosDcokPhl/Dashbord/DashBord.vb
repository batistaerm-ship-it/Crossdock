Imports System.Data.SqlClient

'situação
'0 cadastrado
'1 atrazado
'2 iniciado
'3 finalizado
Public Class DashBord
    Private lb As LinkLabel

    Private cor2 As New Color
    Private COLUNA As Integer
    Private LINHA As Integer
    Private Sub limpar(ByVal root As Control)
        For Each Ctrl As Control In root.Controls

            If TypeOf Ctrl Is LinkLabel Then
                CType(Ctrl, LinkLabel).Hide()

            End If
        Next
    End Sub
    Private Sub Hr(ByVal previsao As DateTime)
        Dim tp As DateTime = previsao.ToShortTimeString
        If tp.Hour = 6 Then
            LINHA = 1
        ElseIf tp.Hour = 7 Then
            LINHA = 2
        ElseIf tp.Hour = 8 Then
            LINHA = 3
        ElseIf tp.Hour = 9 Then
            LINHA = 4
        ElseIf tp.Hour = 10 Then
            LINHA = 5
        ElseIf tp.Hour = 11 Then
            LINHA = 6
        ElseIf tp.Hour = 12 Then
            LINHA = 7
        ElseIf tp.Hour = 13 Then
            LINHA = 8
        ElseIf tp.Hour = 14 Then
            LINHA = 9
        ElseIf tp.Hour = 15 Then
            LINHA = 10
        ElseIf tp.Hour = 16 Then
            LINHA = 11
        ElseIf tp.Hour = 17 Then
            LINHA = 12
        ElseIf tp.Hour = 18 Then
            LINHA = 13
        ElseIf tp.Hour = 19 Then
            LINHA = 14
        ElseIf tp.Hour = 20 Then
            LINHA = 15
        End If
    End Sub
    Private Sub dc(ByVal doca As String)
        Select Case doca
            Case "D-49"
                COLUNA = 1
            Case "D-50"
                COLUNA = 2
            Case "D-51"
                COLUNA = 3
            Case "D-52"
                COLUNA = 4
            Case "D-52"
                COLUNA = 5
            Case "D-54"
                COLUNA = 6
            Case "D-55"
                COLUNA = 7
            Case "D-56"
                COLUNA = 8
            Case "D-57"
                COLUNA = 9
            Case "D-58"
                COLUNA = 10
            Case "D-59"
                COLUNA = 11
            Case "D-60"
                COLUNA = 12
        End Select
    End Sub
    Private Function stc(ByVal situacao As Integer, ByVal previsao As DateTime) As Color
        Dim retorno As New Color
        If previsao.ToShortTimeString < DateTime.Now.ToShortTimeString And situacao = 0 Then
            situacao = 1
        End If
        Select Case situacao
            Case 0
                retorno = Color.Silver
                cor2 = Color.WhiteSmoke
            Case 1
                retorno = Color.Orange
                cor2 = Color.OrangeRed
            Case 2
                retorno = Color.Gold
                cor2 = Color.Yellow
            Case 3
                retorno = Color.Green
                cor2 = Color.YellowGreen
        End Select
        Return retorno
    End Function
    Private Sub criarLb()
        Dim sql As String
        Dim sqlcomm As New SqlComandos
        Dim Par As New List(Of SqlParameter)
        Dim recurso As New Recursos
        Dim dr As IDataReader
        Dim ds As New DataSet
        Dim texto As String
        LINHA = 0
        COLUNA = 0

        limpar(Me)
        sql = "select * from CadAgenda "
        dr = sqlcomm.RetornaDataRader(sql, Par)
        While dr.Read
            lb = New LinkLabel
            If dr("Situacao") > 1 Then
                sql = "select * from Cadusuario where id='" & dr("IdUsuarioInicial") & "'"
                ds = sqlcomm.RetornaDataSet(sql, Par)
            Else
                ds.Clear()
            End If
            If ds.Tables(0).Rows.Count > 0 Then
                texto = dr("Cliente") & vbCrLf &
          "Carro:" & dr("veiculo") & vbCrLf &
          "M: " & dr("Motorista") & vbCrLf
                texto += "Conf: " & ds.Tables(0).Rows(0).ItemArray(1).ToString()
            Else
                texto = dr("Cliente") & " V: " & dr("Volume") & vbCrLf &
          "Atv: " & dr("Atividade") & vbCrLf &
          "M: " & dr("Motorista")
            End If

            dc(dr("Doca"))
            Hr(dr("previsao"))


            lb.Text = texto
            lb.Font = New Font("Arial", 9)
            lb.Name = dr("id")
            lb.BackColor = stc(dr("Situacao"), dr("Previsao"))
            lb.AutoSize = True
            TLPDados.Controls.Add(lb, COLUNA, LINHA)
            TLPDados.Refresh()
        End While

    End Sub

    Private Sub Form1_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
        criarLb()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        criarLb()
    End Sub
End Class
