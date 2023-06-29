Imports System.Web.Services
Imports System.Web.Script.Services
Imports System.ComponentModel
Imports System.Data.SqlClient
Imports Newtonsoft.Json

' Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente.
' <System.Web.Script.Services.ScriptService()> _

<WebService(Namespace:="http://tempuri.org/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<ToolboxItem(False)>
Public Class WebService1
    Inherits WebService
    Dim strCon As String = My.Settings.SRV9000_PRO1


    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub CustomQuery(Centro As String, Cadena As String, Tipo As String)
        strCon = cs(Centro)

        Context.Response.ContentType = "application/json"
        If Tipo = "Q" Then
            Context.Response.Write(LeerDatos(Cadena))
        Else
            Context.Response.Write(Ejecutar(Cadena))
        End If

        Context.Response.End()

    End Sub

    <WebMethod()>
    <ScriptMethod(ResponseFormat:=ResponseFormat.Json, UseHttpGet:=True)>
    Public Sub LeerToken(Cadena As String, Accion As Integer)
        '900600002875201828091240000000693####PRO
        Dim respuesta As String = String.Empty

        Try
            Dim Centro As String = Left(Cadena, 4)
            Dim HC As Long = Mid(Cadena, 5, 8)
            Dim Anio As String = Mid(Cadena, 13, 4)
            Dim Dia As String = Mid(Cadena, 17, 2)
            Dim Mes As String = Mid(Cadena, 19, 2)
            'Dim Hora As String = Mid(Cadena, 21, 2)
            'Dim Minuto As String = Mid(Cadena, 23, 2)
            Dim Prof As Long = Mid(Cadena, 25, 8)
            Dim LenEspec As Integer = Mid(Cadena, 33, 1)
            Dim Espec As String = Right(Cadena, LenEspec)
            Dim Fecha As String = Dia & "/" & Mes & "/" & Anio
            Dim str As String = "EXEC dbo.sp_ConfirmaTurno '" & Fecha & "','" & Espec & "'," & Prof.ToString & "," & HC.ToString & "," & Accion.ToString

            strCon = cs(Centro)
            respuesta = LeerDatos(str)

        Catch ex As Exception
            respuesta = "{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}"
            'Context.Response.Write("{""error"":""" & ex.Message.Trim & "-" & " - [" & ex.InnerException.Message & "]""}")
        End Try

        Context.Response.ContentType = "application/json"
        Context.Response.Write(respuesta)
        Context.Response.End()

    End Sub

    Public Function cs(Centro As String) As String
        Dim str As String = String.Empty

        Try
            str = My.Settings.Item(String.Format("SRV{0}_PRO", Centro))

            'Dim rootWebConfig As System.Configuration.Configuration = Web.Configuration.WebConfigurationManager.OpenWebConfiguration("/MyWebSiteRoot")
            ''rootWebConfig = Web.Configuration.WebConfigurationManager.OpenWebConfiguration("/MyWebSiteRoot")
            'Dim connString As ConnectionStringSettings

            'If (rootWebConfig.ConnectionStrings.ConnectionStrings.Count > 0) Then
            '    connString = rootWebConfig.ConnectionStrings.ConnectionStrings(Centro)

            '    If connString.ConnectionString = Nothing Then
            '        Console.WriteLine("Faltan connectionstring para el centro " & Centro)
            '    End If
            '    str = connString.ConnectionString

            'End If
        Catch ex As Exception
            str = "Error"
        End Try

        Return str

    End Function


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

            Resp = dt.Rows(0).ItemArray(0).ToString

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
            Return String.Empty
        End If

    End Function

End Class

Public Class Persona
    Public Property Nombre As String
    Public Property DNI As String
End Class