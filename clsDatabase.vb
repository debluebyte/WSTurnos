Public Class clsDatabase
    Public Cnn As SqlClient.SqlConnection
    Public Cmd As SqlClient.SqlCommand
    Public Da As SqlClient.SqlDataAdapter
    Public Centro As String
    Private uErr As String



    Public Function AbrirConexion(Optional strcon As String = "") As SqlClient.SqlConnection
        Dim tempCnn As New SqlClient.SqlConnection
        On Error GoTo errHandler

        If strcon = "" Then
            Select Case Centro
                Case "9001"
                    tempCnn.ConnectionString = My.Settings.SRV9001_PRO
                Case "9002"
                    tempCnn.ConnectionString = My.Settings.SRV9002_PRO
                Case "9004"
                    tempCnn.ConnectionString = My.Settings.SRV9004_PRO
                Case "9006"
                    tempCnn.ConnectionString = My.Settings.SRV9006_PRO
                Case "9007"
                    tempCnn.ConnectionString = My.Settings.SRV9007_PRO
                Case "9009"
                    tempCnn.ConnectionString = My.Settings.SRV9009_PRO

            End Select
            tempCnn.Open()
        Else
            tempCnn.ConnectionString = strcon
            tempCnn.Open()
        End If
        Cnn = tempCnn
        AbrirConexion = tempCnn

        Exit Function

errHandler:
        uErr = Err.Description

    End Function
    Public Sub Cerrar()
        If Cnn.State <> ConnectionState.Closed Then
            Cnn.Close()
            Cnn = Nothing
        End If



    End Sub
    Public Function LeerDatos(Cadena As String, Optional strcon As String = "") As DataTable
        Dim Dt As New DataTable
        On Error GoTo errHandler

        If Cnn Is Nothing Then
            AbrirConexion(strcon)
        End If
        Cmd = New SqlClient.SqlCommand
        Cmd.CommandText = Cadena
        Cmd.Connection = Cnn
        Da = New SqlClient.SqlDataAdapter(Cmd)

        Da.Fill(Dt)
        LeerDatos = Dt

        uErr = ""
        Exit Function

errHandler:
        uErr = Err.Description
    End Function
    Public Function LeerDatos(Cadena As String, ByRef sErr As String, Optional strcon As String = "") As DataTable
        On Error GoTo errHandler

        Dim Dt As New DataTable
        If Cnn Is Nothing Then
            AbrirConexion(strcon)
        End If
        Cmd = New SqlClient.SqlCommand
        Cmd.CommandText = Cadena
        Cmd.Connection = Cnn
        Da = New SqlClient.SqlDataAdapter(Cmd)

        Da.Fill(Dt)
        LeerDatos = Dt

        uErr = ""
        Exit Function

errHandler:
        sErr = Err.Description
    End Function

    Public Sub New()
        Cnn = New SqlClient.SqlConnection

    End Sub
    Public Function Ejecutar(Cadena As String, Optional strCon As String = "", Optional C As SqlClient.SqlConnection = Nothing) As Integer
        Dim com As New SqlClient.SqlCommand
        On Error GoTo errHandler

        com.CommandType = CommandType.Text
        com.CommandText = Cadena

        If Not C Is Nothing Then
            com.Connection = C
        Else
            com.Connection = Cnn
        End If

        Ejecutar = com.ExecuteNonQuery()

        uErr = ""
        Exit Function

errHandler:
        uErr = Err.Description
    End Function
    Public ReadOnly Property UltimoError As String
        Get
            UltimoError = uErr
        End Get
    End Property

    Protected Overrides Sub Finalize()
        If Cnn Is Nothing Then Exit Sub
        On Error Resume Next
        If Cnn.State <> ConnectionState.Closed Then Cnn.Close()
        MyBase.Finalize()
    End Sub
End Class
