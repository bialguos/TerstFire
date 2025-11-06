using System;
using System.Collections.Generic;
using System.IO.Ports;

namespace Dorlet.FireDS.Common
{
    public enum FireDSType
    {
        cdNotifier = 0,
        cdZettler = 1,
        cdNotifierNueva = 2,
        cdNotifier328 = 3,
        cdNotifierAFP400 = 4,
        cdAguilera = 5,
        cdCerberus = 6,
        cdZitonZCP2 = 7,
        cdHoneywell = 8,
        cdKilsen = 9,
        cdNotifierID1000 = 10,
        cdNotifierAM6000 = 11,
        cdAlgorinet = 12,
        cdBosch = 13,
        cdAguilera15 = 14,
        cdBoschOPC = 15,
        cdSiemensFS720 = 16,
        cdEsser = 17,
        cdKilsenIP = 18,
        cdDetNov = 19,
        cdAdvantronic = 20,
        cdAdvantronicMaster = 21,
        cdINIMMax = 22,
        cdINIMCompact = 23,
        cdDetNov250 = 24,
        Emulador = 99
    }

    public enum EnumTipoElemento
    {
        cdSinAsignar = -2,
        cdDesconocido = -1,
        cdSensor = 0,
        cdPulsador = 1,
        cdModulo = 2,
        sdModuloSalidasEsp = 3,
        cdSirena = 4,
        cdModuloMixto = 5,
        cdModuloEntradas = 6,
        cdModuloSalidas = 7,
        cdCentral = 8,
        sdModuloEntradasEsp = 9,
        sdEntradaSubSistema = 10,
        sdSalidaSubSistema = 11
    }

    public enum enCambioEstadoDispositivo
    {
        enEnable = 1,
        enDisable = 2,
        enActivate = 3,
        enDeactivate = 4,
        enTestmodeON = 5,
        enTEstmodeOFF = 6,
        enLEDON = 7,
        enLEDOFF = 8
    }

    public enum TipoEstado
    {
        AlarmaDispositvo = 1,
        AlarmaZona = 2,
        EstadoDispositivo = 3,
        EstadoEntrada = 4,
        EstadoPanel = 5,
        EstadoPanelRole = 6,
        EstadoSalida = 7,
        FalloDispositivo = 8,
        FalloEnergia = 9,
        FalloEnergiaSalida = 10,
        FalloEntrada = 11,
        FalloLazo = 12,
        FalloPanel = 13,
        FalloSalida = 14,
        FalloSubSistema = 15,
        FalloZona = 16,
        PanelReset = 17
    }

    [Flags]
    public enum Features
    {
        PermiteEnviarHora = 1,
        PermiteModulos = 2,
        PermiteResetCentral = 4,
        PermiteSilenciarSirenas = 8,
        PermiteResetElementoCentral = 16,
        PermiteMantenimiento = 32,
        PermiteAnularHabilitarElementos = 64,
        PermiteAnularHabilitarZonas = 128,
        PermiteSilenciarZumbador = 256,
        PermiteActivarSirenas = 512,
        TieneSubCentrales = 1024,
        ErrorFicheroConfiguracion = 2048,
        EsCentralIP = 4096,
        HaceUsoEspecialNumLazo = 8192,
        HaceUsoEspecialNumElemento = 16384,
        UsaModulos = 32768,
        UsaModulosExtendido = 65536,
        PrecisaDatosIdentificacion = 131072,
        PrecisaIdentificacionTag = 262144,
        PermitePonerEnAveria = 524288,
        PermitePreguntarEstados = 1048576,
        PermiteCargaInicial = 2097152,
        PermiteSincronizacionEstados = 4194304,
        HaceUsoEspecialNumElementoCanal = 8388608,
        CentralOPC = 16777216
    }

    public enum FireDSState
    {
        Disconnect = 0,
        Connect = 1,
        Error = 2
    }

    public enum ConnectionType
    {
        Net = 0,
        SerialPort = 1
    }

    public struct UDTDispositivosCentral
    {
        public FireDSType Central;
        public int NumCentral;
        public int Lazo;
        public int NumElemento;
        public EnumTipoElemento TipoElemento;
        public string Descripcion;
    }

    public struct UDTTiposElementos
    {
        public string Tipo;
        public string Valor;
        public string Descripcion;
    }

    public struct UDTBoschConexion
    {
        public int NetGroup;
        public int NetMode;
        public int PNA;
        public byte[] DirIp;
        public string Repository;
    }

    public class UDTBoschDevice
    {
        public int NetworkGroup { get; set; }
        public int NetworkNode { get; set; }
        public long Tipo { get; set; }
        public string DescripcionTipo { get; set; }
        public int Number { get; set; }
        public int SubNumber { get; set; }
        public long Estado { get; set; }
        public string Descripcion { get; set; }

        public string Texto
        {
            get
            {
                return "NetworkGroup: " + NetworkGroup.ToString() +
                       " NetworkNode: " + NetworkNode.ToString() +
                       " Tipo: " + Tipo.ToString() +
                       " DescripcionTipo: " + DescripcionTipo +
                       " Number: " + Number.ToString() +
                       " Estado: " + Estado.ToString() +
                       " Descripcion: " + Descripcion;
            }
        }
    }

    public struct UDTIdentificativoElemento
    {
        public int Panel;
        public int NetworkGroup;
        public int NetworkNode;
        public int Tipo;
        public int Number;
        public int SubNumber;
        public int Lazo;
        public int NumElemento;
    }

    public struct FireDSInfo
    {
        public int mIdentificador;
        public string Descripcion;
        public string FuncionEspecialNumLazo;
        public string FuncionEspecialNumElemento;
    }

