Imports System.Data.SqlClient
Imports System.Diagnostics.Eventing.Reader

Public Class Cad_Usuario
    Dim recurso As New Recursos
    Public id As Integer
    Private Sub limpar(ByVal root As Control)

        For Each ctrl As Control In root.Controls
            limpar(ctrl)
            If TypeOf ctrl Is TextBox Then
                CType(ctrl, TextBox).Text = String.Empty
            End If
            If TypeOf ctrl Is CheckBox Then
                CType(ctrl, CheckBox).Checked = False
            End If
        Next ctrl
        txtcpf.Clear()
    End Sub
    Private Sub Abl(ByVal root As Control, ByVal Cond As Boolean)
        For Each Ctrl As Control In root.Controls
            Abl(Ctrl, Cond)
            If TypeOf Ctrl Is TextBox Then
                CType(Ctrl, TextBox).Enabled = Cond
            ElseIf TypeOf Ctrl Is CheckBox Then
                CType(Ctrl, CheckBox).Enabled = Cond
            End If
        Next
        txtcpf.Enabled = Cond
    End Sub
    Private Sub CmdAdd_Click(sender As Object, e As EventArgs) Handles CmdAdd.Click
        Dim guser As New usuario
        Dim gperm As New Permission
        Dim validar As New Validar_Cnpj_Cpf

        Dim iduser As Integer
        Try
            If CmdAdd.Text = "Novo" Then
                CmdAdd.Text = "Salvar"
                CmdAdd.Image = My.Resources.Salvar
                CmdPesquisar.Enabled = False
                id = 0
                limpar(Me)
                Abl(Me, True)
            ElseIf CmdAdd.Text = "Salvar" Then
                guser.nome = txtnome.Text
                If validar.ValidaCPF(txtcpf.Text) = True Then
                    guser.cpf = txtcpf.Text
                    EPSenha.SetError(txtcpf, "")
                Else
                    EPSenha.SetError(txtcpf, "Cpf Invalido")
                    txtcpf.Focus()
                    Exit Sub
                End If
                guser.login = txtlogin.Text
                If txtsenha.Text = txtconfi.Text Then
                    guser.senha = recurso.EncryptData(txtsenha.Text)
                Else
                    EPSenha.SetError(txtsenha, "Senha Não São Iguais")
                    txtsenha.Focus()
                    Exit Sub
                End If
                iduser = id
                iduser = guser.GRAVAR(id)
                gperm.ace = chkace.Checked
                gperm.pce = chkpce.Checked
                gperm.ece = chkece.Checked
                gperm.xce = chkxce.Checked
                gperm.Acs = chkacs.Checked
                gperm.pcs = chkpcs.Checked
                gperm.ecs = chkecs.Checked
                gperm.xcs = chkxcs.Checked
                gperm.aos = chkaos.Checked
                gperm.pos = chkpos.Checked
                gperm.eos = chkeos.Checked
                gperm.xos = chkxos.Checked
                gperm.ac = chkac.Checked
                gperm.pc = chkpc.Checked
                gperm.ec = chkec.Checked
                gperm.xc = chkxc.Checked
                gperm.ap = chkap.Checked
                gperm.ep = chkep.Checked
                gperm.pp = chkpp.Checked
                gperm.xp = chkxp.Checked
                gperm.ass = chkas.Checked
                gperm.es = chkes.Checked
                gperm.ps = chkps.Checked
                gperm.xs = chkxs.Checked
                gperm.Auditoria = chkrelatorio.Checked
                gperm.config = ChkConfig.Checked
                gperm.Verificar(iduser)
                Call CmdCancelar_Click(sender, e)

            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Score Tecnologia")
        End Try
    End Sub

    Private Sub CmdCancelar_Click(sender As Object, e As EventArgs) Handles CmdCancelar.Click
        limpar(Me)
        Abl(Me, False)
        CmdAdd.Image = My.Resources.Novo
        CmdAdd.Text = "Novo"
        CmdPesquisar.Image = My.Resources.Pesquisa
        CmdPesquisar.Text = "Pesquisar"
        CmdPesquisar.Enabled = True
        CmdExcluir.Enabled = False


    End Sub

    Private Sub Cad_Usuario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        recurso.CodigoEncrypt("16^32 = 3,4028236692093846346337460743177e+38")
    End Sub

    Private Sub CmdPesquisar_Click(sender As Object, e As EventArgs) Handles CmdPesquisar.Click
        Dim sql As String
        Dim sqlcomm As New SqlComandos
        Dim Par As New List(Of SqlParameter)
        Dim dr As IDataReader
        Try
            If CmdPesquisar.Text = "Pesquisar" Then
                If Frm_Pesquisar.ShowDialog() = DialogResult.OK Then
                    sql = "select * from Cadusuario inner join permision on(cadusuario.id=permision.idusuario)
