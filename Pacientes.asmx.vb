Imports System.Web.Services
Imports System.Web.Script.Services
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports Newtonsoft.Json

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="http://tempuri.org/")> _
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class Pacientes
    Inherits System.Web.Services.WebService
    Dim strCon As String = My.Settings.SRV9000_PRO1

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

        Dim str As String = "EXEC SP_WebLogin '" & user & "','" & pass & "'"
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
    Public Sub MostrarPresupuestos(DNI As String)
        Dim respuesta As String, oDb As New clsDatabase, oC As New clsCentros, Centros As List(Of clsCentros)
        Dim str As String, dt As DataTable, pac As String, fullDt As New DataTable, resulDt() As DataRow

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

                            fullDt.Rows.Add(cen.Nombre, r.Item("Codigo"), r.Item("FechaVenc"), r.Item("Importe"), IIf(r.Item("Estado") = "A", "Aceptado", "Pendiente"), r.Item("Tipo"), r.Item("Detalle"))

                        End If

                    Next
                End If
            End If

        Next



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
            Context.Response.Write(respuesta)
        End If
    End Sub
    <WebMethod()>
<ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub PacientesXMail(mail As String)
        Dim respuesta As String

        Dim str As String = "EXEC SP_WebPacientesXMail '" & mail & "'"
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
    Public Sub TurnosXPaciente(Paciente As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC SP_WebTurnosXPaciente '" & Paciente & "'"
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
    Public Sub CambiaPass(Mail As String, DNI As String, Pass As String, Cambia As Integer)
        Dim respuesta As String

        Dim str As String = "EXEC SP_WebCambiaPass '" & Mail & "', '" & DNI & "', '" & Pass & "', " & Cambia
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