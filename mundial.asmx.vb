Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.ComponentModel
Imports System.Web.Script.Services
Imports System.Data.SqlClient
Imports Newtonsoft.Json
Imports System.IO

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<System.Web.Services.WebService(Namespace:="http://tempuri.org/")> _
<System.Web.Services.WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<ToolboxItem(False)> _
Public Class mundial
    Inherits System.Web.Services.WebService
    Dim strCon As String = My.Settings.SRVCOMQATAR
    'Public Cnn As SqlClient.SqlConnection
    Public Cmd As SqlClient.SqlCommand
    Public Da As SqlClient.SqlDataAdapter

    <WebMethod()> _
    Public Function LeerResultados() As String
        Dim oDb As New clsDatabase, dt As DataTable
        Dim Cadena As String = "select jugador, count(1) Jugados, sum(puntosresul) Resultados, sum(puntosgoles) Goles, sum(puntosresul+puntosgoles) Total"
        Cadena &= " from jugadas"
        Cadena &= " where puntosresul Is Not null"
        Cadena &= " group by jugador"

        Context.Response.ContentType = "application/json; charset=utf-8"

        oDb.AbrirConexion(strCon)

        Dim Respuesta As String

        Try
            respuesta = LeerDatos(Cadena)
        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(respuesta)

    End Function
    Public Function LeerPartidosGanados() As String
        Dim oDb As New clsDatabase
        Dim Cadena As String = "select j.jugador, golesl Local, golesv Visitante,"
        Cadena &= " case when golesv=golvisita and golesl=gollocal then 5 else 3 end Puntos"
        Cadena &= " from jugadas j left join partidos p on j.idpartido=p.id"
        Cadena &= " where p.id = 6 And p.resultado = j.resultado"


        Context.Response.ContentType = "application/json; charset=utf-8"

        oDb.AbrirConexion(strCon)

        Dim Respuesta As String

        Try
            Respuesta = LeerDatos(Cadena)
        Catch ex As Exception
            Respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try
        Context.Response.ContentType = "application/json; charset=utf-8"
        Context.Response.Write(Respuesta)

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
    <WebMethod()> _
    Public Function HelloWorld() As String
        Return "Hello World"
    End Function

End Class