where cadusuario.id='" & id & "'"
                    dr = sqlcomm.RetornaDataRader(sql, Par)
                    While dr.Read
                        If Not IsDBNull(dr("nome")) Then txtnome.Text = dr("nome")
                        If Not IsDBNull(dr("cpf")) Then txtcpf.Text = dr("cpf")
                        If Not IsDBNull(dr("login")) Then txtlogin.Text = dr("login")
                        If Not IsDBNull(dr("senha")) Then
                            txtsenha.Text = recurso.DecryptData(dr("senha"))
                            txtconfi.Text = recurso.DecryptData(dr("senha"))
                        End If
                        chkace.Checked = dr("ace")
                        chkece.Checked = dr("ece")
                        chkpce.Checked = dr("pce")
                        chkxce.Checked = dr("xce")
                        chkacs.Checked = dr("acs")
                        chkpcs.Checked = dr("pcs")
                        chkecs.Checked = dr("ecs")
                        chkxcs.Checked = dr("xcs")
                        chkaos.Checked = dr("aos")
                        chkpos.Checked = dr("pos")
                        chkeos.Checked = dr("eos")
                        chkxos.Checked = dr("xos")
                        chkac.Checked = dr("ac")
                        chkpc.Checked = dr("pc")
                        chkec.Checked = dr("ec")
                        chkxc.Checked = dr("xc")
                        chkap.Checked = dr("ap")
                        chkpp.Checked = dr("pp")
                        chkep.Checked = dr("ep")
                        chkxp.Checked = dr("xp")
                        chkas.Checked = dr("ass")
                        chkes.Checked = dr("es")
                        chkps.Checked = dr("ps")
                        chkxs.Checked = dr("xs")
                        chkrelatorio.Checked = dr("Auditoria")
                        ChkConfig.Checked = dr("config")
                    End While

                    CmdPesquisar.Text = "Editar"
                    CmdPesquisar.Image = My.Resources.Editar
                    CmdExcluir.Enabled = True
                End If

            Else
                CmdAdd.Text = "Salvar"
                Abl(Me, True)
                CmdAdd.Image = My.Resources.Salvar
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Score Tecnologia")
        End Try
    End Sub

    Private Sub CmdExcluir_Click(sender As Object, e As EventArgs) Handles CmdExcluir.Click
        Dim sql As String

        Dim sqlcomm As New SqlComandos
        Dim Par As New List(Of SqlParameter)
        Dim recurso As New Recursos
        Select Case CmdExcluir.Text
            Case "Excluir"
                Select Case MsgBox("Tem Certeza que gostaria de excluir o Usuario " & txtnome.Text, MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "Pdv Score Tecnologia")
                    Case MsgBoxResult.Yes
                        sql = "delete from Cadusuario where id=@id"
                        Par.Add(New SqlParameter("@Id", id))
                        sqlcomm.SqlComando(sql, Par)
                        sql = "delete from permision where idUsuario=@id"
                        Par.Add(New SqlParameter("@Id", id))
                        sqlcomm.SqlComando(sql, Par)
                        limpar(Me)
                        Abl(Me, False)
                        Call CmdCancelar_Click(sender, e)
                    Case MsgBoxResult.No
                        Exit Sub
                End Select
        End Select
    End Sub
End Class