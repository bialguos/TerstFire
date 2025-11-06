using System;
using System.Collections.ObjectModel;
using System.Linq;
using Dorlet.FireDS.Common;

namespace Dorlet.FireDS.Test
{
    public class FireStations : Collection<IFireDS>
    {
        public delegate void StationStateEventHandler(IFireDS Station);
        public event StationStateEventHandler StationStateChanged;

        public delegate void MessageEventHandler(string Message);
        public event MessageEventHandler Message;

        public class Elemento
        {
            public int NumCentral;
            public int Lazo;
            public int Elemento;
            public EnumTipoElemento TipoElemento;
            public string Tag;
        }

        public void AddStation(IFireDS station)
        {
            station.ElementoCentralActivado += OnElementoCentralActivado;
            station.ElementoCentralPreAlarma += OnElementoCentralPreAlarma;
            station.ElementoCentralDesactivado += OnElementoCentralDesactivado;
            station.PuestaEnAveria += OnPuestaEnAveria;
            station.QuitarDeAveria += OnQuitarDeAveria;
            station.ResetCentralEvent += OnResetCentral;
            station.NuevoElementoCentral += OnNuevoElementoCentral;
            station.RespuestaConsultaLazo += OnRespuestaConsultaLazo;
            station.InicioFalloCentral += OnInicioFalloCentral;
            station.FinFalloCentral += OnFinFalloCentral;
            station.InicioFueraServicio += OnInicioFueraServicio;
            station.FinFueraServicio += OnFinFueraServicio;
            station.CambioValorAnalogico += OnCambioValorAnalogico;
            station.Mensaje += OnMessage;
            station.StateChanged += OnStationStateChanged;

            Add(station);
        }

        public void RemoveStation(IFireDS station)
        {
            station.ElementoCentralActivado -= OnElementoCentralActivado;
            station.ElementoCentralPreAlarma -= OnElementoCentralPreAlarma;
            station.ElementoCentralDesactivado -= OnElementoCentralDesactivado;
            station.PuestaEnAveria -= OnPuestaEnAveria;
            station.QuitarDeAveria -= OnQuitarDeAveria;
            station.ResetCentralEvent -= OnResetCentral;
            station.NuevoElementoCentral -= OnNuevoElementoCentral;
            station.RespuestaConsultaLazo -= OnRespuestaConsultaLazo;
            station.InicioFalloCentral -= OnInicioFalloCentral;
            station.FinFalloCentral -= OnFinFalloCentral;
            station.InicioFueraServicio -= OnInicioFueraServicio;
            station.FinFueraServicio -= OnFinFueraServicio;
            station.CambioValorAnalogico -= OnCambioValorAnalogico;
            station.Mensaje -= OnMessage;
            station.StateChanged -= OnStationStateChanged;

            Remove(station);
        }

