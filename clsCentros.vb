Structure tpCentros
    Dim IdCentro As String,
    Nombre As String,
    Direccion As String,
    Telefono As String,
    ip As String,
    Activo As Integer,
    ServerSidexis As String,
    RutaSidexis As String,
    ConnStr As String
End Structure



Public Class clsCentros

    Dim InfoCentro As tpCentros

    Public Function Info(Optional Centro As String = "", Optional Nombre As String = "") As List(Of clsCentros)
        '<EhHeader>
        On Error GoTo Info_Err
        '</EhHeader>
        Dim R As DataTable, Cadena As String
        Dim ColCentros As New List(Of clsCentros), oC As clsCentros
        Dim sErr As String, I As Long = 0
        Dim oDB As New clsDatabase
        oDB.AbrirConexion(My.Settings.SRVCOMBOT)

        Cadena = "select * from tb_centros where NombreWeb<>''"
        If Centro <> "" Then
            Cadena = Cadena & " where Centro='" & Centro & "'"
        ElseIf Nombre <> "" Then
            Cadena = Cadena & " where Nombre='" & Nombre & "'"
        End If

        R = oDB.LeerDatos(Cadena)

        Do While I < R.Rows.Count
            oC = New clsCentros
            oC.SetCentro(R.Rows(I).Item("Centro"))

            ColCentros.Add(oC)

            I += 1
        Loop

        oDB.Cerrar()

        Info = ColCentros

        Exit Function
Info_Err:
        'MsgBox("Error: " & Err.Description, vbExclamation)

    End Function
    Public Sub SetCentro(IdCentro As String)
        Dim Cadena As String, R As DataTable
        Dim oDB As New clsDatabase
        oDB.AbrirConexion(My.Settings.SRVCOMBOT)

        Cadena = "select * from tb_centros where centro='" & IdCentro & "'"

        R = oDB.LeerDatos(Cadena)
        If R.Rows.Count = 0 Then Exit Sub

        On Error Resume Next
        With InfoCentro
            .Activo = R.Rows(0).Item("EsPropio")
            .Direccion = R.Rows(0).Item("Direccion")
            .IdCentro = R.Rows(0).Item("Centro")
            .ip = R.Rows(0).Item("ip")
            .Nombre = R.Rows(0).Item("Nombre")
            .Telefono = R.Rows(0).Item("Telefono")
            .ServerSidexis = R.Rows(0).Item("ServerSidexis")
            .RutaSidexis = R.Rows(0).Item("RutaSidexis")
            Select Case IdCentro
                Case "9001"
                    .ConnStr = My.Settings.SRV9001_PRO
                Case "9002"
                    .ConnStr = My.Settings.SRV9002_PRO
                Case "9004"
                    .ConnStr = My.Settings.SRV9004_PRO
                Case "9006"
                    .ConnStr = My.Settings.SRV9006_PRO
                Case "9007"
                    .ConnStr = My.Settings.SRV9007_PRO
                Case "9009"
                    .ConnStr = My.Settings.SRV9009_PRO
            End Select


        End With

        oDB.Cerrar()

    End Sub
    Public ReadOnly Property IP As String
        Get
            Return InfoCentro.ip
        End Get
    End Property
    Public ReadOnly Property Nombre As String
        Get
            Return InfoCentro.Nombre
        End Get
    End Property
    Public ReadOnly Property ConnStr As String
        Get
            Return InfoCentro.ConnStr
        End Get
    End Property
    Public ReadOnly Property ID As String
        Get
            Return InfoCentro.IdCentro
        End Get
    End Property
    Public ReadOnly Property RutaSidexis As String
        Get
            Return InfoCentro.RutaSidexis
        End Get
    End Property
    Public ReadOnly Property ServerSidexis As String
        Get
            Return InfoCentro.ServerSidexis
        End Get
    End Property

    Public Function Conectado(Centro As String) As Boolean
        SetCentro(Centro)


        Conectado = My.Computer.Network.Ping(IP)
        

    End Function

    Public Sub New()

    End Sub

    Protected Overrides Sub Finalize()

        MyBase.Finalize()
    End Sub
End Class
