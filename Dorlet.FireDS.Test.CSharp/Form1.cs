using System;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dorlet.FireDS.Common;
using FSM5000FSIAPI.Version1;

namespace Dorlet.FireDS.Test
{
    public partial class CentralesIncendios : Form
    {
        private FireStations _centrales;
        private IFireDS _centralSeleccionada;
        private FireDSType TipoCentral;
        private UDTDispositivosCentral[] mElements;
        private string mFolderPath;
        private string mFile;

        public CentralesIncendios()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        private void FrmTestKilsen_Load(object sender, EventArgs e)
        {
            CargarValoresFormulario();
        }

        private void FrmTestKilsen_Disposed(object sender, EventArgs e)
        {
            CerrarFormulario();
        }

        // Event handlers for buttons
        private async void btnConectar_Click(object sender, EventArgs e)
        {
            await Task.Run(() => Conectar());
        }

        private async void btnDesconectar_Click(object sender, EventArgs e)
        {
            await Task.Run(() => Desconectar());
        }

        private async void btnConectarTodas_Click(object sender, EventArgs e)
        {
            await Task.Run(() => ConectarTodos());
        }

        private async void btnDesconectarTodas_Click(object sender, EventArgs e)
        {
            await Task.Run(() => DesconectarTodos());
        }

        private async void btnEnviarHora_Click(object sender, EventArgs e)
        {
            await Task.Run(() => EnviarHora());
        }

        private async void btnSilenciarZum_Click(object sender, EventArgs e)
        {
            await Task.Run(() => SilenciarZumbador());
        }

        private async void btnSilenciarSirenas_Click(object sender, EventArgs e)
        {
            await Task.Run(() => SilenciarSirenas());
        }

        private async void btnHabilitar_Click(object sender, EventArgs e)
        {
            await Task.Run(() => Habilitar());
        }

        private async void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            await Task.Run(() => Deshabilitar());
        }

        private async void btnRearmar_Click(object sender, EventArgs e)
        {
            await Task.Run(() => Rearmar());
        }

        private async void btnEstadosElementos_Click(object sender, EventArgs e)
        {
            await Task.Run(() => EstadosElementos());
        }

        private async void btnActivarSalida_Click(object sender, EventArgs e)
        {
            await Task.Run(() => ActivarSirena());
        }

        private async void btnDessactivarSalida_Click(object sender, EventArgs e)
        {
            await Task.Run(() => DesactivarSirena());
        }

        private void cmdBorrar_Click(object sender, EventArgs e)
        {
            LstMensajes.Items.Clear();
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            AñadirCentralALista();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            QuitarCentralDeLista();
        }

        private void LstCentrales_SelectedIndexChanged(object sender, EventArgs e)
        {
            NuevaCentralSeleccionada(sender);
        }

