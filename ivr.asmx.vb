Imports System.Web.Services
Imports System.Web.Script.Services
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Xml
Imports DentalSystem.Cross.Domain
Imports DentalSystem.Services

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
'<System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class ivr
    Inherits WebService
    Dim strCon As String = My.Settings.SRVCOMIVR
    'Public Cnn As SqlClient.SqlConnection
    Public Cmd As SqlClient.SqlCommand
    Public Da As SqlClient.SqlDataAdapter

    Dim logService As New WebServiceLogSrv()
    Dim asmx_name As String = "ivr"

    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub Hello()
        Dim resp As String
        resp = "<?xml version=""1.0"" encoding=""utf-8""?>" & vbCrLf &
                "<soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">" & vbCrLf &
                "   <soap12:Body>" & vbCrLf &
                "    <HelloResponse>" & vbCrLf &
                "       HOLA MUNDO" & vbCrLf &
                "    </HelloResponse>" & vbCrLf &
                "  </soap12:Body>" & vbCrLf &
                "</soap12:Envelope>"
        Context.Response.Write(resp)
    End Sub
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
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MD2(Especialidad As String, Categoria As Integer, Prepaga As String)
        Dim respuesta As String, dt As DataTable

        Dim str As String = "select '"

        'str = "EXEC SP_IVR_MD2 '" & Prepaga & "','" & Categoria & "', '" & Especialidad & "'"
        dt = Query("EXEC SP_IVR_MD2 '" & Prepaga & "','" & Categoria & "', '" & Especialidad & "'", My.Settings.SRVCOMIVR)

        If dt.Rows.Count = 0 Then
            str = "select '1' Centro where 1=2"
        Else
            For Each r As DataRow In dt.Rows
                str &= r.Item("Centro").ToString & ","
            Next
            str = Left(str, str.Length - 1) & "' Centro"

        End If

        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.Write(respuesta)
    End Sub
    Function NroHCLocal(HCGlobal As Integer) As Dictionary(Of String, Integer)
        Dim DL As New Dictionary(Of String, Integer)
        Dim Dt As DataTable

        'lDB.AbrirConexion(My.Settings.SRVCOM)
        'Dt = Query("select * from TB_PacientesWebCentros where idPaciente=" & HCGlobal, My.Settings.SRVCOMIVR)

        Dt = Query("SELECT Centro, MAX(HCLocal) AS HCLocal FROM TB_PacientesWebCentros where idPaciente = " + HCGlobal.ToString() + " GROUP BY Centro", My.Settings.SRVCOMIVR)

        For Each r As DataRow In Dt.Rows
            DL.Add(r.Item("Centro"), r.Item("HCLocal"))
        Next

        Return DL

    End Function
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub TurnosXPaciente(Paciente As Integer)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, pac As String, fullDt As New DataTable, DLHC As Dictionary(Of String, Integer)

        DLHC = NroHCLocal(Paciente)

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")
        Centros = oC.Info()
        fullDt.Columns.Add("Centro")
        fullDt.Columns.Add("Fecha")
        fullDt.Columns.Add("Hora")
        fullDt.Columns.Add("IDProf")
        fullDt.Columns.Add("Profesional")
        fullDt.Columns.Add("Especialidad")

        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                oDb.AbrirConexion(cen.ConnStr)

                If DLHC.ContainsKey(cen.ID) Then
                    str = "EXEC IVR_TurnosPendientes '" & DLHC.Item(cen.ID) & "'"
                    dt = Query(str, cen.ConnStr)
                    If dt.Rows.Count > 0 Then
                        For Each r As DataRow In dt.Rows
                            fullDt.Rows.Add(r.Item("Centro"), r.Item("Fecha"), r.Item("Hora"), r.Item("IDProf"), r.Item("Profesional"), r.Item("Especialidad"))

                        Next
                    End If
                End If
            End If
        Next

        oDb.Cerrar() : oDb = Nothing

        Try
            Dim row As Dictionary(Of String, Object) = Nothing
            Dim rows As New List(Of Dictionary(Of String, Object))()
            Dim serializer As New Script.Serialization.JavaScriptSerializer()
            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            'serializer.MaxJsonLength = 50000000

            For Each o As DataRow In fullDt.Rows
                row = New Dictionary(Of String, Object)()
                For i As Integer = 0 To fullDt.Columns.Count - 1
                    row.Add(fullDt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                Next
                rows.Add(row)
            Next

            If rows.Count > 0 Then
                respuesta = LeerDatos(fullDt)
            Else
                Dim xml As String = "<?xml version=""1.0"" encoding=""utf-8""?>" & vbCrLf & _
                "<soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">" & vbCrLf & _
                "   <soap12:Body>" & vbCrLf & _
                "       <root>" & vbCrLf & _
                "       </root>" & vbCrLf & _
                "   </soap12:Body>" & vbCrLf & _
                "</soap12:Envelope>"
                respuesta = xml
            End If

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        'Context.Response.ContentType = "application/json; charset=utf-8"
        'Context.Response.Write(respuesta)

        '---------------------------------------------------------------------------
        'Dim respuesta As String

        'Dim str As String = "EXEC SP_WebTurnosXPaciente '" & Paciente & "'"
        'Try
        '    respuesta = LeerDatos(str)
        'Catch ex As Exception
        '    respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
        '    'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        'End Try

        Context.Response.Write(respuesta)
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

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub IngresarWeb(Centro As String, DNI As String, Prepaga As String, Nombre As String, Apellido As String, Telefono As String, Especialidad As String, Motivo As String)

        Dim oCen As New clsCentros, lDB As New clsDatabase
        Dim respuesta As String

        oCen.SetCentro(Centro)
        If oCen.Conectado(oCen.ID) Then

            Dim str As String
            str = "exec IVR_IngresoWeb '" & Centro & "','" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "', '', '" & Especialidad & "', '" & Motivo & "', 'IVR'"
            'str = "exec SP_IVR_IngresoWeb '" & Centro & "','" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "'"

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"IngresarWeb ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
            Try
                lDB.AbrirConexion(oCen.ConnStr)
                respuesta = LeerDatos(str, lDB.Cnn)

                logService.Create(New WebServiceLog() With {
                        .MethodName = $"IngresarWeb ({asmx_name})",
                        .Parameters = $"respuesta {respuesta}",
                        .ExecutionDate = DateTime.Now,
                        .Success = True,
                        .ErrorMessage = ""
                    })
            Catch ex As Exception
                respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
                'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

                logService.Create(New WebServiceLog() With {
                            .MethodName = $"IngresarWeb ({asmx_name})",
                            .Parameters = $"Error general",
                            .ExecutionDate = DateTime.Now,
                            .Success = True,
                            .ErrorMessage = respuesta
                        })
            End Try
        Else
            respuesta = "{""error"":""" & "Centro temporalmente sin conexión" & "]""}"
        End If

        lDB.Cerrar() : lDB = Nothing

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub IngresarLlamado(Centro As String, DNI As String, Prepaga As String, Nombre As String, Apellido As String, Telefono As String, Especialidad As String, Menu1 As String, Menu2 As String)

        Dim oCen As New clsCentros, lDB As New clsDatabase
        Dim respuesta As String

        oCen.SetCentro(Centro)
        If oCen.Conectado(oCen.ID) Then

            Dim str As String
            str = "exec WA_IngresoLlamados '" & Centro & "', '" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "', '" & Especialidad & "', '" & Menu1 & "','" & Menu2 & "'"
            'str = "exec SP_IVR_IngresoWeb '" & Centro & "','" & DNI & "', '" & Prepaga & "', '" & Nombre & "', '" & Apellido & "', '" & Telefono & "'"

            logService.Create(New WebServiceLog() With {
                    .MethodName = $"IngresarLlamado ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
            Try
                lDB.AbrirConexion(oCen.ConnStr)
                respuesta = LeerDatos(str, lDB.Cnn)

                logService.Create(New WebServiceLog() With {
                    .MethodName = $"IngresarLlamado ({asmx_name})",
                    .Parameters = $"respuesta {respuesta}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
            Catch ex As Exception
                respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
                'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

                logService.Create(New WebServiceLog() With {
                    .MethodName = $"IngresarLlamado ({asmx_name})",
                    .Parameters = $"Error general",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = respuesta
                })
            End Try
        Else
            respuesta = "{""error"":""" & "Centro temporalmente sin conexión" & "]""}"
        End If

        lDB.Cerrar() : lDB = Nothing

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub BuscarSolicxPaciente(dni As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC SP_IVRSolicxPaciente '" & dni & "'"
        Try
            respuesta = LeerDatos(str)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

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

        Context.Response.Write(respuesta)
    End Sub

    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub BuscarTurnosxPaciente(idPaciente As Integer)
        'Dim respuesta As String

        'Dim str As String = "EXEC SP_IVRTurnosXPaciente '" & idPaciente & "'"
        'Try
        '    respuesta = LeerDatos(str)
        'Catch ex As Exception
        '    respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
        '    'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        'End Try

        'Context.Response.Write(respuesta)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, fullDt As New DataTable, DLHC As Dictionary(Of String, Integer)

        DLHC = NroHCLocal(idPaciente)

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")
        Centros = oC.Info()
        fullDt.Columns.Add("CodCentro")
        fullDt.Columns.Add("Centro")
        fullDt.Columns.Add("Fecha")
        fullDt.Columns.Add("Hora")
        fullDt.Columns.Add("CodProf")
        fullDt.Columns.Add("Profesional")
        fullDt.Columns.Add("Especialidad")
        fullDt.Columns.Add("CodEsp")

        For Each cen As clsCentros In Centros
            If cen.Conectado(cen.ID) Then
                Try
                    oDb.AbrirConexion(cen.ConnStr)

                    If DLHC.ContainsKey(cen.ID) Then
                        str = "EXEC IVR_TurnosPendientes '" & DLHC.Item(cen.ID) & "'"
                        dt = Query(str, cen.ConnStr)
                        If dt.Rows.Count > 0 Then
                            For Each r As DataRow In dt.Rows
                                fullDt.Rows.Add(r.Item("CodCentro"), r.Item("Centro"), r.Item("Fecha"), r.Item("Hora"), r.Item("CodProf"), r.Item("Profesional"), r.Item("Especialidad"), r.Item("CodEsp"))

                            Next
                        End If
                    End If

                Catch ex As Exception
                    'Context.Response.Write("Error de conexión")
                End Try
            End If
        Next

        oDb.Cerrar()
        oDb = Nothing

        Try
            Dim row As Dictionary(Of String, Object) = Nothing
            Dim rows As New List(Of Dictionary(Of String, Object))()
            Dim serializer As New Script.Serialization.JavaScriptSerializer()
            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            'serializer.MaxJsonLength = 50000000

            For Each o As DataRow In fullDt.Rows
                row = New Dictionary(Of String, Object)()
                For i As Integer = 0 To fullDt.Columns.Count - 1
                    row.Add(fullDt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                Next
                rows.Add(row)
            Next

            If rows.Count > 0 Then
                respuesta = LeerDatos(fullDt)
            Else
                Dim xml As String = "<?xml version=""1.0"" encoding=""utf-8""?>" & vbCrLf & _
                "<soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">" & vbCrLf & _
                "   <soap12:Body>" & vbCrLf & _
                "       <root>" & vbCrLf & _
                "       </root>" & vbCrLf & _
                "   </soap12:Body>" & vbCrLf & _
                "</soap12:Envelope>"
                respuesta = xml
            End If

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        'Context.Response.ContentType = "application/json; charset=utf-8"
        'Context.Response.Write(respuesta)

        '---------------------------------------------------------------------------
        'Dim respuesta As String

        'Dim str As String = "EXEC SP_WebTurnosXPaciente '" & Paciente & "'"
        'Try
        '    respuesta = LeerDatos(str)
        'Catch ex As Exception
        '    respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
        '    'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        'End Try

        Context.Response.Write(respuesta)

    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub ConfirmarTurno(Centro As String, Paciente As Long, Dia As String, Espec As String, Prof As Integer, Accion As Integer)
        Dim respuesta As String

        Dim str As String

        'dt = Query("select HCLocal from TB_PacientesWebCentros where idPaciente='" & Paciente & "' and Centro='" & Centro & "'")
        'pac = dt.Rows(0).Item("hclocal")

        str = "EXEC SP_IVR_ConfirmaTurno '" & Centro & "','" & Paciente & "', '" & Dia & "','" & Espec & "','" & Prof & "','" & Accion & "'"

        logService.Create(New WebServiceLog() With {
                    .MethodName = $"ConfirmarTurno ({asmx_name})",
                    .Parameters = $"Ejecutando SP {str}",
                    .ExecutionDate = DateTime.Now,
                    .Success = True,
                    .ErrorMessage = ""
                })
        Try
            respuesta = LeerDatos(str)

            logService.Create(New WebServiceLog() With {
            .MethodName = $"ConfirmarTurno ({asmx_name})",
            .Parameters = $"respuesta {respuesta}",
            .ExecutionDate = DateTime.Now,
            .Success = True,
            .ErrorMessage = ""
        })
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")

            logService.Create(New WebServiceLog() With {
            .MethodName = "ConfirmarTurno  ({asmx_name})",
            .Parameters = $"Error general",
            .ExecutionDate = DateTime.Now,
            .Success = True,
            .ErrorMessage = respuesta
        })
        End Try

        Context.Response.Write(respuesta)
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Xml, UseHttpGet:=True)>
    Public Sub MenuEspecialidades(Categoria As Integer, Etapa As Integer, Dato As String)
        Dim respuesta As String

        Dim str As String

        str = "EXEC SP_IVR_MD1 " & Categoria & ", " & Etapa & ",'" & Dato & "'"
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
                If C.State <> ConnectionState.Closed Then C.Close()
            End If
        End Try

        Return Resp

    End Function
    Function LeerDatos(Dt As DataTable) As String
        Dim rows As New List(Of Dictionary(Of String, Object))()

        Dim xml As String = "<?xml version=""1.0"" encoding=""utf-8""?>" & vbCrLf & _
                "<soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">" & vbCrLf & _
                "   <soap12:Body>" & vbCrLf & _
                "       <root>" & vbCrLf


        Try

            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            For Each o As DataRow In Dt.Rows
                'row = New Dictionary(Of String, Object)()
                For i As Integer = 0 To Dt.Columns.Count - 1
                    'row.Add(dt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                    xml = xml & "           <" & Dt.Columns(i).ColumnName & ">" & o.Item(i) & "</" & Dt.Columns(i).ColumnName & ">" & vbCrLf
                Next
                'rows.Add(row)
            Next
            xml = xml & "       </root>" & vbCrLf & _
            "   </soap12:Body>" & vbCrLf & _
            "</soap12:Envelope>"

            
        Catch ex As Exception
            xml = "Error: " & ex.Message

        End Try

        If rows.Count > 0 Then


            Return xml
        Else

            Return xml
        End If

    End Function

    Function LeerDatos(query As String, Optional Cnn As SqlConnection = Nothing) As String
        Dim C As New SqlConnection(strCon)

        'Dim row As Dictionary(Of String, Object) = Nothing
        Dim rows As New List(Of Dictionary(Of String, Object))()

        Dim Cadena As String = query
        Dim dt As New DataTable
        Dim xml As String = "<?xml version=""1.0"" encoding=""utf-8""?>" & vbCrLf & _
                "<soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">" & vbCrLf & _
                "   <soap12:Body>" & vbCrLf & _
                "       <root>" & vbCrLf


        Try

            Dim context As New HttpContext(HttpContext.Current.Request, HttpContext.Current.Response)

            If Not Equals(Cnn, Nothing) Then
                C = Cnn
            End If

            Using cmd As New SqlCommand(Cadena, C)
                With cmd
                    .CommandTimeout = 270
                    .CommandType = CommandType.Text

                    If C.State <> ConnectionState.Closed Then C.Close()
                    SqlConnection.ClearAllPools()
                    C.Open()

                End With

                Dim R As New SqlDataAdapter(cmd)
                R.Fill(dt)

                For Each o As DataRow In dt.Rows
                    'row = New Dictionary(Of String, Object)()
                    For i As Integer = 0 To dt.Columns.Count - 1
                        'row.Add(dt.Columns(i).ColumnName, o.ItemArray(i).ToString)
                        xml = xml & "           <" & dt.Columns(i).ColumnName & ">" & o.Item(i) & "</" & dt.Columns(i).ColumnName & ">" & vbCrLf
                    Next
                    'rows.Add(row)
                Next
                xml = xml & "       </root>" & vbCrLf & _
                "   </soap12:Body>" & vbCrLf & _
                "</soap12:Envelope>"

            End Using

        Catch ex As Exception
            xml = "Error: " & ex.Message
            'row = New Dictionary(Of String, Object)()
            'row.Add("Respuesta", ex.Message)
            'row.Add("Codigo", -1)
            'rows.Add(row)
        Finally
            If C.State <> ConnectionState.Closed Then C.Close()
        End Try

        If rows.Count > 0 Then


            Return xml
            'Return JsonConvert.SerializeObject(rows, Formatting.Indented)
        Else

            'row = New Dictionary(Of String, Object)()
            'row.Add("Respuesta", "null")
            'rows.Add(row)
            Return xml
        End If
        C = Nothing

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
        Dim Dt As New DataTable
        Dim lCnn As New SqlClient.SqlConnection
        On Error GoTo errHandler

        If strcon <> "" Then

            lCnn.ConnectionString = strcon
            lCnn.Open()
            'AbrirConexion(strcon)
            Cmd = New SqlClient.SqlCommand
            Cmd.CommandText = Cadena
            Cmd.Connection = lCnn
            Da = New SqlClient.SqlDataAdapter(Cmd)
            'Else
            '    Cmd = New SqlClient.SqlCommand
            '    Cmd.CommandText = Cadena
            '    Cmd.Connection = Cnn
            '    Da = New SqlClient.SqlDataAdapter(Cmd)

        End If

        Da.Fill(Dt)
        Query = Dt

        'uErr = ""
        Exit Function

errHandler:
        'uErr = Err.Description
    End Function
End Class