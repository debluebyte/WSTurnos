Imports System.Web.Services
Imports System.Web.Script.Services
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports Newtonsoft.Json
Imports System.IO
Imports System.Globalization


' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
'<System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class wa
    Inherits WebService
    'Dim strCon As String = My.Settings.SRV9000_PRO
    Dim strCon As String = My.Settings.SRVCOMBOT
    'Public Cnn As SqlClient.SqlConnection
    Public Cmd As SqlClient.SqlCommand
    Public Da As SqlClient.SqlDataAdapter

    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub CustomQuery(Cadena As String, Tipo As String)


        Context.Response.ContentType = "application/json; charset=utf-8"

        If Tipo = "Q" Then
            Context.Response.Write(LeerDatos(Cadena))
        Else
            Context.Response.Write(Ejecutar(Cadena))
        End If

        'Context.Response.End()

    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub MundialCustomQuery(Cadena As String, Tipo As String)
        Dim lDb As New clsDatabase

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Context.Response.ContentType = "application/json; charset=utf-8"

        If Tipo = "Q" Then
            Context.Response.Write(LeerDatos(Cadena, lDb.Cnn))
        Else
            Context.Response.Write(Ejecutar(Cadena, lDb.Cnn))
        End If

        'Context.Response.End()

    End Sub


    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub BuscarPaciente(dni As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_IVRBuscarPaciente '" & dni & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()> _
    Public Sub LeerResultadosMundial(Fase As String)
        Dim lDb As New clsDatabase
        Dim Cadena As String
        If Fase = "1" Then
            Cadena = "select u.Nombre, count(j.id) Jugados, sum(puntosresul) [Ptos x Resultado], sum(puntosgoles) [Ptos x Goles], sum(puntosresul+puntosgoles) [Ptos Totales], u.id"
            Cadena &= " from jugadas j right join usuarios u on jugador=u.id and puntosresul Is Not null "
            Cadena &= " where j.idPartido not in (select id from partidos where Grupo in ('8','4','3','2','1'))"
            Cadena &= " group by u.Nombre, u.id order by 5 desc"
        Else
            Cadena = "select u.Nombre, count(j.id) Jugados, sum(puntosresul) [Ptos x Resultado], sum(puntosgoles) [Ptos x Goles], sum(puntosresul+puntosgoles) [Ptos Totales], u.id"
            Cadena &= " from jugadas j right join usuarios u on jugador=u.id and puntosresul Is Not null "
            Cadena &= " where j.idPartido in (select id from partidos where Grupo in ('8','4','3','2','1'))"
            Cadena &= " group by u.Nombre, u.id order by 5 desc"
        End If


        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String

        Try
            Respuesta = LeerDatos(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)

    End Sub
    <WebMethod()> _
    Public Sub LeerPartidosGanados()
        Dim lDb As New clsDatabase
        Dim Cadena As String = "select p.id, '' flaglocal,p.Local,p.golLocal GolL, p.golVisita GolV,p.Visitante, '' flagvisita, convert(varchar,p.fecha, 103) + ' '+ left(p.Hora, 5)+'Hs' Fecha, case ISNULL(p.resultado,'') when '' then '' else convert(varchar, count(j.jugador)) end Ganadores from "
        Cadena &= " partidos p left join jugadas j on p.id=j.idpartido and p.resultado=j.resultado"
        Cadena &= " where 1=1 " 'p.resultado Is Not null"
        Cadena &= " group by p.id, p.local, p.visitante, p.resultado, p.fecha, p.golLocal, p.golVisita, p.Hora"

        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String

        Try
            Respuesta = LeerDatos(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)

    End Sub
    <WebMethod()> _
    Public Sub LeerResultadosGanados(idPartido As String)
        Dim lDb As New clsDatabase
        Dim Cadena As String = "select u.Nombre, golesl Local, golesv Visitante,"
        Cadena &= " case when golesv=golvisita and golesl=gollocal then 5 else 3 end Puntos"
        Cadena &= " from jugadas j left join partidos p on j.idpartido=p.id inner join Usuarios u on j.jugador=u.id"
        Cadena &= " where p.id = " & idPartido & " And p.resultado = j.resultado"


        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String

        Try
            Respuesta = LeerDatos(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)

    End Sub
    <WebMethod()> _
    Public Sub LeerJugadoresGanados(jugador As String)
        Dim lDb As New clsDatabase
        Dim Cadena As String = "select p.id ID, local + ' - ' + visitante Partido, convert(varchar, fecha,103) Fecha, "
        Cadena &= " convert(varchar,j.golesl)+' - '+convert(varchar,j.golesv) Apuesta,"
        Cadena &= " convert(varchar,p.gollocal)+' - '+convert(varchar,p.golvisita) Resultado,"
        Cadena &= " case when j.resultado <> p.resultado then 0 else "
        Cadena &= " case when golesv=golvisita and golesl=gollocal then 5 else case isnull(p.resultado,'') when '' then 0 else 3 end end "
        Cadena &= " end Puntos"
        Cadena &= " from jugadas j left join partidos p on j.idpartido=p.id"
        Cadena &= " where j.jugador='" & jugador & "'"


        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String

        Try
            Respuesta = LeerDatos(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)

    End Sub

    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub OfertaTurnos(Centro As String, Desde As String, Categoria As Integer, Especialidad As String, Dia As Integer, Profesional As Integer, Modulos As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC [" & Centro & "].ds.dbo.WA_TurnosLibres '" & Desde & "','" & Categoria & "','" & Especialidad & "','" & Dia & "','" & Profesional & "','" & Modulos & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub OfertaTurnosxDia(Centro As String, Dia As String, Especialidad As String, Profesional As Integer, Modulos As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC [" & Centro & "].ds.dbo.WA_TurnosLibresxDia '" & Dia & "','" & Profesional & "','" & Especialidad & "', " & Modulos
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub Especialidades(esMenor As String)
        Dim respuesta As String

        If String.IsNullOrEmpty(esMenor) Then
            esMenor = "0"
        End If
        If esMenor <> "0" Then
            esMenor = "1"
        End If
        'Dim str As String = "exec WA_Especialidades null"
        Dim str As String = "exec WA_Especialidades_MenorMayor null, " + esMenor

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub OpcionesEspecialidades(Codigo As String)
        Dim respuesta As String

        Dim str As String = "if exists(select 1 from  TB_EspecOpciones where idEspecialidad='" & Codigo & "') "
        str &= " select idEspCons ID,  Opcion, Modulos from tb_especopciones where idEspecialidad='" & Codigo & "' "
        str &= " else select distinct 0 ID,'Práctica odontológica' Opcion, 1 Modulos "

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub IngresarInfo(Centro As String, DNI As String, Prepaga As String, Nombre As String, Apellido As String, Telefono As String,
                            Mail As String, Especialidad As String, Motivo As String, EspecOriginal As String, Derivacion As String)
        Dim oCen As New clsCentros, lDB As New clsDatabase
        Dim respuesta As String

        oCen.SetCentro(Centro)
        If oCen.Conectado(oCen.ID) Then
            Dim str As String
            str = "exec WA_IngresoWeb '" & Centro & "','" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "', '" & Mail & "','" & Especialidad & "', '" & Motivo & "', '" & EspecOriginal & "', 'BOT', '" & Derivacion & "'"
            'str = "exec SP_IVR_IngresoWeb '" & Centro & "','" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "'"

            Try
                lDB.AbrirConexion(oCen.ConnStr)
                respuesta = LeerDatos(str, lDB.Cnn)
                lDB.Cerrar()
            Catch ex As Exception
                respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
                'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
            End Try
        Else
            respuesta = "{""error"":""" & "Centro temporalmente sin conexión" & "]""}"
        End If

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub

    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub BuscarRX(DNI As String)
        Dim respuesta As String

        Dim str As String = "EXEC WA_BuscarRXs '" & DNI & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub DevolverRX(Centro As String, Ruta As String)
        Dim respuesta As String, oCen As New clsCentros, Archivo As String = New FileInfo(Ruta).Name
        Dim DirBase As String = "\\192.168.0.6\wwwroot\www.dentalsystem.com.ar\RX"

        Try
            oCen.SetCentro(Centro)
            If Dir(DirBase, FileAttribute.Directory) <> "" Then
                If Dir(DirBase & "\" & Ruta.Replace(Archivo, ""), FileAttribute.Directory) = "" Then
                    My.Computer.FileSystem.CreateDirectory(DirBase & "\" & Ruta.Replace(Archivo, ""))
                End If
                If Dir(DirBase & "\" & Ruta, FileAttribute.Archive) = "" Then
                    My.Computer.FileSystem.CopyFile(oCen.RutaSidexis & "\" & Ruta, DirBase & "\" & Ruta, True)
                End If

                respuesta = "{""Link"":""" & "https://www.dentalsystem.com.ar/RX/" & Ruta & """}"
            Else
                respuesta = "NO"
            End If
            'respuesta = LeerDatos(Str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub LeerPrepagas(codigo As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_IVR_Prepagas '" & codigo & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub LeerEspecialidades(codigo As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_IVR_Especialidades '" & codigo & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub


    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub ConfirmarTurno(Centro As String, DNI As Long, Dia As String, Espec As String, Prof As Integer, Accion As Integer)
        Dim respuesta As String

        Dim str As String

        str = "EXEC WA_ConfirmaTurno '" & Centro & "','" & DNI & "', '" & Dia & "','" & Espec & "','" & Prof & "','" & Accion & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub AltaPaciente(DNI As Long, Nombre As String, Apellido As String, Prepaga As String, Telefono As String, Mail As String,
                            FechaNacimiento As String)
        Dim respuesta As String, oCen As New clsCentros, Centros As List(Of clsCentros)
        Dim lDB As New clsDatabase, Dt As DataTable

        Dim str As String

        Centros = oCen.Info
        For Each o As clsCentros In Centros
            If oCen.Conectado(o.ID) Then
                lDB.AbrirConexion(o.ConnStr)
                Nombre = Nombre.Replace("'", "´")
                Apellido = Apellido.Replace("'", "´")
                Telefono = Telefono.Replace("-", "")

                Dim fNacimiento As DateTime
                Try
                    fNacimiento = DateTime.ParseExact(FechaNacimiento, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                Catch ex As Exception
                    fNacimiento = DateTime.ParseExact("01/01/1900", "dd/MM/yyyy", CultureInfo.InvariantCulture)
                End Try

                str = "EXEC WA_AltaPaciente '" & DNI & "', '" & Nombre & "','" & Apellido & "','" & Prepaga & "','" & Telefono & "', '" & Mail & "'," & fNacimiento & ""

                Dt = lDB.LeerDatos(str)
            End If
        Next

        'Ejecutar("exec SP_SincroWeb 0,9001")

        respuesta = "{""Respuesta"":""Ok""}"
        lDB.Cerrar() : lDB = Nothing

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MostrarPresupuestos(DNI As String)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, fullDt As New DataTable, resulDt() As DataRow

        Centros = oC.Info()
        fullDt.Columns.Add("Centro")
        fullDt.Columns.Add("Codigo")
        fullDt.Columns.Add("FechaVenc")
        fullDt.Columns.Add("Importe")
        fullDt.Columns.Add("Estado")
        fullDt.Columns.Add("Tipo")
        fullDt.Columns.Add("Detalle")

        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                oDb.AbrirConexion(cen.ConnStr)

                str = "EXEC WA_BuscarPresupuestos '" & DNI & "'"
                dt = oDb.LeerDatos(str)
                If dt.Rows.Count > 0 Then
                    For Each r As DataRow In dt.Rows
                        resulDt = fullDt.Select("Codigo='" & r.Item("Codigo") & "'")
                        If resulDt.Count = 0 Then
                            fullDt.Rows.Add(r.Item("Centro"), r.Item("Codigo"), r.Item("FechaVenc"), r.Item("Importe"), r.Item("Estado"), r.Item("Tipo"), r.Item("Detalle"))

                        End If

                    Next
                End If
            End If

        Next

        oDb.Cerrar() : oDb = Nothing

        Try
            Dim row As Dictionary(Of String, Object) = Nothing
            Dim rows As New List(Of Dictionary(Of String, Object))()
            Dim serializer As New Script.Serialization.JavaScriptSerializer()
            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            serializer.MaxJsonLength = 50000000

            For Each o As DataRow In fullDt.Rows
                row = New Dictionary(Of String, Object)()
                For i As Integer = 0 To fullDt.Columns.Count - 1
                    row.Add(fullDt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                Next
                rows.Add(row)
            Next

            If rows.Count > 0 Then
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            Else
                row = New Dictionary(Of String, Object)()
                row.Add("Respuesta", "null")
                rows.Add(row)
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            End If

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub ObtenerPresupuesto(Centro As String, Codigo As String)
        Dim respuesta As String
        Dim Raiz As String = "\\192.168.0.6\wwwroot\www.dentalsystem.com.ar\Adjuntos\"
        Dim RaizWeb As String = "https://www.dentalsystem.com.ar/Adjuntos/"
        Dim str As String, oCen As New clsCentros, lDB As New clsDatabase, dt As DataTable
        oCen.SetCentro(Centro)

        If oCen.Conectado(Centro) Then
            lDB.AbrirConexion(oCen.ConnStr)
            str = "EXEC WA_ObtenerPresupuesto '" & Centro & "','" & Codigo & "'"

            dt = lDB.LeerDatos(str)

            lDB.Cerrar() : lDB = Nothing
            If Dir(Raiz & oCen.Nombre & "\" & dt.Rows(0).Item("Respuesta"), FileAttribute.Archive) = "" Then
                'CrearPresupuesto(Centro, Codigo, Raiz & oCen.Nombre & "\" & dt.Rows(0).Item("Respuesta"))
                respuesta = "{""Respuesta"":""El archivo descargable no está generado""}"
            Else

                Try
                    respuesta = "{""Respuesta"":""" & RaizWeb & oCen.Nombre & "/" & dt.Rows(0).Item("Respuesta") & """}"
                Catch ex As Exception
                    respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
                End Try

            End If
            Context.Response.ContentType = "application/json; charset=utf-8"
            Context.Response.Write(respuesta)
        End If
    End Sub
    Private Sub CrearPresupuesto(Centro As String, Codigo As Integer, diskFile As String)
        Dim oRep As New clsReporte

        oRep.Parametros.Add(Codigo)
        oRep.Parametros.Add(1)
        oRep.Parametros.Add(0)

        oRep.Mostrar(Centro, Codigo, diskFile)


    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MD1(Especialidad As String, Detalle As String, Derivacion As String, Categoria As String)
        Dim respuesta As String

        Dim str As String

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")

        str = "EXEC WA_MD1 '" & Especialidad & "','" & Detalle & "', '" & Derivacion & "', '" & Categoria & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MD2(Especialidad As String, SubEsp As String, Categoria As Integer, Prepaga As String)
        Dim respuesta As String

        Dim str As String

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")

        str = "EXEC WA_MD2 '" & Prepaga & "','" & Categoria & "', '" & Especialidad & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MD3(Especialidad As String, Categoria As Integer, Prepaga As String, Centro As String)
        Dim respuesta As String

        Dim str As String

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")

        str = "EXEC WA_MD3 '" & Prepaga & "','" & Categoria & "', '" & Especialidad & "', '" & Centro & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub Prepagas()
        Dim respuesta As String

        Dim str As String

        str = "Select prep_codigo Codigo, prep_nombreweb Nombre from [9000].dsgral.dbo.tb_prepagas where isnull(prep_nombreweb, '')<>''"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        'Context.Response.ContentEncoding = Encoding.Default
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub Centros()
        Dim respuesta As String

        Dim str As String

        str = "select centro, Nombre, NombreWeb from [9000].dsgral.dbo.TB_CENTROS where isnull(NombreWeb,'')<>''"

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub GrabarTurno(Centro As String, Dia As String, Hora As String, Profesional As Integer, Especialidad As String, DNI As String, SubEsp As String)
        Dim respuesta As String

        Dim str As String

        str = "exec WA_GrabaTurno '" & Centro & "','" & Dia & "','" & Hora & "'," & Profesional & ",'" & Especialidad & "','" & DNI & "', '" & SubEsp & "'"

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub GrabarTurnoReemplazo(Centro As String, Dia As String, Hora As String, Profesional As Integer, Especialidad As String, DNI As String, Modulos As Integer)
        Dim respuesta As String

        Dim str As String

        str = "exec WA_GrabaTurnoReemplazo '" & Centro & "','" & Dia & "','" & Hora & "'," & Profesional & ",'" & Especialidad & "','" & DNI & "', '" & Modulos & "'"

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MundialCargaJugadas(Grupo As String, Usuario As String)

        Dim lDb As New clsDatabase
        Dim Cadena As String = "SELECT p.id, convert(varchar, Fecha,103) Fecha, '' flagL, local, isnull(convert(varchar,j.golesL),'') t1, isnull(convert(varchar,j.golesV),'') t2, visitante, '' flagV FROM Partidos p left join jugadas j on j.idPartido=p.id and jugador=" & Usuario & " where Grupo='" & Grupo & "' order by grupo, fecha"

        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String


        Try
            Respuesta = LeerDatos(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MundialAltaUsuario(Nombre As String, Mail As String, Pass As String)

        Dim lDb As New clsDatabase
        Dim Cadena As String = "exec AltaUsuario '" & Nombre & "','" & Mail & "','" & Pass & "'"

        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String


        Try
            Respuesta = LeerDatos(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MundialCambiaPass(Mail As String, Pass As String)

        Dim lDb As New clsDatabase
        Dim Cadena As String = "exec CambiaPass '" & Mail & "','" & Pass & "'"

        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String


        Try
            Respuesta = Ejecutar(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MundialLogin(Usuario As String, Pass As String)

        Dim lDb As New clsDatabase
        Dim Cadena As String = "exec Login '" & Usuario & "','" & Pass & "'"

        Context.Response.ContentType = "application/json; charset=utf-8"

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Respuesta As String


        Try
            Respuesta = LeerDatos(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MundialGuardarJugadas(idPartido As Integer, Usuario As String, GolesL As Integer, GolesV As Integer, PenalL As String, PenalV As String)

        Dim lDb As New clsDatabase, Resultado As String

        Resultado = IIf(GolesL > GolesV, "L", IIf(GolesL = GolesV, "E", "V"))

        lDb.AbrirConexion(My.Settings.SRVCOMQATAR)

        Dim Cadena As String
        Cadena = "delete from jugadas where idPartido=" & idPartido & " and jugador=" & Usuario

        lDb.Ejecutar(Cadena)

        Cadena = "insert into jugadas (idPartido, jugador, golesL, golesV, penalL, penalV, resultado) values ("
        Cadena &= idPartido & ",'" & Usuario & "'," & GolesL & "," & GolesV & "," & PenalL & "," & PenalV & ",'" & Resultado & "')"

        Context.Response.ContentType = "application/json; charset=utf-8"



        Dim Respuesta As String

        Try
            Respuesta = Ejecutar(Cadena, lDb.Cnn)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub ConfirmarCelular(DNI As String, Numero As String)

        Dim lDb As New clsDatabase
        Dim Celular As String

        Select Case Left(Numero, 3)
            Case "549", "+54", "54 "
                Celular = Numero
            Case Else
                Celular = "549" & Numero

        End Select


        Dim Cadena As String = "update TB_PacientesWeb set Celular='" & Celular & "', Whatsapp='" & Numero & "' where DNI='" & DNI & "'"

        Dim Respuesta As String

        Try
            Respuesta = Ejecutar(Cadena)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub ConfirmarMail(DNI As String, Mail As String)

        Dim lDb As New clsDatabase
        Dim Cadena As String = "update TB_PacientesWeb set Mail='" & Mail & "' where DNI='" & DNI & "'"

        Dim Respuesta As String

        Try
            Respuesta = Ejecutar(Cadena)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub Consentimiento(DNI As String, Op As Integer)
        Dim respuesta As String

        Dim str As String

        str = "exec WA_Conformidad '" & DNI & "', " & Op

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub

    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub Restricciones(DNI As String, Categoria As Integer, Especialidad As String)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, fullDt As New DataTable
        Dim CantTurnos As Integer

        Centros = oC.Info()
        fullDt.Columns.Add("especialidad")
        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                oDb.AbrirConexion(cen.ConnStr)

                str = "Select count(distinct turn_dia) Cant from tb_turnos where turn_dia>GETDATE() and Turn_paciente=(select top 1 paci_idcliente from TB_Pacientes where Paci_DocuNumero='" & DNI & "') --and turn_trabajo='" & Especialidad & "'"
                dt = oDb.LeerDatos(str)
                If dt.Rows.Count > 0 Then
                    For Each r As DataRow In dt.Rows
                        CantTurnos += r.Item("Cant")
                    Next
                End If
            End If

        Next

        oDb.Cerrar() : oDb = Nothing

        Dim Resul As String, Maximo As Integer
        Select Case Categoria
            Case 1
                Select Case Especialidad
                    Case "PRO", "IMP", "CER", "ORT", "KS"
                        Maximo = 3
                    Case Else
                        Maximo = 2
                End Select
            Case 2
                Select Case Especialidad
                    Case "PRO", "IMP", "CER", "ORT", "KS"
                        Maximo = 2
                    Case Else
                        Maximo = 1
                End Select
            Case 3
                Select Case Especialidad
                    Case "PRO", "IMP", "CER", "ORT", "KS"
                        Maximo = 1
                    Case Else
                        Maximo = 1
                End Select
            Case 4
                Select Case Especialidad
                    Case "PRO", "IMP", "CER", "ORT", "KS"
                        Maximo = 1
                    Case Else
                        Maximo = 1
                End Select

        End Select

        If CantTurnos >= Maximo Then Resul = "NO" Else Resul = "SI"

        Try
            respuesta = "{""Continua"":""" & Resul & """}"


        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub DerivacionInterna(DNI As String)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, fullDt As New DataTable, resulDt() As DataRow

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")
        Centros = oC.Info()
        fullDt.Columns.Add("especialidad")
        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                oDb.AbrirConexion(cen.ConnStr)

                str = "EXEC WA_DerivacionesInternas '" & DNI & "'"
                dt = oDb.LeerDatos(str)
                If dt.Rows.Count > 0 Then
                    For Each r As DataRow In dt.Rows
                        resulDt = fullDt.Select("especialidad='" & r.Item("especialidad") & "'")
                        If resulDt.Count = 0 Then
                            fullDt.Rows.Add(r.Item("especialidad"))
                        End If

                    Next
                End If
            End If

        Next

        oDb.Cerrar() : oDb = Nothing

        Try
            Dim row As Dictionary(Of String, Object) = Nothing
            Dim rows As New List(Of Dictionary(Of String, Object))()
            Dim serializer As New Script.Serialization.JavaScriptSerializer()
            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            serializer.MaxJsonLength = 50000000

            For Each o As DataRow In fullDt.Rows
                row = New Dictionary(Of String, Object)()
                For i As Integer = 0 To fullDt.Columns.Count - 1
                    row.Add(fullDt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                Next
                rows.Add(row)
            Next

            If rows.Count > 0 Then
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            Else
                row = New Dictionary(Of String, Object)()
                row.Add("Respuesta", "null")
                rows.Add(row)
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            End If

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub BuscarTurnosWA(DNI As String)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, fullDt As New DataTable

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")
        Centros = oC.Info()
        fullDt.Columns.Add("Centro")
        fullDt.Columns.Add("Fecha")
        fullDt.Columns.Add("Hora")
        fullDt.Columns.Add("Profesional")
        fullDt.Columns.Add("Especialidad")
        fullDt.Columns.Add("Modulos")

        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                oDb.AbrirConexion(cen.ConnStr)

                str = "EXEC WA_TurnosPendientes '" & DNI & "'"
                dt = oDb.LeerDatos(str)
                If dt.Rows.Count > 0 Then
                    For Each r As DataRow In dt.Rows
                        fullDt.Rows.Add(r.Item("Centro"), r.Item("Fecha"), r.Item("Hora"), r.Item("Profesional"), r.Item("Especialidad"), r.Item("Modulos"))

                    Next
                End If
            End If

        Next

        oDb.Cerrar() : oDb = Nothing

        Try
            Dim row As Dictionary(Of String, Object) = Nothing
            Dim rows As New List(Of Dictionary(Of String, Object))()
            Dim serializer As New Script.Serialization.JavaScriptSerializer()
            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            serializer.MaxJsonLength = 50000000

            For Each o As DataRow In fullDt.Rows
                row = New Dictionary(Of String, Object)()
                For i As Integer = 0 To fullDt.Columns.Count - 1
                    row.Add(fullDt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                Next
                rows.Add(row)
            Next

            If rows.Count > 0 Then
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            Else
                row = New Dictionary(Of String, Object)()
                row.Add("Respuesta", "null")
                rows.Add(row)
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            End If

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub TurnosPendientes(DNI As String)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, pac As String, fullDt As New DataTable, resulDt() As DataRow

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")
        Centros = oC.Info()
        fullDt.Columns.Add("Centro")
        fullDt.Columns.Add("NombreCentro")
        fullDt.Columns.Add("Fecha")
        fullDt.Columns.Add("Hora")
        fullDt.Columns.Add("IDProf")
        fullDt.Columns.Add("Profesional")
        fullDt.Columns.Add("Especialidad")
        fullDt.Columns.Add("IDEspec")

        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                oDb.AbrirConexion(cen.ConnStr)

                str = "EXEC WA_TurnosPendientes '" & DNI & "'"
                dt = oDb.LeerDatos(str)
                If dt.Rows.Count > 0 Then
                    For Each r As DataRow In dt.Rows
                        fullDt.Rows.Add(r.Item("Centro"), r.Item("Nombre"), r.Item("Fecha"), r.Item("Hora"), r.Item("IDProf"), r.Item("Profesional"), r.Item("Especialidad"), r.Item("IDEspec"))

                    Next
                End If
            End If

        Next

        oDb.Cerrar() : oDb = Nothing

        Try
            Dim row As Dictionary(Of String, Object) = Nothing
            Dim rows As New List(Of Dictionary(Of String, Object))()
            Dim serializer As New Script.Serialization.JavaScriptSerializer()
            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            serializer.MaxJsonLength = 50000000

            For Each o As DataRow In fullDt.Rows
                row = New Dictionary(Of String, Object)()
                For i As Integer = 0 To fullDt.Columns.Count - 1
                    row.Add(fullDt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                Next
                rows.Add(row)
            Next

            If rows.Count > 0 Then
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            Else
                row = New Dictionary(Of String, Object)()
                row.Add("Respuesta", "null")
                rows.Add(row)
                respuesta = JsonConvert.SerializeObject(rows, Formatting.Indented)
            End If

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    Function Ejecutar(query As String, Optional Cnn As SqlConnection = Nothing, Optional T As SqlTransaction = Nothing) As String
        Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)
        Dim Resp As String
        Dim dt As New DataTable

        Dim C As SqlConnection

        Try
            If Cnn Is Nothing Then
                C = New SqlConnection(strCon)
            Else
                C = Cnn
            End If

            Dim cmd As SqlCommand = C.CreateCommand()
            cmd.CommandText = query
            cmd.Transaction = T
            'cmd.ExecuteReader()
            Dim R As New SqlDataAdapter(cmd)
            R.Fill(dt)

            'R.Requery()

            If dt.Rows.Count > 0 Then
                Resp = dt.Rows(0).ItemArray(0).ToString
            Else
                Resp = "ok"
            End If


        Catch ex As Exception

            Resp = ex.Message
        Finally
            If Cnn Is Nothing Then
                C.Close()
            End If
        End Try

        Return Resp

    End Function


    Function LeerDatos(query As String, Optional Cnn As SqlConnection = Nothing) As String
        Dim C As New SqlConnection(strCon)

        Dim row As Dictionary(Of String, Object) = Nothing
        Dim rows As New List(Of Dictionary(Of String, Object))()

        Dim Cadena As String = query

        Try
            Dim dt As New DataTable
            Dim serializer As New Script.Serialization.JavaScriptSerializer()
            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            serializer.MaxJsonLength = 50000000

            If Not Equals(Cnn, Nothing) Then
                C = Cnn
            End If

            Using cmd As New SqlCommand(Cadena, C)
                With cmd
                    .CommandTimeout = 270
                    .CommandType = CommandType.Text

                    If C.State <> ConnectionState.Closed Then C.Close()
                    C.Open()
                End With

                Dim R As New SqlDataAdapter(cmd)
                R.Fill(dt)

                For Each o As DataRow In dt.Rows
                    row = New Dictionary(Of String, Object)()
                    For i As Integer = 0 To dt.Columns.Count - 1
                        row.Add(dt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                    Next
                    rows.Add(row)
                Next

            End Using

        Catch ex As Exception
            row = New Dictionary(Of String, Object)()
            row.Add("Respuesta", ex.Message)
            row.Add("Codigo", -1)
            rows.Add(row)
        Finally
            If C.State <> ConnectionState.Closed Then C.Close()
        End Try

        If rows.Count > 0 Then
            Return JsonConvert.SerializeObject(rows, Formatting.Indented)
        Else
            row = New Dictionary(Of String, Object)()
            row.Add("Respuesta", "null")
            rows.Add(row)
            Return JsonConvert.SerializeObject(rows, Formatting.Indented)
        End If

    End Function
    '    Public Function AbrirConexion(Optional strcon As String = "") As SqlClient.SqlConnection
    '        Dim tempCnn As New SqlClient.SqlConnection
    '        On Error GoTo errHandler

    '        If strcon = "" Then
    '            tempCnn.ConnectionString = My.Settings.SRV9000_PRO
    '            tempCnn.Open()
    '        Else
    '            tempCnn.ConnectionString = strcon
    '            tempCnn.Open()
    '        End If
    '        Cnn = tempCnn
    '        AbrirConexion = tempCnn

    '        Exit Function

    'errHandler:

    '    End Function
    Public Function Query(Cadena As String, strcon As String) As DataTable
        Dim Dt As New DataTable, Cnn As New SqlConnection
        On Error GoTo errHandler

        Cnn.ConnectionString = strcon
        Cnn.Open()

        Cmd = New SqlClient.SqlCommand
        Cmd.CommandText = Cadena
        Cmd.Connection = Cnn
        Da = New SqlClient.SqlDataAdapter(Cmd)

        Da.Fill(Dt)
        Query = Dt

        Cnn.Close()
        Cnn = Nothing
        'uErr = ""
        Exit Function

errHandler:
        'uErr = Err.Description
    End Function

End Class