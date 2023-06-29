Imports CrystalDecisions.Shared
Public Class clsReporte
    Enum crEnDestino
        Impresora = 0
        Pantalla = 1
        Archivo = 2
    End Enum

    Private mvarParametros As New List(Of String)
    Public Property Parametros() As List(Of String)
        Get
            Return mvarParametros
        End Get
        Set(ByVal value As List(Of String))
            mvarParametros = value
        End Set
    End Property

    Private mvarReporte As Object
    Public Property Reporte() As Object
        Get
            Return mvarReporte
        End Get
        Set(ByVal value As Object)
            mvarReporte = value
        End Set
    End Property
    Private mvarFormulas As New List(Of String)
    Public Property Formulas() As List(Of String)
        Get
            Return mvarFormulas
        End Get
        Set(ByVal value As List(Of String))
            mvarFormulas = value
        End Set
    End Property
    Private mvarTitulo As String
    Public Property Titulo() As String
        Get
            Return mvarTitulo
        End Get
        Set(ByVal value As String)
            mvarTitulo = value
        End Set
    End Property
    Private mvarDestino As crEnDestino
    Public Property Destino() As crEnDestino
        Get
            Return mvarDestino
        End Get
        Set(ByVal value As crEnDestino)
            mvarDestino = value
        End Set
    End Property
    Public Sub Mostrar(Centro As String, Codigo As Integer, diskFile As String)
        Dim Cr As New Presup_unico2
        Dim oCen As New clsCentros

        
        Dim I As Integer = 0
        With Cr
            oCen.SetCentro(Centro)
            '.DataSourceConnections(0).SetConnection(oCen.IP, "DS", "usuariods", "")
            .Database.Tables(0).LogOnInfo.ConnectionInfo.ServerName = oCen.IP
            .Database.Tables(0).LogOnInfo.ConnectionInfo.UserID = "usuariods"
            .Database.Tables(0).LogOnInfo.ConnectionInfo.Password = ""
            .Database.Tables(0).LogOnInfo.ConnectionInfo.DatabaseName = "DS"
            .Refresh()
            .ParameterFields("@IdPresupuesto").CurrentValues.AddValue(Codigo)
            .ParameterFields("@IdSub").CurrentValues.AddValue(1)
            .ParameterFields("@ImporteCubiertoPrepaga").CurrentValues.AddValue(0)
            .ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, diskFile)

        End With
    End Sub

End Class
