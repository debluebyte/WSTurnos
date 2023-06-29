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
Public Class WebService2
    Inherits System.Web.Services.WebService
    Dim strCon As String = My.Settings.SRV9000_Consumos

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