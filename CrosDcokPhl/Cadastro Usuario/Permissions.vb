Imports System.Data.SqlClient
Imports System.Security.Cryptography
Public Class Permissions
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
	Public Sub Pesquisar()

		Try
			sql = "select * from Permision where idUsuario ='" & idUsuario & "'"
			dr = sqlcomm.RetornaDataRader(sql, Par)
			While dr.Read
				ace = dr("ace")
				pce = dr("pce")
				ece = dr("ece")
				xce = dr("xce")
				Acs = dr("acs")
				pcs = dr("pcs")
				ecs = dr("ecs")
				xcs = dr("xcs")
				aos = dr("aos")
				pos = dr("pos")
				eos = dr("eos")
				xos = dr("xos")
				ac = dr("ac")
				pc = dr("pc")
				ec = dr("ec")
				xc = dr("xc")
				ap = dr("ap")
				pp = dr("pp")
				ep = dr("ep")
				xp = dr("xp")
				ass = dr("ass")
				ps = dr("ps")
				es = dr("es")
				xs = dr("xs")
				Auditoria = dr("auditoria")
				config = dr("config")
			End While
		Catch ex As Exception
			Throw ex
			recurso.GravarLog(ex.Message)
		End Try
	End Sub
End Class
