Imports System.IO.Ports

Public Enum FireDSType
    '##ModelId=3D0DB574025C
    cdNotifier = 0
    cdZettler = 1
    cdNotifierNueva = 2
    cdNotifier328 = 3
    cdNotifierAFP400 = 4
    cdAguilera = 5
    cdCerberus = 6
    cdZitonZCP2 = 7
    cdHoneywell = 8
    cdKilsen = 9
    cdNotifierID1000 = 10
    cdNotifierAM6000 = 11
    cdAlgorinet = 12
    cdBosch = 13
    cdAguilera15 = 14
    cdBoschOPC = 15
    cdSiemensFS720 = 16
    cdEsser = 17
    cdKilsenIP = 18
    cdDetNov = 19
    cdAdvantronic = 20
    cdAdvantronicMaster = 21
    cdINIMMax = 22
    cdINIMCompact = 23
    cdDetNov250 = 24
    Emulador = 99
End Enum

Public Enum EnumTipoElemento
    cdSinAsignar = -2
    cdDesconocido = -1
    cdSensor = 0
    cdPulsador = 1
    cdModulo = 2
    sdModuloSalidasEsp = 3
    cdSirena = 4
    cdModuloMixto = 5
    cdModuloEntradas = 6
    cdModuloSalidas = 7
    cdCentral = 8
    sdModuloEntradasEsp = 9
    sdEntradaSubSistema = 10
    sdSalidaSubSistema = 11
End Enum

Public Enum enCambioEstadoDispositivo
    enEnable = 1
    enDisable = 2
    enActivate = 3
    enDeactivate = 4
    enTestmodeON = 5
    enTEstmodeOFF = 6
    enLEDON = 7
    enLEDOFF = 8
End Enum

Public Enum TipoEstado
    AlarmaDispositvo = 1
    AlarmaZona = 2
    EstadoDispositivo = 3
    EstadoEntrada = 4
    EstadoPanel = 5
    EstadoPanelRole = 6
    EstadoSalida = 7
    FalloDispositivo = 8
    FalloEnergia = 9
    FalloEnergiaSalida = 10
    FalloEntrada = 11
    FalloLazo = 12
    FalloPanel = 13
    FalloSalida = 14
    FalloSubSistema = 15
    FalloZona = 16
    PanelReset = 17
End Enum

Public Enum Features
    PermiteEnviarHora = 1
    PermiteModulos = 2
    PermiteResetCentral = 4
    PermiteSilenciarSirenas = 8
    PermiteResetElementoCentral = 16
    PermiteMantenimiento = 32
    PermiteAnularHabilitarElementos = 64
    PermiteAnularHabilitarZonas = 128
    PermiteSilenciarZumbador = 256
    PermiteActivarSirenas = 512
    TieneSubCentrales = 1024
    ErrorFicheroConfiguracion = 2048
    EsCentralIP = 4096
    HaceUsoEspecialNumLazo = 8192
    HaceUsoEspecialNumElemento = 16384
    UsaModulos = 32768
    UsaModulosExtendido = 65536
    PrecisaDatosIdentificacion = 131072
    PrecisaIdentificacionTag = 262144
    PermitePonerEnAveria = 524288
    PermitePreguntarEstados = 1048576
    PermiteCargaInicial = 2097152
    PermiteSincronizacionEstados = 4194304
    HaceUsoEspecialNumElementoCanal = 8388608
    CentralOPC = 16777216
End Enum

Public Enum FireDSState
    Disconnect = 0
    Connect = 1
    [Error] = 2
End Enum

Public Enum ConnectionType
    Net = 0
    SerialPort = 1
End Enum

'Public Enum Handshake
'    None = 0
'    XOnXOff = 1
'    RequestToSend = 2
'    RequestToSendXOnXOff = 3
'End Enum

'Public Enum Parity
'    None = 0
'    Odd = 1
'    Even = 2
'    Mark = 3
'    Space = 4
'End Enum

'Public Enum StopBits
'    None = 0
'    One = 1
'    Two = 2
'    OnePointFive = 3
'End Enum

Public Structure UDTDispositivosCentral
    Public Central As FireDSType
    Public NumCentral As Integer
    Public Lazo As Integer
    Public NumElemento As Integer
    Public TipoElemento As EnumTipoElemento
    Public Descripcion As String
End Structure