        private void cboType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            NuevoTipoCentralSeleccioanda();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cmdNewEvent_Click(object sender, EventArgs e)
        {
            try
            {
                FileCreate fileCreate = new FileCreate(mFolderPath, mFile);
                if (fileCreate != null)
                {
                    fileCreate.WriteFile(PanelCreate.Text, NGNCreate.Text, NNNCreate.Text,
                        cboSubTipo.Text, NumCreate.Text, SubNumCreate.Text, cboState.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error NewEvent: " + ex.Message);
            }
        }

        // DLL Events
        private void _Centrales_StateChanged(IFireDS iFireDS)
        {
            string message = "Central " + iFireDS.IP + ":" + iFireDS.Port.ToString() +
                           " => ha cambiado de estado a " + iFireDS.State.ToString();
            EscribirMensaje("", message);
            PintarEstadoCentral(iFireDS.State);
        }

        private void _Centrales_Message(string Message)
        {
            EscribirMensaje("", Message);
        }

        // Private Methods
        private void CargarValoresFormulario()
        {
            try
            {
                _centrales = new FireStations();
                _centrales.StationStateChanged += _Centrales_StateChanged;
                _centrales.Message += _Centrales_Message;

                CargarConfiguracion();
                CargarTipoCentralCombo();
                btnDesconectar.Enabled = false;
                btnDesconectarTodas.Enabled = false;
                btnQuitar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error CargarValoresFormulario: " + ex.Message);
            }
        }

        private void CerrarFormulario()
        {
            try
            {
                if (_centrales != null)
                {
                    foreach (var central in _centrales.Where(x => x.State == FireDSState.Connect))
                    {
                        central.Disconnect();
                    }
                }
                Dispose(true);
                GC.SuppressFinalize(this);
            }
            catch (Exception) { }
        }

        private void CargarConfiguracion()
        {
            try
            {
                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                bool CargarCentralesDesdeAppConfig = bool.Parse(config.AppSettings.Settings["ObtenerCentralesDelAppConfig"].Value);

                if (CargarCentralesDesdeAppConfig && _centrales.Count == 0)
                {
                    int TipoCentralEnum = int.Parse(config.AppSettings.Settings["TipoCentral"].Value);
                    TipoCentral = (FireDSType)Enum.Parse(typeof(FireDSType), TipoCentralEnum.ToString());

                    ConfigurationStations configStations = config.GetSection("centrales") as ConfigurationStations;
                    if (configStations != null)
                    {
                        _centrales.Clear();
                        foreach (Station st in configStations.Stations)
                        {
                            IFireDS _fireDS = FireDSProvider.CreateInstance(TipoCentral);
                            _fireDS.ConnectionType = ConnectionType.Net;
                            _fireDS.IP = st.IP;
                            _fireDS.Port = int.Parse(st.Port);
                            _fireDS.User = st.User;
                            _fireDS.Password = st.Password;
                            _fireDS.Identificador = Convert.ToInt32(st.Central);
                            _centrales.AddStation(_fireDS);
                        }

                        foreach (var central in _centrales.OrderBy(x => x.IP))
                        {
                            PintarCentralEnLista(central);
                        }
                    }

                    mFolderPath = config.AppSettings.Settings["FolderPath"]?.Value;
                    mFile = config.AppSettings.Settings["File"]?.Value;

                    bool CargarElementosDesdeAppConfig = bool.Parse(config.AppSettings.Settings["ObtenerElementosDelAppConfig"].Value);
                    if (CargarElementosDesdeAppConfig)
                    {
                        ConfigurationElements configElements = config.GetSection("elements") as ConfigurationElements;
                        if (configElements != null)
                        {
                            int vCont = 0;
                            mElements = new UDTDispositivosCentral[1];

                            foreach (Element el in configElements.Elements)
                            {
                                for (int i = Convert.ToInt32(el.NumI); i <= Convert.ToInt32(el.NumF); i++)
                                {
                                    Array.Resize(ref mElements, vCont + 1);
                                    UDTDispositivosCentral vElement = new UDTDispositivosCentral();
                                    vElement.NumCentral = Convert.ToInt32(el.Central);
                                    vElement.Lazo = Convert.ToInt32(el.Lazo);
                                    vElement.NumElemento = i;
                                    vElement.TipoElemento = (EnumTipoElemento)Enum.Parse(typeof(EnumTipoElemento), el.TipoElemento);
                                    mElements[vCont] = vElement;
                                    vCont++;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error CargarConfiguracion: " + ex.Message);
            }
        }

        private void CargarTipoCentralCombo()
        {
            try
            {
                var SupportedFireList = FireDSProvider.SupportedFireDSList();
                foreach (var fireDS in SupportedFireList)
                {
                    cboType.Items.Add(fireDS.Description + "[" + fireDS.Type + "]");
                }

                var TipoCentralInicio = SupportedFireList.FirstOrDefault(x => x.Type == TipoCentral);
                if (TipoCentralInicio.Description != null)
                {
                    cboType.SelectedItem = TipoCentralInicio.Description + "[" + TipoCentralInicio.Type + "]";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error CargarTipoCentralCombo: " + ex.Message);
            }
        }

        private void AñadirCentralALista()
        {
            try
            {
                bool estadosOk = ComprobarCamposObligatorios();
                if (estadosOk)
                {
                    var existeCentral = _centrales.FirstOrDefault(x => x.IP == txtDirIp.Text && x.Port == int.Parse(txtPuerto.Text));
                    if (existeCentral == null)
                    {
                        IFireDS fs = FireDSProvider.CreateInstance(TipoCentral);
                        fs.ConnectionType = ConnectionType.Net;
                        fs.Identificador = int.Parse(txtCentral.Text);
                        fs.IP = txtDirIp.Text;
                        fs.Port = int.Parse(txtPuerto.Text);
                        fs.Panel = int.Parse(txtCentral.Text);

                        _centrales.AddStation(fs);
                        BorrarCentralesDeLista(fs);

                        foreach (var central in _centrales.OrderBy(x => x.IP))
                        {
                            PintarCentralEnLista(central);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Existe una central con ese id o puerto.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error AñadirCentralALista: " + ex.Message);
            }
        }

        private void QuitarCentralDeLista()
        {
            try
            {
                var centralFiltrada = _centrales.FirstOrDefault(x => x.IP == _centralSeleccionada.IP && x.Port == _centralSeleccionada.Port);
                if (centralFiltrada != null)
                {
                    BorrarCentral(centralFiltrada);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error QuitarCentralDeLista: " + ex.Message);
            }
        }

        private bool ComprobarCamposObligatorios()
        {
            int valorNumerico;

            if (!int.TryParse(txtCentral.Text, out valorNumerico) || valorNumerico < 1)
            {
                MessageBox.Show("La central debe tener un valor numerico.");
                return false;
            }

            if (txtDirIp.Text == string.Empty)
            {
                MessageBox.Show("La direccion IP debe tener un valor");
                return false;
            }

            if (!int.TryParse(txtPuerto.Text, out valorNumerico) || valorNumerico < 1)
            {
                MessageBox.Show("El puerto debe tener un valor numerico.");
                return false;
            }

            return true;
        }

        private void PintarCentralEnLista(IFireDS central)
        {
            lstCentrales.Items.Add("[" + central.Identificador.ToString() + "] " + central.IP + ":" + central.Port.ToString());
        }

        private void BorrarCentralesDeLista(IFireDS central)
        {
            lstCentrales.Items.Clear();
        }

        private void BorrarCentral(IFireDS central)
        {
            try
            {
                _centrales.RemoveStation(central);
                lstCentrales.Items.Remove("[" + central.Identificador.ToString() + "] " + central.IP + ":" + central.Port.ToString());
                btnQuitar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error BorrarCentral: " + ex.Message);
            }
        }

        private void NuevaCentralSeleccionada(object sender)
        {
            try
            {
                string centralSeleccionadaTexto = ((ListBox)sender).Text;
                if (centralSeleccionadaTexto != string.Empty)
                {
                    char[] separators = { ']', ':' };
                    string IP = centralSeleccionadaTexto.Split(separators)[1].Trim();
                    string Puerto = centralSeleccionadaTexto.Split(separators)[2].Trim();

                    var central = _centrales.FirstOrDefault(x => x.IP == IP && x.Port == int.Parse(Puerto));
                    if (central != null)
                    {
                        _centralSeleccionada = central;
                        TipoCentral = _centralSeleccionada.TipoCentral;
                        CargarDatosCentralSeleccionada();
                        btnQuitar.Enabled = true;

                        if (central.State == FireDSState.Connect)
                        {
                            txtDirIp.Enabled = false;
                            txtPuerto.Enabled = false;
                        }
                        else
                        {
                            txtDirIp.Enabled = true;
                            txtPuerto.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error NuevaCentralSeleccioanda: " + ex.Message);
            }
        }

        private void CargarDatosCentralSeleccionada()
        {
            try
            {
                txtCentral.Text = _centralSeleccionada.Identificador.ToString();
                txtDirIp.Text = _centralSeleccionada.IP;
                txtPuerto.Text = _centralSeleccionada.Port.ToString();
                txtUsuario.Text = _centralSeleccionada.User;
                txtPassword.Text = _centralSeleccionada.Password;
                PintarEstadoCentral(_centralSeleccionada.State);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error CargarDatosCentralSeleccionada: " + ex.Message);
            }
        }

        private void NuevoTipoCentralSeleccioanda()
        {
            try
            {
                if (cboType.SelectedItem != null)
                {
                    char[] separators = { '[', ']' };
                    string numeroCentral = cboType.SelectedItem.ToString().Split(separators)[1];
                    TipoCentral = (FireDSType)Enum.Parse(typeof(FireDSType), numeroCentral);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error NuevoTipoCentralSeleccioanda: " + ex.Message);
            }
        }

        // Command methods
        private void ConectarTodos()
        {
            try
            {
                if (_centrales != null)
                {
                    Cursor = Cursors.WaitCursor;
                    _centrales.ConnectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ConectarTodos: " + ex.Message);
            }
        }

        private void DesconectarTodos()
        {
            try
            {
                if (_centrales != null)
                {
                    _centrales.DisconnectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error DesconectarTodos: " + ex.Message);
            }
        }

        private void Conectar()
        {
            try
            {
                if (_centralSeleccionada == null)
                {
                    MessageBox.Show("Central no seleccionada correctamente");
                    return;
                }

                _centralSeleccionada.IP = txtDirIp.Text;
                _centralSeleccionada.Port = int.Parse(txtPuerto.Text);
                _centralSeleccionada.Identificador = int.Parse(txtCentral.Text);

                if (_centrales != null && _centralSeleccionada != null)
                {
                    Cursor = Cursors.WaitCursor;
                    CargarConfiguracion();
                    _centrales.ConnectStation(_centralSeleccionada.IP, _centralSeleccionada.Port, CargarElementos());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Conectar: " + ex.Message);
            }
        }

        private UDTDispositivosCentral[] CargarElementos()
        {
            if (mElements != null && mElements.Length > 0)
                return mElements;

            return new UDTDispositivosCentral[0];
        }

        private void Desconectar()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    _centrales.DisconnectStation(_centralSeleccionada.IP, _centralSeleccionada.Port);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Desconectar: " + ex.Message);
            }
        }

        private void EnviarHora()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    _centrales.SendTime(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        _centralSeleccionada.Panel, Convert.ToInt16(txtElementoCentral.Text));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error EnviarHora: " + ex.Message);
            }
        }

        private void SilenciarZumbador()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    _centrales.MuteBuzzer(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        _centralSeleccionada.Identificador, Convert.ToInt16(txtElementoCentral.Text));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error SilenciarZumbador: " + ex.Message);
            }
        }

        private void SilenciarSirenas()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    _centrales.MuteSirens(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        _centralSeleccionada.Identificador, Convert.ToInt16(txtElementoCentral.Text));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error SilenciarSirenas: " + ex.Message);
            }
        }

        private void Habilitar()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    FireStations.Elemento vElemento = new FireStations.Elemento();
                    vElemento.NumCentral = Convert.ToInt32(txtElementoCentral.Text);
                    vElemento.Lazo = Convert.ToInt32(txtElementoLazo.Text);
                    vElemento.Elemento = Convert.ToInt32(txtElementoNumero.Text);
                    vElemento.TipoElemento = EnumTipoElemento.cdSensor;

                    _centrales.HabilitarElemento(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        vElemento, enCambioEstadoDispositivo.enEnable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Habilitar: " + ex.Message);
            }
        }

        private void Deshabilitar()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    FireStations.Elemento vElemento = new FireStations.Elemento();
                    vElemento.NumCentral = Convert.ToInt32(txtElementoCentral.Text);
                    vElemento.Lazo = Convert.ToInt32(txtElementoLazo.Text);
                    vElemento.Elemento = Convert.ToInt32(txtElementoNumero.Text);
                    vElemento.TipoElemento = EnumTipoElemento.cdSensor;

                    _centrales.AnularElemento(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        vElemento, enCambioEstadoDispositivo.enEnable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Deshabilitar: " + ex.Message);
            }
        }

        private void ActivarSirena()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    FireStations.Elemento vElemento = new FireStations.Elemento();
                    vElemento.NumCentral = Convert.ToInt32(txtElementoCentral.Text);
                    vElemento.Lazo = Convert.ToInt32(txtElementoLazo.Text);
                    vElemento.Elemento = Convert.ToInt32(txtElementoNumero.Text);
                    vElemento.TipoElemento = EnumTipoElemento.cdSirena;

                    _centrales.ActivarSirena(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        vElemento, enCambioEstadoDispositivo.enActivate);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ActivarSirena: " + ex.Message);
            }
        }

        private void DesactivarSirena()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    FireStations.Elemento vElemento = new FireStations.Elemento();
                    vElemento.NumCentral = Convert.ToInt32(txtElementoCentral.Text);
                    vElemento.Lazo = Convert.ToInt32(txtElementoLazo.Text);
                    vElemento.Elemento = Convert.ToInt32(txtElementoNumero.Text);
                    vElemento.TipoElemento = EnumTipoElemento.cdSirena;

                    _centrales.DesactivarSirena(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        vElemento, enCambioEstadoDispositivo.enDeactivate);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error DesactivarSirena: " + ex.Message);
            }
        }

        private void Rearmar()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    _centrales.ResetCentral(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        Convert.ToInt16(txtCentral.Text));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Rearmar: " + ex.Message);
            }
        }

        private void EstadosElementos()
        {
            try
            {
                if (_centrales != null && _centralSeleccionada != null)
                {
                    _centrales.ElementStatus(_centralSeleccionada.IP, _centralSeleccionada.Port,
                        Convert.ToUInt16(txtElementoCentral.Text));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error EstadosElementos: " + ex.Message);
            }
        }

        private void PintarEstadoCentral(FireDSState estadoCentral)
        {
            try
            {
                switch (estadoCentral)
                {
                    case FireDSState.Connect:
                        PintarCentralConectada();
                        break;
                    case FireDSState.Disconnect:
                        PintarCentralDesconectada();
                        break;
                    case FireDSState.Error:
                        PintarCentralError();
                        break;
                }
                ComprobarSiQuedanCentralesConEstado(estadoCentral);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error PintarEstadoCentral: " + ex.Message);
            }
        }

        private void PintarCentralConectada()
        {
            try
            {
                Cursor = Cursors.Default;
                btnConectar.Enabled = false;
                btnDesconectar.Enabled = true;
                lblEstado.Text = "Connected";
                lblEstado.BackColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error PintarCentralConectada: " + ex.Message);
            }
        }

        private void PintarCentralDesconectada()
        {
            try
            {
                Cursor = Cursors.Default;
                btnConectar.Enabled = true;
                btnDesconectar.Enabled = false;
                lblEstado.Text = "Disconnected";
                lblEstado.BackColor = System.Drawing.Color.DarkRed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error PintarCentralDesconectada: " + ex.Message);
            }
        }

        private void PintarCentralError()
        {
            try
            {
                Cursor = Cursors.Default;
                lblEstado.Text = "Error";
                lblEstado.BackColor = System.Drawing.Color.Red;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error PintarCentralError: " + ex.Message);
            }
        }

        private void ComprobarSiQuedanCentralesConEstado(FireDSState estadoCentral)
        {
            try
            {
                int numeroCentralesEnEstadoX = _centrales.Where(x => x.State == estadoCentral).Count();

                switch (estadoCentral)
                {
                    case FireDSState.Connect:
                        if (numeroCentralesEnEstadoX == _centrales.Count)
                        {
                            btnConectarTodas.Enabled = false;
                        }
                        btnDesconectarTodas.Enabled = true;
                        break;
                    case FireDSState.Disconnect:
                        if (numeroCentralesEnEstadoX == _centrales.Count)
                        {
                            btnDesconectarTodas.Enabled = false;
                        }
                        btnConectarTodas.Enabled = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error ComprobarSiQuedanCentralesConEstado: " + ex.Message);
            }
        }

        private void EscribirMensaje(string Metodo, string Mensaje)
        {
            try
            {
                LstMensajes.Items.Add(DateTime.Now.ToString("dd/MM/yy HH:mm:ss:") + DateTime.Now.Millisecond.ToString("00#") +
                    " - " + Metodo.Trim() + " " + Mensaje.Trim());
            }
            catch (Exception) { }
        }

        protected override void Finalize()
        {
        }
    }
}
