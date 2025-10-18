Imports System.Data.SqlClient
Imports Microsoft.ReportingServices.DataProcessing

Public Class Permission
	Private sql As String
	Private sqltemp As String
	Private sqlcomm As New SqlComandos
	Private Par As New List(Of SqlParameter)
	Private recurso As New Recursos
	Private dr As IDataReader
	Public Property idUsuario As Integer
	Public Property ace As Boolean
	Public Property pce As Boolean
	Public Property ece As Boolean
	Public Property xce As Boolean
	Public Property Acs As Boolean
	Public Property pcs As Boolean
	Public Property ecs As Boolean
	Public Property xcs As Boolean
	Public Property aos As Boolean
	Public Property pos As Boolean
	Public Property eos As Boolean
	Public Property xos As Boolean
	Public Property ac As Boolean
	Public Property pc As Boolean
	Public Property ec As Boolean
	Public Property xc As Boolean
	Public Property ap As Boolean
	Public Property pp As Boolean
	Public Property ep As Boolean
	Public Property xp As Boolean
	Public Property ass As Boolean
	Public Property ps As Boolean
	Public Property es As Boolean
	Public Property xs As Boolean
	Public Property Auditoria As Boolean
	Public Property config As Boolean

	Public Sub Verificar(ByVal iduser As Integer)
		sql = "select * from Permision where idUsuario ='" & iduser & "'"
		If sqlcomm.SqlExistente(sql, Par) = False Then
			gravar(iduser)
		Else
			atualizar(iduser)
		End If

	End Sub
	Public Sub atualizar(ByVal id As Integer)
		Try
			sql = "update permision set "
			sql += " ace= @ace"
			Par.Add(New SqlParameter("@ace", ace))
			sql += ", pce =@pce"
			Par.Add(New SqlParameter("@pce", pce))
			sql += ", ece = @ece"
			Par.Add(New SqlParameter("@ece", ece))
			sql += ", xce = @xce"
			Par.Add(New SqlParameter("@xce", xce))
			sql += ", acs = @acs"
			Par.Add(New SqlParameter("@acs", Acs))
			sql += ", pcs = @pcs"
			Par.Add(New SqlParameter("@pcs", pcs))
			sql += ", ecs =@ecs"
			Par.Add(New SqlParameter("@ecs", ecs))
			sql += ", xcs=@xcs"
			Par.Add(New SqlParameter("@xcs", xcs))
			sql += ", aos=@aos"
			Par.Add(New SqlParameter("@aos", aos))
			sql += ", pos=@pos"
			Par.Add(New SqlParameter("@pos", pos))
			sql += ", eos=@eos"
			Par.Add(New SqlParameter("@eos", eos))
			sql += ", xos=@xos"
			Par.Add(New SqlParameter("@xos", xos))
			sql += ", ac=@ac"
			Par.Add(New SqlParameter("@ac", ac))
			sql += ", pc=@pc"
			Par.Add(New SqlParameter("@pc", pc))
			sql += ", ec=@ec"
			Par.Add(New SqlParameter("@ec", ec))
			sql += ", xc= @xc"
			Par.Add(New SqlParameter("@xc", xc))
			sql += ", ap=@ap"
			Par.Add(New SqlParameter("@ap", ap))
			sql += ", pp=@pp"
			Par.Add(New SqlParameter("@pp", pp))
			sql += ", ep=@ep"
			Par.Add(New SqlParameter("@ep", ep))
			sql += ", xp=@xp"
			Par.Add(New SqlParameter("@xp", xp))
			sql += ", ass=@ass"
			Par.Add(New SqlParameter("@ass", ass))
			sql += ", ps=@ps"
			Par.Add(New SqlParameter("@ps", ps))
			sql += ", es=@es"
			Par.Add(New SqlParameter("@es", es))
			sql += ", xs=@xs"
			Par.Add(New SqlParameter("@xs", xs))
			sql += ", Auditoria=@Auditoria"
			Par.Add(New SqlParameter("@Auditoria", Auditoria))
			sql += ", config=@config"
			Par.Add(New SqlParameter("@config", config))
			sql += "  where idUsuario=@idUsuario"
			Par.Add(New SqlParameter("@idUsuario", id))
			sqlcomm.SqlComando(sql, Par)
		Catch ex As Exception
			recurso.GravarLog(ex.Message)
			Throw ex
		End Try
	End Sub
	Public Sub gravar(ByVal IdUsuer As Integer)
		Try

			sql = " insert into Permision ("
			sqltemp = " ) values ( "

			If Not IsNothing(IdUsuer) Then
				sql += "idUsuario"
				sqltemp += "@idUsuario"
				Par.Add(New SqlParameter("@idUsuario", IdUsuer))
			End If
			If Not IsNothing(ace) Then
				sql += ", ace"
				sqltemp += ", @ace"
				Par.Add(New SqlParameter("@ace", ace))
			End If
			If Not IsNothing(pce) Then
				sql += ", pce"
				sqltemp += ", @pce"
				Par.Add(New SqlParameter("@pce", pce))
			End If
			If Not IsNothing(ece) Then
				sql += ", ece"
				sqltemp += ", @ece"
				Par.Add(New SqlParameter("@ece", ece))
			End If
			If Not IsNothing(xce) Then
				sql += ", xce"
				sqltemp += ", @xce"
				Par.Add(New SqlParameter("@xce", xce))
			End If
			If Not IsNothing(Acs) Then
				sql += ", acs"
				sqltemp += ", @acs"
				Par.Add(New SqlParameter("@acs", Acs))
			End If
			If Not IsNothing(pcs) Then
				sql += ", pcs"
				sqltemp += ", @pcs"
				Par.Add(New SqlParameter("@pcs", pcs))
			End If
			If Not IsNothing(ecs) Then
				sql += ", ecs"
				sqltemp += ", @ecs"
				Par.Add(New SqlParameter("@ecs", ecs))
			End If
			If Not IsNothing(xcs) Then
				sql += ", xcs"
				sqltemp += ", @xcs"
				Par.Add(New SqlParameter("@xcs", xcs))
			End If
			If Not IsNothing(aos) Then
				sql += ", aos"
				sqltemp += ", @aos"
				Par.Add(New SqlParameter("@aos", aos))
			End If
			If Not IsNothing(pos) Then
				sql += ", pos"
				sqltemp += ", @pos"
				Par.Add(New SqlParameter("@pos", pos))
			End If
			If Not IsNothing(eos) Then
				sql += ", eos"
				sqltemp += ", @eos"
				Par.Add(New SqlParameter("@eos", eos))
			End If
			If Not IsNothing(xos) Then
				sql += ", xos"
				sqltemp += ", @xos"
				Par.Add(New SqlParameter("@xos", xos))
			End If
			If Not IsNothing(ac) Then
				sql += ", ac"
				sqltemp += ", @ac"
				Par.Add(New SqlParameter("@ac", ac))
			End If
			If Not IsNothing(pc) Then
				sql += ", pc"
				sqltemp += ", @pc"
				Par.Add(New SqlParameter("@pc", pc))
			End If
			If Not IsNothing(ec) Then
				sql += ", ec"
				sqltemp += ", @ec"
				Par.Add(New SqlParameter("@ec", ec))
			End If
			If Not IsNothing(xc) Then
				sql += ", xc"
				sqltemp += ", @xc"
				Par.Add(New SqlParameter("@xc", xc))
			End If
			If Not IsNothing(ap) Then
				sql += ", ap"
				sqltemp += ", @ap"
				Par.Add(New SqlParameter("@ap", ap))
			End If
			If Not IsNothing(pp) Then
				sql += ", pp"
				sqltemp += ", @pp"
				Par.Add(New SqlParameter("@pp", pp))
			End If

			sql += ", ep"
				sqltemp += ", @ep"
				Par.Add(New SqlParameter("@ep", ep))

			If Not IsNothing(xp) Then
				sql += ", xp"
				sqltemp += ", @xp"
				Par.Add(New SqlParameter("@xp", xp))
			End If
			If Not IsNothing(ass) Then
				sql += ", ass"
				sqltemp += ", @ass"
				Par.Add(New SqlParameter("@ass", ass))
			End If
			If Not IsNothing(ps) Then
				sql += ", ps"
				sqltemp += ", @ps"
				Par.Add(New SqlParameter("@ps", ps))
			End If
			If Not IsNothing(es) Then
				sql += ", es"
				sqltemp += ", @es"
				Par.Add(New SqlParameter("@es", es))
			End If
			If Not IsNothing(xs) Then
				sql += ", xs"
				sqltemp += ", @xs"
				Par.Add(New SqlParameter("@xs", xs))
			End If

			sql += ", Auditoria, config"
			sqltemp += ", @Auditoria, @config"
			Par.Add(New SqlParameter("@Auditoria", Auditoria))
			Par.Add(New SqlParameter("@config", config))
			sql += sqltemp & ")"
			sqlcomm.SqlComando(sql, Par)
		Catch ex As Exception
			recurso.GravarLog(ex.Message)
			Throw ex
		End Try
	End Sub



End Class