Public Structure UDTTiposElementos
    Public Tipo As String
    Public Valor As String
    Public Descripcion As String
End Structure

Public Structure UDTBoschConexion
    Public NetGroup As Integer
    Public NetMode As Integer
    Public PNA As Integer
    Public DirIp As Byte()
    Public Repository As String
End Structure

Public Class UDTBoschDevice
    Public NetworkGroup As Integer
    Public NetworkNode As Integer
    Public Tipo As Long
    Public DescripcionTipo As String
    Public Number As Integer
    Public SubNumber As Integer
    Public Estado As Long
    Public Descripcion As String
    Public ReadOnly Property Texto As String
        Get
            Return "NetworkGroup: " + NetworkGroup.ToString() +
            " NetworkNode: " + NetworkNode.ToString() +
            " Tipo: " + Tipo.ToString() +
            " DescripcionTipo: " + DescripcionTipo +
            " Number: " + Number.ToString() +
            " Estado: " + Estado.ToString() +
            " Descripcion: " + Descripcion
        End Get
    End Property
    'Public EstadoLogico As Long
    'Public EstadoAdmin As Long
End Class

Public Structure UDTIdentificativoElemento
    Public Panel As Integer
    Public NetworkGroup As Integer
    Public NetworkNode As Integer
    Public Tipo As Integer
    Public Number As Integer
    Public SubNumber As Integer
    Public Lazo As Integer
    Public NumElemento As Integer
End Structure
Public Structure FireDSInfo
    Public mIdentificador As Integer
    Public Descripcion As String
    Public FuncionEspecialNumLazo As String
    Public FuncionEspecialNumElemento As String
End Structure

