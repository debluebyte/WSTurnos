Imports System.Web.Services
Imports System.Web.Script.Services
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports Newtonsoft.Json
Imports System.IO
Imports System.Globalization
Imports log4net
Imports Newtonsoft.Json.Linq
Imports DentalSystem.Services
Imports DentalSystem.Cross.Domain
Imports System.Web.Script.Serialization

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
'<System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class wa
    Inherits WebService
    'Dim strCon As String = My.Settings.SRV9000_PRO
    Dim strCon As String = My.Settings.SRVCOMBOT
    'Public Cnn As SqlClient.SqlConnection
    Public Cmd As SqlClient.SqlCommand
    Public Da As SqlClient.SqlDataAdapter

    Dim logService As New WebServiceLogSrv()
    Dim asmx_name As String = "wa"

    Private Shared ReadOnly log As ILog = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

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

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"BuscarPaciente ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

        Try
            respuesta = LeerDatos(str)


        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"BuscarPaciente ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })

        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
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
    <WebMethod()>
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
    <WebMethod()>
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
    <WebMethod()>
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

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"OfertaTurnos ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

        Try
            respuesta = LeerDatos(str)

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"OfertaTurnos ({asmx_name})",
                        .Parameters = $"respuesta {respuesta}",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = ""
                    })
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"

            logService.Create(New WebServiceLog() With {
                .MethodName = $"OfertaTurnos ({asmx_name})",
                .Parameters = $"Error general",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = respuesta
            })
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub OfertaTurnosxDia(Centro As String, Dia As String, Especialidad As String, Profesional As Integer, Modulos As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC [" & Centro & "].ds.dbo.WA_TurnosLibresxDia '" & Dia & "','" & Profesional & "','" & Especialidad & "', " & Modulos

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"OfertaTurnosxDia ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                .MethodName = $"OfertaTurnosxDias ({asmx_name})",
                .Parameters = $"Error general",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = respuesta
            })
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
        'Optional FechaNacimiento As String = "")
        Dim FechaNacimiento As String = "01/01/1900"

        'vamos a agregar fechanacimiento en inhresar info para los pacientes existentes que no tenian.

        Dim oCen As New clsCentros, lDB As New clsDatabase
        Dim respuesta As String

        oCen.SetCentro(Centro)
        If oCen.Conectado(oCen.ID) Then

            Dim fNacimiento As DateTime
            Try
                fNacimiento = DateTime.ParseExact(FechaNacimiento, "dd/MM/yyyy", CultureInfo.InvariantCulture)
            Catch ex As Exception
                fNacimiento = DateTime.ParseExact("01/01/1900", "dd/MM/yyyy", CultureInfo.InvariantCulture)
            End Try

            Dim str As String
            str = "exec WA_IngresoWeb '" & Centro & "','" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "', '" & Mail &
                            "','" & Especialidad & "', '" & Motivo & "', '" & EspecOriginal & "', 'BOT', '" & Derivacion & "','" & fNacimiento & "'"
            'str = "exec SP_IVR_IngresoWeb '" & Centro & "','" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "'"

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"IngresarInfo ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

            Try
                lDB.AbrirConexion(oCen.ConnStr)
                respuesta = LeerDatos(str, lDB.Cnn)
                lDB.Cerrar()
            Catch ex As Exception
                respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
                'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

                logService.Create(New WebServiceLog() With {
                    .MethodName = $"IngresarInfo ({asmx_name})",
                    .Parameters = $"Error general",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = respuesta
                })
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


        logService.Create(New WebServiceLog() With {
                    .MethodName = $"DevolverRX ({asmx_name})",
                    .Parameters = $"Centro: {Centro} - Ruta: {Ruta}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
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

            logService.Create(New WebServiceLog() With {
            .MethodName = $"DevolverRX ({asmx_name})",
            .Parameters = $"Error general",
            .ExecutionDate = DateTime.Now,
            .Success = True,
            .ErrorMessage = respuesta
        })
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

        logService.Create(New WebServiceLog() With {
                            .MethodName = $"ConfirmarTurno ({asmx_name})",
                            .Parameters = $"Ejecutando SP WA_ConfirmaTurno: {str}",
                            .ExecutionDate = DateTime.Now,
                            .Success = True,
                            .ErrorMessage = ""
                        })
        Try
            respuesta = LeerDatos(str)

            'If Accion = 0 Then
            '    Dim r As String = 
            'End If

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"ConfirmarTurno ({asmx_name})",
                    .Parameters = $"Error general",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = respuesta
                })

        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub

    Private Function BuscarCantidadModulos(DNI As String, centro As String) As Integer
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros
        Dim str As String, dt As DataTable, fullDt As New DataTable

        Dim cen As New clsCentros()

        If cen.Conectado(centro) Then
            oDb.AbrirConexion(cen.ConnStr)

            str = "EXEC WA_TurnosPendientes '" & DNI & "'"
            dt = oDb.LeerDatos(str)
            If dt.Rows.Count > 0 Then
                For Each r As DataRow In dt.Rows
                    fullDt.Rows.Add(r.Item("Centro"), r.Item("Fecha"), r.Item("Hora"), r.Item("Profesional"), r.Item("Especialidad"), r.Item("Modulos"))

                Next
            End If
        End If


    End Function


    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub AltaPaciente(DNI As Long, Nombre As String, Apellido As String, Prepaga As String, Telefono As String, Mail As String,
                            FechaNacimiento As String)


        logService.Create(New WebServiceLog() With {
            .MethodName = $"AltaPaciente ({asmx_name})",
            .Parameters = $"{{""DNI"": ""{DNI}"", ""Nombre"": ""{Nombre}"", ""Apellido"": ""{Apellido}"", ""Prepaga"": ""{Prepaga}"", ""Telefono"": ""{Telefono}"", ""Mail"": ""{Mail}"", ""FechaNacimiento"": ""{FechaNacimiento}""}}",
            .ExecutionDate = DateTime.Now,
            .Success = True,
            .ErrorMessage = ""
        })

        Dim respuesta As String = "", oCen As New clsCentros
        Dim lDB As New clsDatabase, Dt As DataTable

        Dim str As String

        Try
            Dim Centros As List(Of clsCentros)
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

                    str = "EXEC WA_AltaPaciente '" & DNI & "', '" & Nombre & "','" & Apellido & "','" & Prepaga & "','" & Telefono & "', '" & Mail & "','" & FechaNacimiento & "'"

                    logService.Create(New WebServiceLog() With {
                            .MethodName = $"AltaPaciente ({asmx_name})",
                            .Parameters = $"Ejecutando SP para alta de paciente: {str}",
                            .ExecutionDate = DateTime.Now,
                            .Success = True,
                            .ErrorMessage = ""
                        })

                    Dt = lDB.LeerDatos(str)
                End If
            Next

            'Ejecutar("exec SP_SincroWeb 0,9001")

            respuesta = "{""Respuesta"":""Ok""}"
        Catch ex As Exception
            logService.Create(New WebServiceLog() With {
                .MethodName = $"AltaPaciente ({asmx_name})",
                .Parameters = "Error general en AltaPaciente",
                .ExecutionDate = DateTime.Now,
                .Success = False,
                .ErrorMessage = ex.Message
            })

            respuesta = "{""error"":""" & ex.Message.Trim() & """}"
        Finally
            lDB.Cerrar() : lDB = Nothing

            Context.Response.ContentType = "application/json; charset=utf-8"
            Context.Response.Write(respuesta)
        End Try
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

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"MD1 ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"MD1 ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })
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

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"MD2 ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"MD2 ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })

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

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"MD3 ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                .MethodName = $"MD3 ({asmx_name})",
                .Parameters = $"Error general",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = respuesta
            })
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
    Public Sub GrabarTurno(Centro As String, Dia As String, Hora As String, Profesional As Integer, Especialidad As String, DNI As String,
                           SubEsp As String)
        Dim respuesta As String

        Dim str As String

        str = "exec WA_GrabaTurno '" & Centro & "','" & Dia & "','" & Hora & "'," & Profesional & ",'" & Especialidad & "','" & DNI & "', '" & SubEsp & "'"

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"GrabarTurno ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

        Try
            respuesta = LeerDatos(str)

            logService.Create(New WebServiceLog() With {
                .MethodName = $"GrabarTurno ({asmx_name})",
                .Parameters = $"respuesta: {respuesta}",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = ""
            })
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"

            logService.Create(New WebServiceLog() With {
                .MethodName = $"GrabarTurno ({asmx_name})",
                .Parameters = $"Error general",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = respuesta
            })
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub GrabarTurnoReemplazo(Centro As String, Dia As String, Hora As String, Profesional As Integer, Especialidad As String,
                                    DNI As String, Modulos As Integer)
        Dim respuesta As String

        Dim str As String

        str = "exec WA_GrabaTurnoReemplazo '" & Centro & "','" & Dia & "','" & Hora & "'," & Profesional & ",'" & Especialidad & "','" & DNI & "', '" & Modulos & "'"

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"GrabarTurnoReemplazo ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

        Try
            respuesta = LeerDatos(str)

            logService.Create(New WebServiceLog() With {
                .MethodName = $"GrabarTurnoReemplazo ({asmx_name})",
                .Parameters = $"respuesta: {respuesta}",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = ""
            })
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"

            logService.Create(New WebServiceLog() With {
                .MethodName = $"GrabarTurnoReemplazo ({asmx_name})",
                .Parameters = $"Error general",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = respuesta
            })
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

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"Consentimiento ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"Consentimiento ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })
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

                logService.Create(New WebServiceLog() With {
                    .MethodName = $"DerivacionInterna ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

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
            logService.Create(New WebServiceLog() With {
                        .MethodName = $"DerivacionInterna ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })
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
        fullDt.Columns.Add("Modulos")

        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                oDb.AbrirConexion(cen.ConnStr)

                str = "EXEC WA_TurnosPendientes '" & DNI & "'"
                dt = oDb.LeerDatos(str)
                If dt.Rows.Count > 0 Then
                    For Each r As DataRow In dt.Rows
                        fullDt.Rows.Add(r.Item("Centro"), r.Item("Nombre"), r.Item("Fecha"), r.Item("Hora"), r.Item("IDProf"), r.Item("Profesional"),
                                        r.Item("Especialidad"), r.Item("IDEspec"), r.Item("Modulos"))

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

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"Ejecutar ({asmx_name})",
                    .Parameters = $"query: {query}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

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

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"Ejecutar ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = Resp
                    })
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
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub OfrecerTurnos(Centro As String, Desde As Integer, Especialidad As String, Profesional As Integer, Modulos As Integer)
        Dim respuesta As String = ""
        Dim lDB As New clsDatabase

        Try
            ' Abrir conexión a la base de datos
            lDB.AbrirConexion(My.Settings.SRVCOMBOT)

            ' Ejecutar el nuevo SP que busca turnos y pacientes
            Dim strTurnosPacientes As String = "EXEC WA_RemateTurnosPacientes " & Desde & ", '" & Especialidad & "', " & Profesional & ", " & Modulos

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"OfrecerTurnos ({asmx_name})",
                    .Parameters = $"Ejecutando SP {strTurnosPacientes}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

            Dim datos As String = LeerDatos(strTurnosPacientes, lDB.Cnn)

            ' No es necesario procesar turnos y pacientes por separado, ya que el SP WA_RemateTurnosPacientes gestiona todo
            respuesta = datos


            logService.Create(New WebServiceLog() With {
                .MethodName = $"OfrecerTurnos ({asmx_name})",
                .Parameters = $"Respuesta {respuesta}",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = ""
            })
            ' Cerrar la conexión a la base de datos
            lDB.Cerrar()

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim() & """}"

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"OfrecerTurnos ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })
        End Try

        ' Devolver respuesta JSON
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub InsertarRespuestaRemate(jsonData As String)
        Dim respuestaJson As String = ""
        Dim lDB As New clsDatabase

        log4net.Config.XmlConfigurator.Configure()

        log.Info("Inicio de InsertarRespuestaRemate")
        log.Debug("Datos recibidos: " & jsonData)

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"InsertarRespuestaRemate ({asmx_name})",
                    .Parameters = $"jsonData {jsonData}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

        Try
            ' Preprocesar el JSON para eliminar ceros a la izquierda en propiedades específicas
            jsonData = Regex.Replace(jsonData, """TNue_Profesional"":\s*0+(\d+)", """TNue_Profesional"": $1")
            jsonData = Regex.Replace(jsonData, """TVie_Profesional"":\s*0+(\d+)", """TVie_Profesional"": $1")
            jsonData = Regex.Replace(jsonData, """TNue_Modulos"":\s*0+(\d+)", """TNue_Modulos"": $1")
            jsonData = Regex.Replace(jsonData, """TVie_Modulos"":\s*0+(\d+)", """TVie_Modulos"": $1")

            ' Deserializar el JSON modificado a un objeto Dictionary
            Dim datos As Dictionary(Of String, Object) = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(jsonData)

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"InsertarRespuestaRemate ({asmx_name})",
                    .Parameters = $"jsonData {jsonData}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

            ' Extraer los datos deserializados
            Dim Centro As String = Convert.ToString(datos("Centro"))
            Dim HC As Integer = Convert.ToInt32(datos("HC"))
            Dim DNI As Integer = Convert.ToInt32(datos("DNI"))
            Dim Accion As Integer = Convert.ToInt32(datos("Accion"))
            Dim TNue_Dia As String = Convert.ToString(datos("TNue_Dia"))
            Dim TNue_Hora As String = Convert.ToString(datos("TNue_Hora"))

            ' Convertir manualmente TNue_Profesional y TNue_Modulos a entero después de eliminar ceros a la izquierda
            Dim TNue_Profesional As Integer = Convert.ToInt32(datos("TNue_Profesional").ToString().TrimStart("0"c))
            Dim TNue_Especialidad As String = Convert.ToString(datos("TNue_Especialidad"))
            Dim TNue_Modulos As Integer = Convert.ToInt32(datos("TNue_Modulos").ToString().TrimStart("0"c))

            Dim TVie_Dia As String = Convert.ToString(datos("TVie_Dia"))
            Dim TVie_Hora As String = Convert.ToString(datos("TVie_Hora"))
            Dim TVie_Profesional As Integer = Convert.ToInt32(datos("TVie_Profesional"))
            Dim TVie_Especialidad As String = Convert.ToString(datos("TVie_Especialidad"))
            Dim TVie_Modulos As Integer = Convert.ToInt32(datos("TVie_Modulos"))
            Dim ErrorMsg As String = If(datos.ContainsKey("Error"), Convert.ToString(datos("Error")), "")

            Dim whatsapp As String = ""

            Try
                whatsapp = Convert.ToString(datos("whatsapp"))
            Catch ex As Exception
                whatsapp = ""
            End Try

            ' Abrir conexión a la base de datos
            lDB.AbrirConexion(My.Settings.SRVCOMBOT)
            log.Info("Conexión a la base de datos abierta.")

            ' Llamar al SP para insertar la respuesta del paciente
            Dim strInsertarLog As String = $"EXEC SP_InsertarRemateLog '{Centro}', {HC}, {DNI}, {Accion}, '{TNue_Dia}', '{TNue_Hora}', {TNue_Profesional}, '{TNue_Especialidad}', {TNue_Modulos}, '{TVie_Dia}', '{TVie_Hora}', {TVie_Profesional}, '{TVie_Especialidad}', {TVie_Modulos}, '{ErrorMsg}', '{whatsapp}'"
            log.Debug("Consulta ejecutada: " & strInsertarLog)

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"Consentimiento ({asmx_name})",
                    .Parameters = $"Ejecutando SP {strInsertarLog}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

            ' Ejecutar el SP y obtener la respuesta
            Dim resultado As String = Ejecutar(strInsertarLog, lDB.Cnn)

            If resultado = "ok" Then
                respuestaJson = "{""respuesta"": 1, ""mensaje"": ""Registro insertado correctamente""}"
                log.Info("Registro insertado correctamente.")
            Else
                respuestaJson = "{""respuesta"": 4, ""mensaje"": ""No se pudo insertar el registro. Error: " & resultado & """}"
                log.Error("Error al insertar el registro: " & resultado)
            End If

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"Consentimiento ({asmx_name})",
                    .Parameters = $"respuestaJson SP {respuestaJson}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

            ' Cerrar la conexión
            lDB.Cerrar()
            log.Info("Conexión cerrada.")

        Catch ex As Exception
            respuestaJson = "{""respuesta"": 4, ""mensaje"": ""Error en el servidor: " & ex.Message.Trim() & """}"
            log.Error("Excepción en InsertarRespuestaRemate: " & ex.ToString())

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"Consentimiento ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuestaJson
                    })
        End Try

        ' Devolver respuesta JSON
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuestaJson)
        log.Info("Fin de InsertarRespuestaRemate")
    End Sub
    Private Function RemoveLeadingZeros(value As String) As String
        ' Si el valor no está vacío, remover los ceros a la izquierda
        If Not String.IsNullOrEmpty(value) Then
            Return value.TrimStart("0"c)
        End If
        Return value
    End Function
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub RegistrarAccionPaciente(Accion As String, jsonData As String)
        Dim respuestaJson As String = ""
        Dim lDB As New clsDatabase
        Dim logEntry As New WebServiceLog()
        logEntry.MethodName = $"RegistrarAccionPaciente ({asmx_name}) - RegistrarAccionPaciente"
        logEntry.ExecutionDate = DateTime.Now
        logEntry.Success = True

        Try

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"wa.asmx - RegistrarAccionPaciente -> {Accion}",
                    .Parameters = $"{jsonData}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })


            respuestaJson = "{""respuesta"": 1, ""mensaje"": ""Acción registrada correctamente""}"

        Catch ex As Exception
            respuestaJson = "{""respuesta"": 0, ""mensaje"": ""Error en el servidor: " & ex.Message & """}"
            logEntry.Success = False
            logEntry.ErrorMessage = ex.Message
            logEntry.Parameters = jsonData
            logEntry.MethodName = $"wa.asmx - RegistrarAccionPaciente -> {Accion}"

            logService.Create(logEntry)
        End Try

        ' Devolver respuesta JSON
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuestaJson)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=False)>
    Public Function obtenerMasInfoPresupuesto(NroCentro As Integer, nroPresupuesto As Integer, DarDeBajaPresupuesto As Integer) As String
        Dim respuestaJson As New Dictionary(Of String, Object)()
        Dim logEntry As New WebServiceLog()
        logEntry.MethodName = $"obtenerMasInfoPresupuesto ({asmx_name})"
        logEntry.ExecutionDate = DateTime.Now
        logEntry.Success = True

        Try
            logService.Create(New WebServiceLog() With {
                .MethodName = $"wa.asmx - obtenerMasInfoPresupuesto",
                .Parameters = $"{NroCentro} - {nroPresupuesto} - {DarDeBajaPresupuesto}",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = ""
            })

            ' Si el parámetro DarDeBajaPresupuesto es 1, se ejecuta el procedimiento para rechazar el presupuesto
            If DarDeBajaPresupuesto = 1 Then
                Dim resultadoRechazo As String = New DataRetrieverSrv().PresupuestoRechazar(NroCentro, nroPresupuesto)
                respuestaJson("respuesta") = 1  ' Código de éxito
                respuestaJson("mensaje") = "Presupuesto rechazado con éxito"
                respuestaJson("detalle") = resultadoRechazo
            Else
                ' Si no es 1, se obtiene el texto del presupuesto como antes
                Dim textoPresupuesto As String = New DataRetrieverSrv().PresupuestoTextoTipo(NroCentro, nroPresupuesto)
                respuestaJson("respuesta") = 1  ' Código de éxito
                respuestaJson("textoPresupuesto") = textoPresupuesto
            End If

        Catch ex As Exception
            respuestaJson("respuesta") = 0
            respuestaJson("mensaje") = "Error en el servidor: " & ex.Message
            logEntry.Success = False
            logEntry.ErrorMessage = ex.Message
            logEntry.Parameters = $"{NroCentro} - {nroPresupuesto} - {DarDeBajaPresupuesto}"

            logService.Create(logEntry)
        End Try

        ' Serializar y devolver la respuesta JSON
        Dim serializer As New JavaScriptSerializer()
        Return serializer.Serialize(respuestaJson)
    End Function
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub ProcesarRespuestasPresupuestos(IdPresupuesto As String, Centro As String, NumeroRespuesta As String)
        Dim respuesta As String

        Dim str As String
        str = "exec WA_ProcesarRespuestasPresupuestos '" & IdPresupuesto.Replace("'", "''") & "', '" &
          Centro.Replace("'", "''") & "', '" & NumeroRespuesta.Replace("'", "''") & "'"

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            Dim inner As String = ""
            If ex.InnerException IsNot Nothing Then inner = " - [" & ex.InnerException.Message & "]"
            respuesta = "{""error"":""" & ex.Message.Trim & inner & """}"
        End Try

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)
    End Sub

    ''' <summary>Vigencia por defecto de los links del portal: 1 anio.</summary>
    Private Const VIGENCIA_HORAS_DEFAULT As Integer = 8760

    ''' <summary>
    ''' Trello #271 - Ingreso a MiDentalSystem / integracion bot.
    ''' Devuelve el link del portal para un celular.
    ''' Envuelve dbo.WA_PortalLink (base DSCOM) y, si el celular es de un
    ''' paciente, agrega nombre y apellido con dbo.WA_PortalPacienteNombre.
    '''
    ''' Uso (GET):
    '''   /WSTurnos/wa.asmx/ObtenerLinkPortal?celular=%2B54%209%2011%205555-0003
    '''   /WSTurnos/wa.asmx/ObtenerLinkPortal?celular=5491155550003&amp;vigenciaHoras=72
    '''
    ''' vigenciaHoras y baseUrl son opcionales y se leen del querystring
    ''' (los WebMethod de asmx no admiten parametros Optional en la firma).
    ''' vigenciaHoras: si no viene, se usan 8760 hs (1 anio).
    ''' baseUrl: si no viene, el SP usa la configurada en WA_PortalConfig.
    '''
    ''' Respuesta:
    '''   {"link":"...","token":"...","celular":"5491155550003","esPaciente":true,
    '''    "nombre":"Juan","apellido":"Perez","centro":"9001","error":""}
    '''   {"link":"","token":"","celular":"","esPaciente":false,
    '''    "nombre":"","apellido":"","centro":"","error":"Celular invalido"}
    ''' </summary>
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub ObtenerLinkPortal(celular As String)

        Dim oLink As String = ""
        Dim oToken As String = ""
        Dim oCelular As String = ""
        Dim oEsPaciente As Boolean = False
        Dim oNombre As String = ""
        Dim oApellido As String = ""
        Dim oCentro As String = ""
        Dim oError As String = ""

        Try
            If String.IsNullOrWhiteSpace(celular) Then
                Throw New ArgumentException("El parametro celular es obligatorio.")
            End If

            Dim vigenciaHoras As String = ""
            Dim baseUrl As String = ""

            If Context IsNot Nothing AndAlso Context.Request IsNot Nothing Then
                vigenciaHoras = Convert.ToString(Context.Request("vigenciaHoras"))
                baseUrl = Convert.ToString(Context.Request("baseUrl"))
            End If

            Using C As New SqlConnection(strCon)
                C.Open()

                Using cmd As New SqlCommand("dbo.WA_PortalLink", C)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.CommandTimeout = 30

                    cmd.Parameters.Add("@Celular", SqlDbType.VarChar, 30).Value = celular.Trim()

                    ' Vigencia por defecto: 1 anio (8760 hs). El default del SP es 72,
                    ' asi que se manda siempre salvo que la llamada pida otra cosa.
                    Dim vh As Integer = VIGENCIA_HORAS_DEFAULT
                    If Integer.TryParse(Trim(vigenciaHoras), vh) = False OrElse vh < 1 Then
                        vh = VIGENCIA_HORAS_DEFAULT
                    End If
                    cmd.Parameters.Add("@VigenciaHoras", SqlDbType.Int).Value = vh

                    If Not String.IsNullOrWhiteSpace(baseUrl) Then
                        cmd.Parameters.Add("@BaseUrl", SqlDbType.VarChar, 200).Value = baseUrl.Trim()
                    End If

                    ' El SP devuelve una fila: Token, Link, Celular (normalizado), EsPaciente.
                    Using dr As SqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            oToken = LeerCampoTexto(dr, "Token")
                            oLink = LeerCampoTexto(dr, "Link")
                            oCelular = LeerCampoTexto(dr, "Celular")
                            oEsPaciente = LeerCampoBool(dr, "EsPaciente")
                        End If
                    End Using
                End Using

                ' Nombre y apellido solo si ya sabemos que hay ficha: evita
                ' consultar los centros por linked server al pedo.
                If oEsPaciente AndAlso Not String.IsNullOrEmpty(oCelular) Then
                    Try
                        Using cmdP As New SqlCommand("dbo.WA_PortalPacienteNombre", C)
                            cmdP.CommandType = CommandType.StoredProcedure
                            cmdP.CommandTimeout = 30
                            cmdP.Parameters.Add("@Celular", SqlDbType.VarChar, 30).Value = oCelular

                            Using drP As SqlDataReader = cmdP.ExecuteReader()
                                If drP.Read() Then
                                    oNombre = LeerCampoTexto(drP, "Nombre")
                                    oApellido = LeerCampoTexto(drP, "Apellido")
                                    oCentro = LeerCampoTexto(drP, "Centro")
                                End If
                            End Using
                        End Using
                    Catch
                        ' El link no se cae por no poder resolver el nombre.
                        oNombre = ""
                        oApellido = ""
                        oCentro = ""
                    End Try
                End If
            End Using

            If String.IsNullOrEmpty(oLink) Then
                oError = "No se obtuvo link para el celular informado."
            End If

        Catch ex As Exception
            Dim inner As String = ""
            If ex.InnerException IsNot Nothing Then inner = " - [" & ex.InnerException.Message & "]"
            oLink = ""
            oToken = ""
            oCelular = ""
            oEsPaciente = False
            oNombre = ""
            oApellido = ""
            oCentro = ""
            oError = ex.Message.Trim & inner
        End Try

        Dim jo As New JObject()
        jo("link") = oLink
        jo("token") = oToken
        jo("celular") = oCelular
        jo("esPaciente") = oEsPaciente     ' booleano JSON real, no el bit de SQL
        jo("nombre") = oNombre
        jo("apellido") = oApellido
        jo("centro") = oCentro
        jo("error") = oError

        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(jo.ToString(Formatting.None))
    End Sub

    ''' <summary>Lee una columna de texto tolerando que no exista o venga NULL.</summary>
    Private Function LeerCampoTexto(dr As SqlDataReader, columna As String) As String
        Try
            Dim i As Integer = dr.GetOrdinal(columna)
            If dr.IsDBNull(i) Then Return ""
            Return Convert.ToString(dr.GetValue(i)).Trim()
        Catch
            Return ""
        End Try
    End Function

    ''' <summary>Lee una columna bit/int/char y la convierte a booleano.</summary>
    Private Function LeerCampoBool(dr As SqlDataReader, columna As String) As Boolean
        Try
            Dim i As Integer = dr.GetOrdinal(columna)
            If dr.IsDBNull(i) Then Return False

            Dim v As Object = dr.GetValue(i)
            If TypeOf v Is Boolean Then Return CBool(v)

            Dim s As String = Convert.ToString(v).Trim()
            If s = "1" OrElse String.Equals(s, "true", StringComparison.OrdinalIgnoreCase) Then Return True
            Return False
        Catch
            Return False
        End Try
    End Function

End Class