        public void ConnectStation(string ip, int port, UDTDispositivosCentral[] elementos)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == ip && x.Port == port)?.Connect();
                Items.FirstOrDefault(x => x.IP == ip && x.Port == port)?.IniciarMantenimiento(elementos);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ConnectStation" + ex.Message);
            }
        }

        public void DisconnectStation(string ip, int port)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == ip && x.Port == port)?.Disconnect();
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ConnectStation" + ex.Message);
            }
        }

        public void ConnectAll()
        {
            try
            {
                foreach (var station in Items.Where(x => x.State != FireDSState.Connect))
                {
                    station.Connect();
                }
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ConnectAll" + ex.Message);
            }
        }

        public void DisconnectAll()
        {
            try
            {
                foreach (var station in Items.Where(x => x.State == FireDSState.Connect))
                {
                    station.Disconnect();
                }
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.DisconnectAll" + ex.Message);
            }
        }

        public void SendTime(string ip, int port, int id, int panel)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == ip && x.Port == port)?.EnviarHora(id, (ushort)panel);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.SendTime" + ex.Message);
            }
        }

        public void MuteBuzzer(string iP, int port, int id, int panel)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.SilenciarZumbador(id, panel);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.MuteBuzzer" + ex.Message);
            }
        }

        public void MuteBuzzerPRO(string iP, int port, Elemento device, enCambioEstadoDispositivo deviceStatus)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.SilenciarZumbador(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.MuteSirens" + ex.Message);
            }
        }

        public void MuteSirens(string iP, int port, int id, int panel)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.SilenciarSirenas(id, panel);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.MuteSirens" + ex.Message);
            }
        }

        public void MuteSirensPRO(string iP, int port, Elemento device, enCambioEstadoDispositivo deviceStatus)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.SilenciarSirenas(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.MuteSirens" + ex.Message);
            }
        }

        public void ChangeDeviceStatus(string iP, int port, int device, enCambioEstadoDispositivo deviceStatus)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.CambiarEstadoDispositivo(device, deviceStatus);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ChangeDeviceStatus" + ex.Message);
            }
        }

        public void AnularElemento(string iP, int port, Elemento device, enCambioEstadoDispositivo deviceStatus)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.AnularElemento(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ChangeDeviceStatus" + ex.Message);
            }
        }

        public void HabilitarElemento(string iP, int port, Elemento device, enCambioEstadoDispositivo deviceStatus)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.HabilitarElemento(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ChangeDeviceStatus" + ex.Message);
            }
        }

        public void ActivarSirena(string iP, int port, Elemento device, enCambioEstadoDispositivo deviceStatus)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.ActivarSirena(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ChangeDeviceStatus" + ex.Message);
            }
        }

        public void DesactivarSirena(string iP, int port, Elemento device, enCambioEstadoDispositivo deviceStatus)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.DesActivarSirena(device.NumCentral, device.Lazo, device.Elemento, device.TipoElemento);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ChangeDeviceStatus" + ex.Message);
            }
        }

        public void ResetPanel(string iP, int port, ushort panel)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.ResetPanel(panel);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ResetPanel" + ex.Message);
            }
        }

        public void ResetCentral(string iP, int port, int panel)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.ResetCentral(panel, false);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ResetPanel" + ex.Message);
            }
        }

        public void ResetCentral(string iP, int port, int panel, string tag = "")
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.ResetCentral(panel, 0, 0, false, tag);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ResetPanel" + ex.Message);
            }
        }

        public void ResetCentralPRO(string iP, int port, int panel, int lazo, int elemento)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.ResetCentral(panel, lazo, elemento);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ResetPanel" + ex.Message);
            }
        }

        public void ElementStatus(string iP, int port, ushort panel)
        {
            try
            {
                Items.FirstOrDefault(x => x.IP == iP && x.Port == port)?.EstadoElementos(panel);
            }
            catch (Exception ex)
            {
                Message?.Invoke("Error FireStations.ElementStatus" + ex.Message);
            }
        }

        // Events
        private void OnElementoCentralActivado(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag)
        {
            Message?.Invoke("OnDeviceAlarm => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag);
        }

        private void OnElementoCentralPreAlarma(long Lazo, long NumElemento, EnumTipoElemento TipoElemento, long Central, DateTime Fecha, string Mensaje, string Tag)
        {
            Message?.Invoke("OnDevicePreAlarm => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag);
        }

        private void OnElementoCentralDesactivado(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag)
        {
            Message?.Invoke("OnDeviceEnabled => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag);
        }

        private void OnPuestaEnAveria(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag)
        {
            Message?.Invoke("OnDeviceFault => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag);
        }

        private void OnQuitarDeAveria(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag)
        {
            Message?.Invoke("OnDeviceEndFault => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag);
        }

        private void OnResetCentral(int Central, DateTime Fecha)
        {
            Message?.Invoke("OnResetCentralEvent => Central: " + Central.ToString() + ", Date: " + Fecha.ToString());
        }

        private void OnNuevoElementoCentral(UDTDispositivosCentral NuevoElemento)
        {
            Message?.Invoke("OnNuevoElementoCentral => NuevoElemento: " + NuevoElemento.ToString());
        }

        private void OnRespuestaConsultaLazo(int Lazo, string Sensores, string Modulos)
        {
            Message?.Invoke("OnRespuestaConsultaLazo => Lazo: " + Lazo.ToString() +
                           ", Sensores: " + Sensores.ToString() +
                           ", Modulos: " + Modulos.ToString());
        }

        private void OnInicioFalloCentral(int Central, DateTime Fecha, string Mensaje)
        {
            Message?.Invoke("OnStartFaultCentral => Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje);
        }

        private void OnFinFalloCentral(int Central, DateTime Fecha, string Mensaje)
        {
            Message?.Invoke("OnEndFaultCentral => Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje);
        }

        private void OnFinFueraServicio(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag)
        {
            Message?.Invoke("OnDeviceEndtDisabled => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag);
        }

        private void OnInicioFueraServicio(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, int Central, DateTime Fecha, string Mensaje, string Tag)
        {
            Message?.Invoke("OnDeviceDisabled => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Central: " + Central.ToString() +
                           ", Date: " + Fecha.ToString() +
                           ", Message: " + Mensaje +
                           ", Tag: " + Tag);
        }

        private void OnCambioValorAnalogico(int Lazo, int NumElemento, EnumTipoElemento TipoElemento, float Valor, int Central)
        {
            Message?.Invoke("OnChangeAnalogicValue => Central: " + Central.ToString() +
                           " / " + Lazo.ToString() + " / " + NumElemento.ToString() +
                           ", Type: " + TipoElemento.ToString() +
                           ", Valor: " + Valor.ToString() +
                           ", Central: " + Central.ToString());
        }

        private void OnMessage(string Texto)
        {
            Message?.Invoke(Texto);
        }

        private void OnStationStateChanged(object sender, EventArgs e)
        {
            IFireDS station = (IFireDS)sender;
            StationStateChanged?.Invoke(station);
        }
    }
}
