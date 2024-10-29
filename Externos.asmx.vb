Imports System.Web.Services
Imports System.Web.Script.Services
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports Newtonsoft.Json
Imports DentalSystem.Services
Imports DentalSystem.Cross.Domain

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
'<System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class ExternosDB
    Inherits WebService
    Dim strCon As String = My.Settings.SRV9000_Externos

    Dim logService As New WebServiceLogSrv()
    Dim asmx_name As String = "externos"

    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub CustomQuery(Cadena As String, Tipo As String)


        Context.Response.ContentType = "application/json"
        If Tipo = "Q" Then
            Context.Response.Write(LeerDatos(Cadena))
        Else
            Context.Response.Write(Ejecutar(Cadena))
        End If

        'Context.Response.End()

    End Sub

    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub Login(user As String, pass As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_Login '" & user & "','" & pass & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub GrabarSolicitudTurno(IdCentro As String, IdPrepaga As String, NroDNI As Integer, NroAfiliado As String, Nombre As String,
                                    Apellido As String, NroTelefono As String, eMail As String, ConsultaControl As String, OdonGral As Integer,
                                    Endodoncia As Integer, Protesis As Integer, Ortodoncia As Integer, Periodoncia As Integer, Ninos As Integer,
                                    Radiologia As Integer, Exodoncia As Integer, ParaUnLunes As Integer, ParaUnMartes As Integer,
                                    ParaUnMiercoles As Integer, ParaUnJueves As Integer, ParaUnViernes As Integer, ParaUnSabado As Integer,
                                    AntesDe As String, DespuesDe As String, EntreIni As String, EntreFin As String, Observaciones As String,
                                    FechaSolicitud As String, NroCelular As String, Deriva As String, Terceros As String)
        Dim strConWeb As String = My.Settings.SRV9000_WebAccess
        Dim respuesta As String
        Dim C As New SqlConnection(strConWeb)

        Dim str As String = "EXEC SP_IngresarSolicitud " &
                            "'" & IdCentro & "'" &
                            ",'" & IdPrepaga & "'" &
                            ",'" & NroDNI & "'" &
                            ",'" & NroAfiliado & "'" &
                            ",'" & Nombre & "'" &
                            ",'" & Apellido & "'" &
                            ",'" & NroTelefono & "'" &
                            ",'" & eMail & "'" &
                            ",'" & ConsultaControl & "'" &
                            ",'" & OdonGral & "'" &
                            ",'" & Endodoncia & "'" &
                            ",'" & Protesis & "'" &
                            ",'" & Ortodoncia & "'" &
                            ",'" & Periodoncia & "'" &
                            ",'" & Ninos & "'" &
                            ",'" & Radiologia & "'" &
                            ",'" & Exodoncia & "'" &
                            ",'" & ParaUnLunes & "'" &
                            ",'" & ParaUnMartes & "'" &
                            ",'" & ParaUnMiercoles & "'" &
                            ",'" & ParaUnJueves & "'" &
                            ",'" & ParaUnViernes & "'" &
                            ",'" & ParaUnSabado & "'" &
                            ",'" & AntesDe & "'" &
                            ",'" & DespuesDe & "'" &
                            ",'" & EntreIni & "'" &
                            ",'" & EntreFin & "'" &
                            ",'" & Observaciones & "'" &
                            ",'" & FechaSolicitud & "'" &
                            ",'" & NroCelular & "'" &
                            ",'" & Deriva & "'" &
                            ",'" & Terceros & "'"

        Try

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"GrabarSolicitudTurno ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

            respuesta = LeerDatos(str, C)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"GrabarSolicitudTurno ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub LoginSistemas(user As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_Login '" & user & "','LOGINSYS'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub CargarPendientesLiq(Periodo As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_PendientesLiq '" & Periodo & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub CambiaPass(user As Integer, pass As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_CambiaPass '" & user & "','" & pass & "'"

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"CambiaPass ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
        Try
            respuesta = Ejecutar(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                .MethodName = $"CambiaPass ({asmx_name})",
                .Parameters = $"Error general",
                .ExecutionDate = DateTime.Now,
                .Success = True,
                .ErrorMessage = respuesta
            })
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub chequeoPadron(prepaga As String, afiliado As String, periodo As String, dni As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_ChequeoPadron '" & prepaga & "','" & afiliado & "', '" & periodo & "', '" & dni & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub insertarPrestacion(Fecha As String, Codigo As String, Diente As String, Caras As String, Periodo As String, Prepaga As Integer, Afiliado As String, Usuario As Integer, Prof As Integer, TipoFac As String, Observ As String)
        Dim respuesta As String

        Observ = Replace(Observ, "||preg||", "?")
        Observ = Replace(Observ, "||plus||", "+")
        Observ = Replace(Observ, "||minus||", "-")
        Observ = Replace(Observ, "||y||", "&")
        
        Dim str As String = "EXEC SP_IngresaPrestacion '" & Fecha & "','" & Codigo & "','" & Diente & "','" & Caras & "','" & Periodo & "','" & Prepaga & "','" & Afiliado & "','" & Usuario & "', '" & Prof & "', '" & TipoFac & "', '" & Observ & "'"
        Try
            respuesta = Ejecutar(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub listarPrestaciones(Prepaga As Integer, Afiliado As String, Periodo As String, Usuario As Integer)
        Dim respuesta As String

        If (Periodo = "") Then
            Periodo = DateTime.Now.Month.ToString().PadLeft(2, "0") + "/" + DateTime.Now.Year.ToString()
        ElseIf (Periodo.ToUpper() = "TODOS") Then
            Periodo = ""
        End If

        Dim str As String = "EXEC SP_ListarPrestaciones '" & Prepaga & "','" & Afiliado & "','" & Periodo & "', " & Usuario
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub insertarOdontograma(Prepaga As Integer, Afiliado As String, Periodo As String, Fecha As String, idUsuario As Integer, idProfesional As Integer, Detalle As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_IngresaOdontograma '" & Prepaga & "','" & Afiliado & "','" & Periodo & "','" & Fecha & "','" & idUsuario & " ','" & idProfesional & "','" & Detalle & "'"

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"CambiaPass ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })

        Try
            respuesta = Ejecutar(str)

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"CambiaPass ({asmx_name})",
                        .Parameters = $"respuesta {respuesta}",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = ""
                    })
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
                        .MethodName = $"CambiaPass ({asmx_name})",
                        .Parameters = $"Error general",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = respuesta
                    })
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub cargarCodigos(Codigo As String, Prepaga As String, Plan As String, Usuario As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC SP_BuscarCodigos '" & Codigo & "','" & Prepaga & "','" & Plan & "'," & Usuario
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub BuscarMensajesNuevos(Usuario As Integer, Leido As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC SP_BuscarMensajesNuevos " & Usuario & ",  " & Leido
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub gestionProfesionales(accion As String, id As Integer, usuario As Integer, codigo As String, nombre As String, matricula As String, estado As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC SP_ABM_Profesionales '" & accion & "'," & id & ", " & usuario & ",'" & codigo & "','" & nombre & "'," & estado & ",'" & matricula & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub liquidar(Periodo As String, Prepaga As Integer, Usuario As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC SP_Liquidacion '" & Periodo & "','" & Prepaga & "', " & Usuario
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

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
End Class