    public interface IFireDS : IDisposable
    {
        // Properties
        int Identificador { get; set; }
        FireDSType TipoCentral { get; set; }
        string IP { get; set; }
        int Port { get; set; }
        string User { get; set; }
        string Password { get; set; }
        string PortName { get; set; }
        int BaudRate { get; set; }
        int Panel { get; set; }
        Parity Parity { get; set; }
        int DataBits { get; set; }
        StopBits StopBits { get; set; }
        Handshake Handshake { get; set; }
        ConnectionType ConnectionType { get; set; }
        UDTBoschConexion ParametrosBosch { get; set; }
        FireDSType type { get; set; }
        FireDSType BuscarCentral(string Central);
        string[] Centrales { get; }
        string Central(FireDSType IdCentral);
        int Features { get; }
        FireDSInfo Info { get; }
        FireDSState State { get; }

        // Events
        event ElementoCentralActivadoEventHandler ElementoCentralActivado;
        event ElementoCentralPreAlarmaEventHandler ElementoCentralPreAlarma;
        event ElementoCentralDesactivadoEventHandler ElementoCentralDesactivado;
        event PuestaEnAveriaEventHandler PuestaEnAveria;
        event QuitarDeAveriaEventHandler QuitarDeAveria;
        event ResetCentralEventEventHandler ResetCentralEvent;
        event NuevoElementoCentralEventHandler NuevoElementoCentral;
        event RespuestaConsultaLazoEventHandler RespuestaConsultaLazo;
        event InicioFalloCentralEventHandler InicioFalloCentral;
        event FinFalloCentralEventHandler FinFalloCentral;
        event InicioFueraServicioEventHandler InicioFueraServicio;
        event FinFueraServicioEventHandler FinFueraServicio;
        event CambioValorAnalogicoEventHandler CambioValorAnalogico;
        event EventHandler StateChanged;
        event EventHandler DeviceStateChanged;
        event MensajeEventHandler Mensaje;

        // Methods
        void Connect();
        void Disconnect();
        void ActivarSirena(int NumCentral, int Lazo, int Elemento, EnumTipoElemento TipoElemento = EnumTipoElemento.cdSinAsignar, string Tag = "");
        void AnularZona(int NumCentral, int Zona);
        void AnularElemento(int NumCentral, int Lazo, int Elemento, EnumTipoElemento TipoElemento = EnumTipoElemento.cdSinAsignar, string Tag = "");
        void CambiarEstadoDispositivo(int pDispositivo, enCambioEstadoDispositivo pEstado);
        void DesActivarSirena(int NumCentral, int Lazo, int Elemento, EnumTipoElemento TipoElemento = EnumTipoElemento.cdSinAsignar, string Tag = "");
        void EnviarHora(int Central = -1, ushort Panel = 0);
        void EstadoElementos(ushort NumCentral);
        void HabilitarElemento(int NumCentral, int Lazo, int Elemento, EnumTipoElemento TipoElemento = EnumTipoElemento.cdSinAsignar, string Tag = "");
        void HabilitarZona(int NumCentral, int Zona);
        void IniciarMantenimiento(UDTDispositivosCentral[] Elementos);
        void ObtenerElementosNoStandard(ref UDTTiposElementos[] Tipos, ref UDTTiposElementos[] Subsistemas, ref UDTTiposElementos[] Entradas, ref UDTTiposElementos[] Salidas, ref UDTTiposElementos[] Canales);
        void PreguntarEstados(bool CargaDeElementos = false);
        void ResetPanel(ushort Central);
        bool ResetElemento(int Central, int Lazo, int Elemento, EnumTipoElemento TipoElemento = EnumTipoElemento.cdSinAsignar, string Tag = "");
        void ResetCentral(int Central = -1, bool ArrancandoAplicacion = false, string Tag = "");
        void ResetCentral(int Central = -1, int Lazo = 0, int Elemento = 0, bool ArrancandoAplicacion = false, string Tag = "");
        void SincronizarEstados(List<string> Tags);
        void SilenciarSirenas(int Central = -1, int Lazo = 0, int Elemento = 0, string Tag = "");
        void SilenciarZumbador(int Central = -1, int Lazo = 0, int Elemento = 0, string Tag = "");
        UDTTiposElementos[] TiposDispositivos();
    }

    // Event handler delegates
    public delegate void ElementoCentralActivadoEventHandler(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag);
    public delegate void ElementoCentralPreAlarmaEventHandler(long Lazo, long NumElemento, EnumTipoElemento TipoElemento, long Central, DateTime Fecha, string Mensaje, string Tag);
    public delegate void ElementoCentralDesactivadoEventHandler(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag);
    public delegate void PuestaEnAveriaEventHandler(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag);
    public delegate void QuitarDeAveriaEventHandler(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag);
    public delegate void ResetCentralEventEventHandler(int Central, DateTime Fecha);
    public delegate void NuevoElementoCentralEventHandler(UDTDispositivosCentral NuevoElemento);
    public delegate void RespuestaConsultaLazoEventHandler(int Lazo, string Sensores, string Modulos);
    public delegate void InicioFalloCentralEventHandler(int Central, DateTime Fecha, string Mensaje);
    public delegate void FinFalloCentralEventHandler(int Central, DateTime Fecha, string Mensaje);
    public delegate void InicioFueraServicioEventHandler(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag);
    public delegate void FinFueraServicioEventHandler(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag);
    public delegate void CambioValorAnalogicoEventHandler(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, float Valor, int Central);
    public delegate void MensajeEventHandler(string Texto);
}