Public Interface IFireDS
    Inherits IDisposable

    'Propiedades
    Property Identificador() As Integer
    Property TipoCentral() As FireDSType
    Property IP() As String
    Property Port() As Integer
    Property User() As String
    Property Password() As String
    Property PortName() As String
    Property BaudRate() As Integer
    Property Panel() As Integer
    Property Parity() As IO.Ports.Parity
    Property DataBits() As Integer
    Property StopBits() As IO.Ports.StopBits
    Property Handshake() As IO.Ports.Handshake
    Property ConnectionType() As ConnectionType
    Property ParametrosBosch() As UDTBoschConexion
    Property type() As FireDSType
    ReadOnly Property BuscarCentral(ByVal Central As String) As FireDSType
    ReadOnly Property Centrales() As String()
    ReadOnly Property Central(ByVal IdCentral As FireDSType) As String
    ReadOnly Property Features() As Integer
    ReadOnly Property Info() As FireDSInfo
    ReadOnly Property State() As FireDSState

    'Eventos
    'No tocar el orden de los parametros ya que hay desarrollos en VB6 que tienen este orden
    Event ElementoCentralActivado(ByVal Lazo As Integer, ByVal NumElemento As Integer, ByVal TipoElemento As EnumTipoElemento, ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String, ByVal Tag As String)
    Event ElementoCentralPreAlarma(ByVal Lazo As Long, ByVal NumElemento As Long, ByVal TipoElemento As EnumTipoElemento, ByVal Central As Long, ByVal Fecha As Date, ByVal Mensaje As String, ByVal Tag As String)
    Event ElementoCentralDesactivado(ByVal Lazo As Integer, ByVal NumElemento As Integer, ByVal TipoElemento As EnumTipoElemento, ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String, ByVal Tag As String)
    Event PuestaEnAveria(ByVal Lazo As Integer, ByVal NumElemento As Integer, ByVal TipoElemento As EnumTipoElemento, ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String, ByVal Tag As String)
    Event QuitarDeAveria(ByVal Lazo As Integer, ByVal NumElemento As Integer, ByVal TipoElemento As EnumTipoElemento, ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String, ByVal Tag As String)
    Event ResetCentralEvent(ByVal Central As Integer, ByVal Fecha As Date)
    Event NuevoElementoCentral(ByVal NuevoElemento As UDTDispositivosCentral)
    Event RespuestaConsultaLazo(ByVal Lazo As Integer, ByVal Sensores As String, ByVal Modulos As String)
    Event InicioFalloCentral(ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String)
    Event FinFalloCentral(ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String)
    Event InicioFueraServicio(ByVal Lazo As Integer, ByVal NumElemento As Integer, ByVal TipoElemento As EnumTipoElemento, ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String, ByVal Tag As String)
    Event FinFueraServicio(ByVal Lazo As Integer, ByVal NumElemento As Integer, ByVal TipoElemento As EnumTipoElemento, ByVal Central As Integer, ByVal Fecha As Date, ByVal Mensaje As String, ByVal Tag As String)
    Event CambioValorAnalogico(ByVal Lazo As Integer, ByVal NumElemento As Integer, ByVal TipoElemento As EnumTipoElemento, ByVal Valor As Single, ByVal Central As Integer)
    Event StateChanged As EventHandler
    Event DeviceStateChanged As EventHandler
    Event Mensaje(ByVal Texto As String)
    'Event Accion(TEstado As TipoEstado, dato As Object)

    'Metodos

    Sub Connect()
    Sub Disconnect()
    Sub ActivarSirena(ByVal NumCentral As Integer, ByVal Lazo As Integer, ByVal Elemento As Integer, Optional ByVal TipoElemento As EnumTipoElemento = EnumTipoElemento.cdSinAsignar, Optional ByVal Tag As String = "")
    Sub AnularZona(ByVal NumCentral As Integer, ByVal Zona As Integer)
    Sub AnularElemento(ByVal NumCentral As Integer, ByVal Lazo As Integer, ByVal Elemento As Integer, Optional ByVal TipoElemento As EnumTipoElemento = EnumTipoElemento.cdSinAsignar, Optional ByVal Tag As String = "")
    Sub CambiarEstadoDispositivo(ByVal pDispositivo As Integer, ByVal pEstado As enCambioEstadoDispositivo)
    Sub DesActivarSirena(ByVal NumCentral As Integer, ByVal Lazo As Integer, ByVal Elemento As Integer, Optional ByVal TipoElemento As EnumTipoElemento = EnumTipoElemento.cdSinAsignar, Optional ByVal Tag As String = "")
    Sub EnviarHora(Optional ByVal Central As Integer = -1, Optional ByVal Panel As UShort = 0)
    Sub EstadoElementos(ByVal NumCentral As UShort)
    Sub HabilitarElemento(ByVal NumCentral As Integer, ByVal Lazo As Integer, ByVal Elemento As Integer, Optional ByVal TipoElemento As EnumTipoElemento = EnumTipoElemento.cdSinAsignar, Optional ByVal Tag As String = "")
    Sub HabilitarZona(ByVal NumCentral As Integer, ByVal Zona As Integer)
    Sub IniciarMantenimiento(ByVal Elementos() As UDTDispositivosCentral)
    Sub ObtenerElementosNoStandard(ByRef Tipos As UDTTiposElementos(), ByRef Subsistemas As UDTTiposElementos(), ByRef Entradas As UDTTiposElementos(), ByRef Salidas As UDTTiposElementos(), ByRef Canales As UDTTiposElementos())
    Sub PreguntarEstados(Optional ByVal CargaDeElementos As Boolean = False)
    Sub ResetPanel(ByVal Central As UShort)
    Function ResetElemento(ByVal Central As Integer, ByVal Lazo As Integer, ByVal Elemento As Integer, Optional ByVal TipoElemento As EnumTipoElemento = EnumTipoElemento.cdSinAsignar, Optional ByVal Tag As String = "") As Boolean
    Sub ResetCentral(Optional ByVal Central As Integer = -1, Optional ByVal ArrancandoAplicacion As Boolean = False, Optional ByVal Tag As String = "")
    Sub ResetCentral(Optional ByVal Central As Integer = -1, Optional ByVal Lazo As Integer = 0, Optional ByVal Elemento As Integer = 0, Optional ByVal ArrancandoAplicacion As Boolean = False, Optional ByVal Tag As String = "")
    Sub SincronizarEstados(ByVal Tags As List(Of String))
    Sub SilenciarSirenas(Optional ByVal Central As Integer = -1, Optional ByVal Lazo As Integer = 0, Optional ByVal Elemento As Integer = 0, Optional ByVal Tag As String = "")
    Sub SilenciarZumbador(Optional ByVal Central As Integer = -1, Optional ByVal Lazo As Integer = 0, Optional ByVal Elemento As Integer = 0, Optional ByVal Tag As String = "")
    Function TiposDispositivos() As UDTTiposElementos()
End Interface
