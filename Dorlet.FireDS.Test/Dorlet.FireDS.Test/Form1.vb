Imports Dorlet.FireDS.Common
Imports FSM5000FSIAPI.Version1
Imports System.Configuration
Imports System.Threading.Tasks

Public Class CentralesIncendios

    Private WithEvents _centrales As FireStations
    Private _centralSeleccionada As IFireDS
    Private TipoCentral As FireDSType
    Private mElements() As UDTDispositivosCentral
    Private mFolderPath As String
    Private mFile As String

    Public Sub New()
        Dim NumCentral As Integer = 1
        Dim Lazo As Integer = 1
        Dim Elemento As Integer = 59001

        Dim Address = Elemento.ToString().Substring(0, Elemento.ToString.Length - 3)

        Dim Channel = Elemento.ToString().Substring(Address.Length, 3)

        Dim Dispositivo = NumCentral.ToString().PadLeft(2, "0") + Lazo.ToString().PadLeft(2, "0") + Address.PadLeft(3, "0") + Channel

        CheckForIllegalCrossThreadCalls = False
        InitializeComponent()
    End Sub

    Private Sub FrmTestKilsen_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CargarValoresFormulario()
    End Sub

    Private Sub FrmTestKilsen_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        CerrarFormulario()
    End Sub

    'Eventos botones
    Private Async Sub btnConectar_Click(sender As Object, e As EventArgs) Handles btnConectar.Click
        Await Task.Run(Sub() Conectar())
    End Sub

    Private Async Sub btnConectarTodas_Click(sender As Object, e As EventArgs) Handles btnConectarTodas.Click
        Await Task.Run(Sub() ConectarTodos())
    End Sub

    Private Async Sub btnDesconectarTodas_Click(sender As Object, e As EventArgs) Handles btnDesconectarTodas.Click
        Await Task.Run(Sub() DesconectarTodos())
    End Sub

    Private Async Sub btnDesconectar_Click(sender As Object, e As EventArgs) Handles btnDesconectar.Click
        Await Task.Run(Sub() Desconectar())
    End Sub

    Private Async Sub btnEnviarHora_Click(sender As Object, e As EventArgs) Handles btnEnviarHora.Click
        Await Task.Run(Sub() EnviarHora())
    End Sub

    Private Async Sub btnSilenciarZum_Click(sender As Object, e As EventArgs) Handles btnSilenciarZum.Click
        Await Task.Run(Sub() SilenciarZumbador())
    End Sub

    Private Async Sub btnSilenciarSirenas_Click(sender As Object, e As EventArgs) Handles btnSilenciarSirenas.Click
        Await Task.Run(Sub() SilenciarSirenas())
    End Sub

    Private Async Sub btnHabilitar_Click(sender As Object, e As EventArgs) Handles btnHabilitar.Click
        Await Task.Run(Sub() Habilitar())
    End Sub

    Private Async Sub btnDeshabilitar_Click(sender As Object, e As EventArgs) Handles btnDeshabilitar.Click
        Await Task.Run(Sub() Deshabilitar())
    End Sub

    Private Async Sub btnRearmar_Click(sender As Object, e As EventArgs) Handles btnRearmar.Click
        Await Task.Run(Sub() Rearmar())
    End Sub

    Private Async Sub btnEstadosElementos_Click(sender As Object, e As EventArgs) Handles btnEstadosElementos.Click
        Await Task.Run(Sub() EstadosElementos())
    End Sub
    Private Async Sub btnActivarSalida_Click(sender As Object, e As EventArgs) Handles btnActivarSalida.Click
        Await Task.Run(Sub() ActivarSirena())
    End Sub

    Private Async Sub btnDessactivarSalida_Click(sender As Object, e As EventArgs) Handles btnDessactivarSalida.Click
        Await Task.Run(Sub() DesactivarSirena())
    End Sub
    Private Sub cmdBorrar_Click(sender As System.Object, e As System.EventArgs) Handles cmdBorrar.Click
        LstMensajes.Items.Clear()
    End Sub

    Private Sub cboType_SelectedValueChanged(sender As Object, e As EventArgs)
        'TipoCentral = Convert.ToInt32(cboType.SelectedItem.Substring(cboType.SelectedItem.IndexOf("[") + 1, cboType.SelectedItem.IndexOf("]") - cboType.SelectedItem.IndexOf("[") - 1))
    End Sub

    Private Sub btnAñadir_Click(sender As Object, e As EventArgs) Handles btnAñadir.Click
        AñadirCentralALista()
    End Sub

    Private Sub btnQuitar_Click(sender As Object, e As EventArgs) Handles btnQuitar.Click
        QuitarCentralDeLista()
    End Sub

    Private Sub LstCentrales_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCentrales.SelectedIndexChanged
        NuevaCentralSeleccionada(sender)
    End Sub

    Private Sub cboType_SelectedIndexChanged(sender As Object, e As EventArgs)
        NuevoTipoCentralSeleccioanda()
    End Sub

    Private Sub txtElementoCentral_TextChanged(sender As Object, e As EventArgs) Handles txtElementoCentral.TextChanged
        '1 01 128 001
        '0101 128 001
        If txtElementoCentral.Text.Length < 3 And txtElementoCentral.Text.Length > 0 Then
            If txtElementoCentral.Text.Length > 0 Then
                If txtElementoCentral.Text.Length = 1 And txtElemento.Text.Length = 10 Then
                    txtElemento.Text = txtElemento.Text.Remove(0, 2)
                    txtElemento.Text = txtElementoCentral.Text + txtElemento.Text
                ElseIf txtElementoCentral.Text.Length = 2 And txtElemento.Text.Length = 9 Then
                    txtElemento.Text = txtElemento.Text.Remove(0, 1)
                    txtElemento.Text = txtElementoCentral.Text + txtElemento.Text
                Else
                    If txtElementoCentral.Text.Length = 2 And txtElemento.Text.Length > 0 Then
                        txtElemento.Text = txtElemento.Text.Remove(0, 2)
                        txtElemento.Text = txtElementoCentral.Text + txtElemento.Text
                    ElseIf txtElementoCentral.Text.Length = 1 And txtElemento.Text.Length > 0 Then
                        txtElemento.Text = txtElemento.Text.Remove(0, 1)
                        txtElemento.Text = txtElementoCentral.Text + txtElemento.Text
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub txtElementoLazo_TextChanged(sender As Object, e As EventArgs) Handles txtElementoLazo.TextChanged
        If txtElementoLazo.Text.Length < 3 And txtElementoLazo.Text.Length > 0 Then
            If txtElementoLazo.Text.Length > 0 Then

                Dim valorLazo As String = txtElementoLazo.Text.PadLeft(2, "0")

                If txtElemento.Text.Length = 10 Then
                    txtElemento.Text = txtElemento.Text.Remove(2, 2)
                    txtElemento.Text = txtElemento.Text.Substring(0, 2) + valorLazo + txtElemento.Text.Substring(2, 6)
                ElseIf txtElemento.Text.Length = 9 Then
                    txtElemento.Text = txtElemento.Text.Remove(1, 2)
                    txtElemento.Text = txtElemento.Text.Substring(0, 1) + valorLazo + txtElemento.Text.Substring(1, 6)
                End If
            End If
        End If
    End Sub

    Private Sub txtElementoNumero_TextChanged(sender As Object, e As EventArgs) Handles txtElementoNumero.TextChanged
        If txtElementoNumero.Text.Length < 4 And txtElementoNumero.Text.Length > 0 Then
            If txtElementoNumero.Text.Length > 0 Then

                Dim valoNumero As String = txtElementoNumero.Text.PadLeft(3, "0")

                If txtElemento.Text.Length = 10 Then
                    txtElemento.Text = txtElemento.Text.Remove(4, 3)
                    txtElemento.Text = txtElemento.Text.Substring(0, 4) + valoNumero + txtElemento.Text.Substring(4, 3)
                ElseIf txtElemento.Text.Length = 9 Then
                    txtElemento.Text = txtElemento.Text.Remove(3, 3)
                    txtElemento.Text = txtElemento.Text.Substring(0, 3) + valoNumero + txtElemento.Text.Substring(3, 3)
                End If
            End If
        End If
    End Sub


    'Eventos DLLs
    Private Sub _Centrales_StateChanged(ByVal iFireDS As IFireDS) Handles _centrales.StationStateChanged
        Dim message As String
        message = "Central " + iFireDS.IP + ":" + iFireDS.Port.ToString() + " => ha cambiado de estado a " + iFireDS.State.ToString()
        EscribirMensaje("", message)
        PintarEstadoCentral(iFireDS.State)
    End Sub

    Private Sub _Centrales_Message(ByVal Message As String) Handles _centrales.Message
        EscribirMensaje("", Message)
    End Sub


    'Metodos Privados
    Private Sub CargarValoresFormulario()
        Try
            _centrales = New FireStations

            CargarConfiguracion()
            CargarTipoCentralCombo()
            btnDesconectar.Enabled = False
            btnDesconectarTodas.Enabled = False
            btnQuitar.Enabled = False
        Catch ex As Exception
            MsgBox("Error CargarValoresFormulario: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub CerrarFormulario()
        Try
            'Cerramos la conexion con todas las centrales conectadas
            If _centrales IsNot Nothing Then
                _centrales.Where(Function(x) x.State = FireDSState.Connect).ToList().ForEach(Sub(x) x.Disconnect())
            End If

            Dispose(True)
            GC.SuppressFinalize(Me)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub CargarConfiguracion()
        Try
            Dim myDllConfig As Configuration = ConfigurationManager.OpenExeConfiguration(Me.[GetType]().Assembly.Location)
            Dim myDllConfigAppSettings As AppSettingsSection = CType(myDllConfig.GetSection("appSettings"), AppSettingsSection)
            Dim config As Configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None)

            Dim CargarCentralesDesdeAppConfig As Boolean = config.AppSettings.Settings("ObtenerCentralesDelAppConfig").Value
            If CargarCentralesDesdeAppConfig Then

                'Bloqueamos el combo tipo de central
                'cboType.Enabled = False
                If _centrales.Count = 0 Then

                    Dim TipoCentralEnum As Integer = config.AppSettings.Settings("TipoCentral").Value
                    TipoCentral = [Enum].Parse(GetType(FireDSType), TipoCentralEnum)

                    Dim configStations = TryCast(config.GetSection("centrales"), ConfigurationStations)

                    Try
                        _centrales.Clear()
                        For Each st As Station In configStations.Stations
                            Dim _fireDS As IFireDS = FireDSProvider.CreateInstance(TipoCentral)
                            _fireDS.ConnectionType = ConnectionType.Net
                            _fireDS.IP = st.IP
                            _fireDS.Port = st.Port
                            _fireDS.User = st.User
                            _fireDS.Password = st.Password
                            _fireDS.Identificador = Convert.ToInt32(st.Central)

                            _centrales.AddStation(_fireDS)
                        Next

                        'Pintamos las centrales en la lista ordenadas por IP
                        _centrales.OrderBy(Function(x) x.IP).ToList().ForEach(Sub(x) PintarCentralEnLista(x))

                    Catch ex As Exception
                        MsgBox("Error al cargar la centra en la lista. Error: " & ex.Message.ToString)
                    End Try
                End If

                mFolderPath = config.AppSettings.Settings("FolderPath")?.Value
                mFile = config.AppSettings.Settings("File")?.Value
                Dim CargarElementosDesdeAppConfig As Boolean = config.AppSettings.Settings("ObtenerElementosDelAppConfig").Value
                If CargarElementosDesdeAppConfig Then
                    Dim configElements = TryCast(config.GetSection("elements"), ConfigurationElements)
                    If configElements IsNot Nothing Then
                        Try
                            Dim vCont As Integer = 0
                            ReDim Preserve mElements(0)
                            For Each el As Element In configElements.Elements
                                For i = Convert.ToInt32(el.NumI) To Convert.ToInt32(el.NumF)
                                    ReDim Preserve mElements(vCont)
                                    Dim vElement As UDTDispositivosCentral = New UDTDispositivosCentral()
                                    vElement.NumCentral = Convert.ToInt32(el.Central)
                                    vElement.Lazo = Convert.ToInt32(el.Lazo)
                                    vElement.NumElemento = i
                                    vElement.TipoElemento = [Enum].Parse(GetType(EnumTipoElemento), el.TipoElemento)
                                    mElements(vCont) = vElement
                                    vCont += 1
                                Next
                            Next

                        Catch ex As Exception
                            MsgBox("Error al cargar los elementos en la lista. Error: " & ex.Message.ToString)
                        End Try
                    End If
                End If
            End If

        Catch ex As Exception
            MsgBox("Error CargarConfiguracion: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub CargarTipoCentralCombo()
        Try
            Dim SupportedFireList As List(Of FireDSProvider.SupportedFireDS) = FireDSProvider.SupportedFireDSList()

            For Each fireDS As FireDSProvider.SupportedFireDS In SupportedFireList
                cboType.Items.Add(fireDS.Description & "[" & fireDS.Type & "]")
            Next

            Dim TipoCentralInicio As FireDSProvider.SupportedFireDS = SupportedFireList.FirstOrDefault(Function(x) x.Type = TipoCentral)

            cboType.SelectedItem = TipoCentralInicio.Description & "[" & TipoCentralInicio.Type & "]"
        Catch ex As Exception
            MsgBox("Error CargarTipoCentralCombo: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub AñadirCentralALista()
        Try
            Dim estadosOk As Boolean = ComprobarCamposObligatorios()
            If estadosOk Then
                Dim existeCentral As IFireDS = _centrales.FirstOrDefault(Function(x) x.IP = txtDirIp.Text And x.Port = Integer.Parse(txtPuerto.Text))
                If existeCentral Is Nothing Then
                    Dim fs As IFireDS = FireDSProvider.CreateInstance(TipoCentral)
                    fs.ConnectionType = ConnectionType.Net
                    fs.Identificador = Integer.Parse(txtCentral.Text)
                    fs.IP = txtDirIp.Text
                    fs.Port = Integer.Parse(txtPuerto.Text)
                    fs.Panel = Integer.Parse(txtCentral.Text)

                    _centrales.AddStation(fs)

                    BorrarCentralesDeLista(fs)
                    'Pintamos las centrales en la lista ordenadas por IP
                    _centrales.OrderBy(Function(x) x.IP).ToList().ForEach(Sub(x) PintarCentralEnLista(x))
                Else
                    MsgBox("Existe una central con ese id o puerto.")
                End If
            End If
        Catch ex As Exception
            MsgBox("Error AñadirCentralALista: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub QuitarCentralDeLista()
        Try
            Dim centralFiltrada As IFireDS = _centrales.FirstOrDefault(Function(x) x.IP = _centralSeleccionada.IP And x.Port = Integer.Parse(_centralSeleccionada.Port))
            If centralFiltrada IsNot Nothing Then
                BorrarCentral(centralFiltrada)
            Else
                MsgBox("Existe una central con ese id o puerto.")
            End If
        Catch ex As Exception
            MsgBox("Error QuitarCentralDeLista: " & ex.Message.ToString)
        End Try
    End Sub

    Private Function ComprobarCamposObligatorios() As Boolean
        Dim result As Boolean = True
        Try
            Dim valorNumerico As Integer

            If Not Integer.TryParse(txtCentral.Text, valorNumerico AndAlso valorNumerico < 1) Then
                MsgBox("La central debe tener un valor numerico.")
                Return False
            End If

            If txtDirIp.Text = String.Empty Then
                MsgBox("La direccion IP debe tener un valor")
                Return False
            End If

            If Not Integer.TryParse(txtPuerto.Text, valorNumerico AndAlso valorNumerico < 1) Then
                MsgBox("El puerto debe tener un valor numerico.")
                Return False
            End If

            If Not Integer.TryParse(txtCentral.Text, valorNumerico) Then
                MsgBox("El panel debe tener un valor numerico.")
                Return False
            End If
        Catch ex As Exception
            MsgBox("Error ComprobarCamposObligatorios: " & ex.Message.ToString)
        End Try

        Return result

    End Function

    Private Sub PintarCentralEnLista(central As IFireDS)
        lstCentrales.Items.AddRange(New Object() {"[" + central.Identificador.ToString() + "]" + " " + central.IP + ":" + central.Port.ToString()})
    End Sub

    Private Sub BorrarCentralesDeLista(central As IFireDS)
        lstCentrales.Items.Clear()
    End Sub

    Private Sub BorrarCentral(central As IFireDS)
        Try
            _centrales.RemoveStation(central)
            lstCentrales.Items.Remove("[" + central.Identificador.ToString() + "]" + " " + central.IP + ":" + central.Port.ToString())
            btnQuitar.Enabled = False
        Catch ex As Exception
            MsgBox("Error BorrarCentral: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub NuevaCentralSeleccionada(sender As Object)
        Try
            Dim centralSeleccionadaTexto As String = DirectCast(sender, ListBox).[Text]

            If centralSeleccionadaTexto <> String.Empty Then

                Dim separatos As Char() = {"]", ":"}

                Dim IP As String = centralSeleccionadaTexto.Split(separatos)(1).Trim()

                Dim Puerto As String = centralSeleccionadaTexto.Split(separatos)(2).Trim()

                Dim central As IFireDS = _centrales.Where(Function(x) x.IP = IP And x.Port = Integer.Parse(Puerto)).FirstOrDefault()

                If central IsNot Nothing Then

                    grBasico.Visible = True
                    grBosch.Visible = False

                    If cboType.Text.Contains("Notifier") Then
                        central.TipoCentral = FireDSType.cdNotifier328
                    ElseIf cboType.Text.Contains("KilsenIP") Then
                        central.TipoCentral = FireDSType.cdKilsenIP
                    ElseIf cboType.Text.Contains("BoschOPC") Then
                        central.TipoCentral = FireDSType.cdBoschOPC
                        grBasico.Visible = False
                        grBosch.Visible = True
                        CargarComboBosch()
                        grBoschEmulator.Visible = True

                    ElseIf cboType.Text.Contains("Siemens") Then
                        central.TipoCentral = FireDSType.cdSiemensFS720
                    ElseIf cboType.Text.Contains("DetNov") Then
                        central.TipoCentral = FireDSType.cdDetNov
                    ElseIf cboType.Text.Contains("Advantronic Master") Then
                        central.TipoCentral = FireDSType.cdAdvantronicMaster
                    ElseIf cboType.Text.Contains("Advantronic") Then
                        central.TipoCentral = FireDSType.cdAdvantronic
                    ElseIf cboType.Text.Contains("INIM Max") Then
                        central.TipoCentral = FireDSType.cdINIMMax
                    ElseIf cboType.Text.Contains("INIM Compact") Then
                        central.TipoCentral = FireDSType.cdINIMCompact
                    End If

                    _centralSeleccionada = central
                    TipoCentral = _centralSeleccionada.TipoCentral

                    CargarDatosCentralSeleccionada()
                    btnQuitar.Enabled = True

                    If central.State = FireDSState.Connect Then
                        txtDirIp.Enabled = False
                        txtPuerto.Enabled = False
                    Else
                        txtDirIp.Enabled = True
                        txtPuerto.Enabled = True
                    End If
                Else
                    MsgBox("No se ha encontrado la central con la IP: " & IP & " y el puerto: " & Puerto)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error NuevaCentralSeleccioanda: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub CargarComboBosch()

        Dim panelFondo As New Panel
        panelFondo.Size = grBoschEmulator.Size
        panelFondo.Location = grBoschEmulator.Location
        panelFondo.BackColor = Color.LightYellow

        cboState.Items.Clear()
        cboState.Items.Add("NORMAL")
        cboState.Items.Add("NORMAL_BYPASS")
        cboState.Items.Add("TROUBLE")
        cboState.Items.Add("FIRE")
        cboState.Items.Add("SMOKE")
        cboState.Items.Add("HEAT")
        cboState.Items.Add("WATCHDOGRESTART")

        cboState.SelectedIndex = 3

        cboSubTipo.Items.Clear()
        For Each valor As Byte In [Enum].GetValues(GetType(SIType))
            cboSubTipo.Items.Add([Enum].GetName(GetType(SIType), valor))
        Next

        cboSubTipo.SelectedIndex = 2

    End Sub
    Private Sub CargarDatosCentralSeleccionada()
        Try
            txtCentral.Text = _centralSeleccionada.Identificador.ToString()
            txtDirIp.Text = _centralSeleccionada.IP
            txtPuerto.Text = _centralSeleccionada.Port
            'txtCentral.Text = _centralSeleccionada.Identificador
            txtUsuario.Text = _centralSeleccionada.User
            txtPassword.Text = _centralSeleccionada.Password

            PintarEstadoCentral(_centralSeleccionada.State)
        Catch ex As Exception
            MsgBox("Error CargarDatosCentralSeleccionada: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub NuevoTipoCentralSeleccioanda()
        Try
            Dim separatos As Char() = {"[", "]"}
            Dim numeroCentral As Integer = cboType.SelectedItem.Split(separatos)(1)
            TipoCentral = [Enum].Parse(GetType(FireDSType), numeroCentral)
        Catch ex As Exception
            MsgBox("Error NuevoTipoCentralSeleccioanda: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub ConectarTodos()
        Try
            If _centrales IsNot Nothing Then
                Me.Cursor = Cursors.WaitCursor
                _centrales.ConnectAll()
            End If
        Catch ex As Exception
            MsgBox("Error ConectarTodos: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub DesconectarTodos()
        Try
            If _centrales IsNot Nothing Then
                _centrales.DisconnectAll()
            End If
        Catch ex As Exception
            MsgBox("Error DesconectarTodos: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub Conectar()
        Try
            If _centralSeleccionada Is Nothing Then
                MsgBox("Central no seleccionada correctamente")
                Return
            End If
            _centralSeleccionada.IP = txtDirIp.Text
            _centralSeleccionada.Port = Integer.Parse(txtPuerto.Text)
            _centralSeleccionada.Identificador = Integer.Parse(txtCentral.Text)

            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Me.Cursor = Cursors.WaitCursor

                    If _centralSeleccionada.TipoCentral = FireDSType.cdBoschOPC Then
                        Dim vResto As Integer = 0

                        Dim ParametrosBosch As UDTBoschConexion = New UDTBoschConexion()
                        If (_centralSeleccionada.Identificador > 0) Then
                            ParametrosBosch.NetGroup = _centralSeleccionada.Identificador / 10000
                            vResto = _centralSeleccionada.Identificador Mod 10000
                            ParametrosBosch.NetMode = vResto / 100
                            ParametrosBosch.PNA = vResto Mod 100
                            ParametrosBosch.DirIp = System.Net.IPAddress.Parse(_centralSeleccionada.IP).GetAddressBytes()
                            ParametrosBosch.Repository = ".\\respository"
                        End If

                        _centralSeleccionada.ParametrosBosch = ParametrosBosch
                        'MsgBox("Features: " + _centralSeleccionada.Features.ToString())
                    End If

                    CargarConfiguracion()
                    _centrales.ConnectStation(_centralSeleccionada.IP, _centralSeleccionada.Port, CargarElementos())
                End If
            End If
        Catch ex As Exception
            MsgBox("Error Conectar: " & ex.Message.ToString)
        End Try
    End Sub

    Private Function CargarElementos() As UDTDispositivosCentral()
        Dim InicLazo As Integer
        Dim TopeLazo As Integer
        Dim TopeElement As Integer
        Dim InicElement As Integer
        Dim vElement As UDTDispositivosCentral

        Dim vCont As Integer = 0

        If mElements.Count > 0 Then Return mElements

        Select Case _centralSeleccionada.TipoCentral
            Case FireDSType.cdAdvantronic,
                 FireDSType.cdAdvantronicMaster,
                 FireDSType.cdDetNov
                InicElement = 1
                InicLazo = 2
                TopeLazo = 2
                TopeElement = InicElement + 240
            Case FireDSType.cdINIMMax,
                 FireDSType.cdINIMCompact,
                 FireDSType.cdDetNov
                InicElement = 1
                InicLazo = 1
                TopeLazo = 6
                TopeElement = InicElement + 239
        End Select

        'Dim vElements(TopeLazo * TopeElement) As UDTDispositivosCentral
        Dim vElements() As UDTDispositivosCentral

        If _centralSeleccionada.TipoCentral <> FireDSType.cdAdvantronic And
            _centralSeleccionada.TipoCentral <> FireDSType.cdAdvantronicMaster And
            _centralSeleccionada.TipoCentral <> FireDSType.cdDetNov Then

            vCont = 0
            ReDim vElements(vCont)
            vElement = New UDTDispositivosCentral
            vElement.Central = 0
            vElement.Lazo = 0
            vElement.NumElemento = 0
            vElement.TipoElemento = EnumTipoElemento.cdDesconocido
            vElements(vCont) = vElement
        Else
            vCont = -1
        End If

        If _centralSeleccionada.TipoCentral = FireDSType.cdAdvantronic Then
            For i = TopeLazo To TopeLazo
                For j = InicElement To TopeElement
                    vCont += 1
                    ReDim Preserve vElements(vCont)

                    vElement = New UDTDispositivosCentral
                    vElement.NumCentral = 2
                    vElement.Lazo = IIf(_centralSeleccionada.TipoCentral = FireDSType.cdAdvantronicMaster, 1, 2)
                    vElement.NumElemento = j
                    If j <= 160 Then
                        If j = 3 And (_centralSeleccionada.TipoCentral = FireDSType.cdAdvantronic Or _centralSeleccionada.TipoCentral = FireDSType.cdAdvantronicMaster) Then
                            vElement.TipoElemento = EnumTipoElemento.cdPulsador
                        Else
                            vElement.TipoElemento = EnumTipoElemento.cdSensor
                        End If
                    Else
                        vElement.TipoElemento = EnumTipoElemento.cdPulsador
                    End If
                    vElements(vCont) = vElement
                Next
            Next
        End If

        If _centralSeleccionada.TipoCentral <> FireDSType.cdAdvantronic Then
            For i = InicLazo To TopeLazo
                For j = InicElement To TopeElement
                    vCont += 1
                    ReDim Preserve vElements(vCont)

                    vElement = New UDTDispositivosCentral
                    vElement.NumCentral = IIf(_centralSeleccionada.TipoCentral <> FireDSType.cdAdvantronic And _centralSeleccionada.TipoCentral <> FireDSType.cdAdvantronicMaster, 1, 2) ' +&H80
                    vElement.Lazo = i
                    vElement.NumElemento = j
                    If j <= 160 Then
                        If j = 3 And (_centralSeleccionada.TipoCentral = FireDSType.cdAdvantronic Or _centralSeleccionada.TipoCentral = FireDSType.cdAdvantronicMaster) Then
                            vElement.TipoElemento = EnumTipoElemento.cdPulsador
                        Else
                            vElement.TipoElemento = EnumTipoElemento.cdSensor
                        End If
                    Else
                        vElement.TipoElemento = EnumTipoElemento.cdPulsador
                    End If
                    vElements(vCont) = vElement
                Next
            Next
        End If

        Return vElements

        'Se prueba con pocos
        ReDim vElements(0)
        vCont = 0

        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 6
        'vElement.NumElemento = 1
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement

        'vCont += 1
        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 6
        'vElement.NumElemento = 2
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement

        'vCont += 1
        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 6
        'vElement.NumElemento = 3
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement

        'vCont += 1
        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 6
        'vElement.NumElemento = 21
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement

        'vCont += 1
        ReDim Preserve vElements(vCont)
        vElement = New UDTDispositivosCentral
        vElement.NumCentral = 2
        vElement.Lazo = 2
        vElement.NumElemento = 1
        vElement.TipoElemento = EnumTipoElemento.cdSensor
        vElements(vCont) = vElement

        vCont += 1
        ReDim Preserve vElements(vCont)
        vElement = New UDTDispositivosCentral
        vElement.NumCentral = 2
        vElement.Lazo = 2
        vElement.NumElemento = 100
        vElement.TipoElemento = EnumTipoElemento.cdSensor
        vElements(vCont) = vElement

        vCont += 1
        ReDim Preserve vElements(vCont)
        vElement = New UDTDispositivosCentral
        vElement.NumCentral = 2
        vElement.Lazo = 2
        vElement.NumElemento = 240
        vElement.TipoElemento = EnumTipoElemento.cdSensor
        vElements(vCont) = vElement

        'Se prueba con una central ADVANTRONIC
        'ReDim vElements(0)
        'vCont = 0

        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 2
        'vElement.NumElemento = 1
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement

        'vCont += 1
        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 2
        'vElement.NumElemento = 100
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement

        'vCont += 1
        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 2
        'vElement.NumElemento = 240
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement


        'vCont += 1
        'ReDim Preserve vElements(vCont)
        'vElement = New UDTDispositivosCentral
        'vElement.NumCentral = 1
        'vElement.Lazo = 2
        'vElement.NumElemento = 4
        'vElement.TipoElemento = EnumTipoElemento.cdSensor
        'vElements(vCont) = vElement

        Return vElements

    End Function
    Private Sub Desconectar()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    _centrales.DisconnectStation(_centralSeleccionada.IP, _centralSeleccionada.Port)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error Desconectar: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub EnviarHora()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    _centrales.SendTime(_centralSeleccionada.IP,
                                        _centralSeleccionada.Port,
                                        _centralSeleccionada.Panel,
                                        Convert.ToInt16(txtElementoCentral.Text)
                                        )
                End If
            End If
        Catch ex As Exception
            MsgBox("Error EnviarHora: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub SilenciarZumbador()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Select Case _centralSeleccionada.TipoCentral
                        Case FireDSType.cdBoschOPC
                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            RellenarDatosBosch(EnumTipoElemento.cdSensor, vElemento)

                            _centrales.MuteBuzzerPRO(_centralSeleccionada.IP,
                                          _centralSeleccionada.Port,
                                          vElemento,
                                          enCambioEstadoDispositivo.enActivate
                                          )

                        Case Else
                            _centrales.MuteBuzzer(_centralSeleccionada.IP,
                                          _centralSeleccionada.Port,
                                          _centralSeleccionada.Identificador,
                                          Convert.ToInt16(txtElementoCentral.Text)
                                          )
                    End Select
                End If
            End If

        Catch ex As Exception
            MsgBox("Error SilenciarZumbador: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub SilenciarSirenas()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Select Case _centralSeleccionada.TipoCentral
                        Case FireDSType.cdBoschOPC
                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            RellenarDatosBosch(EnumTipoElemento.cdSensor, vElemento)

                            _centrales.MuteSirensPRO(_centralSeleccionada.IP,
                                          _centralSeleccionada.Port,
                                          vElemento,
                                          enCambioEstadoDispositivo.enActivate
                                          )

                        Case Else
                            _centrales.MuteSirens(_centralSeleccionada.IP,
                                          _centralSeleccionada.Port,
                                          _centralSeleccionada.Identificador,
                                          Convert.ToInt16(txtElementoCentral.Text)
                                          )
                    End Select
                End If
            End If
        Catch ex As Exception
            MsgBox("Error SilenciarSirenas: " & ex.Message.ToString)
        End Try
    End Sub
    Private Sub Habilitar()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Select Case _centralSeleccionada.TipoCentral
                        Case FireDSType.cdAdvantronic,
                             FireDSType.cdAdvantronicMaster,
                             FireDSType.cdINIMMax,
                             FireDSType.cdINIMCompact,
                             FireDSType.cdDetNov

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            With vElemento
                                .NumCentral = Convert.ToInt32(txtElementoCentral.Text)
                                .Lazo = Convert.ToInt32(txtElementoLazo.Text)
                                .Elemento = Convert.ToInt32(txtElementoNumero.Text)
                                .TipoElemento = EnumTipoElemento.cdSensor
                            End With
                            _centrales.HabilitarElemento(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enEnable
                                                  )
                        Case FireDSType.cdBoschOPC

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            RellenarDatosBosch(EnumTipoElemento.cdSensor, vElemento)

                            _centrales.HabilitarElemento(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enEnable
                                                  )

                        Case Else
                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            With vElemento
                                .NumCentral = Convert.ToInt32(txtElementoCentral.Text)
                                .Lazo = Convert.ToInt32(txtElementoLazo.Text)
                                .Elemento = Convert.ToInt32(txtElementoNumero.Text)
                                .TipoElemento = EnumTipoElemento.cdSensor
                            End With
                            _centrales.HabilitarElemento(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enEnable
                                                  )
                            '_centrales.ChangeDeviceStatus(_centralSeleccionada.IP,
                            '                      _centralSeleccionada.Port,
                            '                      Convert.ToInt32(txtElemento.Text),
                            '                      enCambioEstadoDispositivo.enEnable
                            '                      )
                    End Select
                End If
            End If
        Catch ex As Exception
            MsgBox("Error Habilitar: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub Deshabilitar()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Select Case _centralSeleccionada.TipoCentral
                        Case FireDSType.cdAdvantronic,
                            FireDSType.cdAdvantronicMaster,
                            FireDSType.cdINIMMax,
                            FireDSType.cdINIMCompact,
                             FireDSType.cdDetNov

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            With vElemento
                                .NumCentral = Convert.ToInt32(txtElementoCentral.Text)
                                .Lazo = Convert.ToInt32(txtElementoLazo.Text)
                                .Elemento = Convert.ToInt32(txtElementoNumero.Text)
                                .TipoElemento = EnumTipoElemento.cdSensor
                            End With
                            _centrales.AnularElemento(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enEnable
                                                  )
                        Case FireDSType.cdBoschOPC
                            'Lazo = ngn * 1000 + nnn * 100 + subtipo
                            'Elemento = numero * 1000 + subnumero

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            RellenarDatosBosch(EnumTipoElemento.cdSensor, vElemento)

                            _centrales.AnularElemento(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enEnable
                                                  )


                        Case Else
                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            With vElemento
                                .NumCentral = Convert.ToInt32(txtElementoCentral.Text)
                                .Lazo = Convert.ToInt32(txtElementoLazo.Text)
                                .Elemento = Convert.ToInt32(txtElementoNumero.Text)
                                .TipoElemento = EnumTipoElemento.cdSensor
                            End With
                            _centrales.AnularElemento(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enEnable
                                                  )
                            '_centrales.ChangeDeviceStatus(_centralSeleccionada.IP,
                            '                      _centralSeleccionada.Port,
                            '                      Convert.ToInt32(txtElemento.Text),
                            '                      enCambioEstadoDispositivo.enDisable
                            '                      )
                    End Select
                End If
            End If
        Catch ex As Exception
            MsgBox("Error Deshabilitar: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub DesactivarSirena()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Select Case _centralSeleccionada.TipoCentral
                        Case FireDSType.cdAdvantronic,
                             FireDSType.cdAdvantronicMaster,
                             FireDSType.cdINIMMax,
                             FireDSType.cdINIMCompact,
                             FireDSType.cdDetNov

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            With vElemento
                                .NumCentral = Convert.ToInt32(txtElementoCentral.Text)
                                .Lazo = Convert.ToInt32(txtElementoLazo.Text)
                                .Elemento = Convert.ToInt32(txtElementoNumero.Text)
                                .TipoElemento = EnumTipoElemento.cdSirena
                            End With
                            _centrales.DesactivarSirena(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enDeactivate
                                                  )
                        Case FireDSType.cdBoschOPC

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            RellenarDatosBosch(EnumTipoElemento.cdSensor, vElemento)

                            _centrales.DesactivarSirena(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enActivate
                                                  )


                    End Select
                End If
            End If
        Catch ex As Exception
            MsgBox("Error DesactivarSirena: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub ActivarSirena()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Select Case _centralSeleccionada.TipoCentral
                        Case FireDSType.cdAdvantronic,
                             FireDSType.cdAdvantronicMaster,
                             FireDSType.cdINIMMax,
                             FireDSType.cdINIMCompact,
                             FireDSType.cdDetNov

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            With vElemento
                                .NumCentral = Convert.ToInt32(txtElementoCentral.Text)
                                .Lazo = Convert.ToInt32(txtElementoLazo.Text)
                                .Elemento = Convert.ToInt32(txtElementoNumero.Text)
                                .TipoElemento = EnumTipoElemento.cdSirena
                            End With
                            _centrales.ActivarSirena(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enActivate
                                                  )
                        Case FireDSType.cdBoschOPC

                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            RellenarDatosBosch(EnumTipoElemento.cdSensor, vElemento)

                            _centrales.ActivarSirena(_centralSeleccionada.IP,
                                                  _centralSeleccionada.Port,
                                                  vElemento,
                                                  enCambioEstadoDispositivo.enActivate
                                                  )


                    End Select
                End If
            End If
        Catch ex As Exception
            MsgBox("Error DesactivarSirena: " & ex.Message.ToString)
        End Try
    End Sub
    Private Sub RellenarDatosBosch(ByVal TipoElemento As EnumTipoElemento, ByRef pElemento As FireStations.Elemento)
        'Lazo = ngn * 1000 + nnn * 100 + subtipo
        'Elemento = numero * 1000 + subnumero

        With pElemento
            .NumCentral = Convert.ToInt32(txtElementoCentral.Text)
            .Lazo = Convert.ToInt32(txtNGN.Text) * 10000
            .Lazo += Convert.ToInt32(txtNNN.Text) * 100
            .Lazo += Convert.ToInt32(txtSubTipo.Text)
            .Elemento = Convert.ToInt32(txtNumero.Text) * 10000
            .Elemento += Convert.ToInt32(txtSubNumero.Text)
            .TipoElemento = TipoElemento
        End With

    End Sub
    Private Sub Rearmar()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    Select Case _centralSeleccionada.TipoCentral
                        Case FireDSType.cdBoschOPC
                            Dim vElemento As FireStations.Elemento = New FireStations.Elemento()
                            RellenarDatosBosch(EnumTipoElemento.cdCentral, vElemento)

                            '_centrales.ResetCentralPRO(_centralSeleccionada.IP,
                            '              _centralSeleccionada.Port, 0, vElemento.Lazo, vElemento.Elemento)

                            _centrales.ResetCentral(_centralSeleccionada.IP,
                                          _centralSeleccionada.Port, vElemento.Lazo, vElemento.Elemento.ToString())

                        Case Else

                            _centrales.ResetCentral(_centralSeleccionada.IP,
                                          _centralSeleccionada.Port,
                                          Convert.ToInt16(txtCentral.Text)
                                          )
                    End Select
                End If
            End If
        Catch ex As Exception
            MsgBox("Error Rearmar: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub RellenarIdentificativoDass(ByRef Identificativo As UDTIdentificativoElemento)
        On Error Resume Next

        With Identificativo
            .Lazo = (.NetworkGroup * 10000) + (.NetworkNode * 100) + .Tipo
            .NumElemento = (.Number * 10000) + .SubNumber
        End With

    End Sub
    Private Sub EstadosElementos()
        Try
            If _centrales IsNot Nothing Then
                If _centralSeleccionada IsNot Nothing Then
                    _centrales.ElementStatus(_centralSeleccionada.IP,
                                             _centralSeleccionada.Port,
                                             Convert.ToInt16(txtElementoCentral.Text)
                                             )
                End If
            End If
        Catch ex As Exception
            MsgBox("Error EstadosElementos: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub PintarEstadoCentral(estadoCentral As FireDSState)
        Try
            Select Case estadoCentral
                Case FireDSState.Connect
                    PintarCentralConectada()
                Case FireDSState.Disconnect
                    PintarCentralDesconectada()
                Case FireDSState.Error
                    PintarCentralError()
            End Select

            ComprobarSiQuedanCentralesConEstado(estadoCentral)
        Catch ex As Exception
            MsgBox("Error PintarEstadoCentral: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub PintarCentralConectada()
        Try
            Me.Cursor = Cursors.Default
            btnConectar.Enabled = False
            btnDesconectar.Enabled = True
            lblEstado.Text = "Connected"
            lblEstado.BackColor = Color.DarkGreen
        Catch ex As Exception
            MsgBox("Error PintarCentralConectada: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub PintarCentralDesconectada()
        Try
            Me.Cursor = Cursors.Default
            btnConectar.Enabled = True
            btnDesconectar.Enabled = False
            lblEstado.Text = "Disconnected"
            lblEstado.BackColor = Color.DarkRed
        Catch ex As Exception
            MsgBox("Error PintarCentralDesconectada: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub PintarCentralError()
        Try
            Me.Cursor = Cursors.Default
            lblEstado.Text = "Error"
            lblEstado.BackColor = Color.Red
        Catch ex As Exception
            MsgBox("Error PintarCentralError: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub ComprobarSiQuedanCentralesConEstado(estadoCentral As FireDSState)
        Try
            Dim numeroCentralesEnEstadoX As Integer = _centrales.Where(Function(x) x.State = estadoCentral).Count()

            Select Case estadoCentral
                Case FireDSState.Connect
                    If numeroCentralesEnEstadoX = _centrales.Count Then
                        btnConectarTodas.Enabled = False
                    End If

                    btnDesconectarTodas.Enabled = True
                Case FireDSState.Disconnect
                    If numeroCentralesEnEstadoX = _centrales.Count Then
                        btnDesconectarTodas.Enabled = False
                    End If

                    btnConectarTodas.Enabled = True
            End Select
        Catch ex As Exception
            MsgBox("Error ComprobarSiQuedanCentralesConEstado: " & ex.Message.ToString)
        End Try
    End Sub

    Private Sub EscribirMensaje(Metodo As String, Mensaje As String)
        Try
            LstMensajes.Items.Add(DateTime.Now.ToString("dd/MM/yy HH:mm:ss:") & System.DateTime.Now.Millisecond.ToString("00#") +
                                  " - " + Metodo.Trim() + " " + Mensaje.Trim())
        Catch ex As Exception

        End Try
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub cboType_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles cboType.SelectedIndexChanged
        If _centralSeleccionada IsNot Nothing Then
            grBosch.Visible = False
            grBasico.Visible = True

            If cboType.Text.Contains("Notifier") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdNotifier328
            ElseIf cboType.Text.Contains("KilsenIP") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdKilsenIP
            ElseIf cboType.Text.Contains("BoschOPC") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdBoschOPC
                grBosch.Visible = True
                grBasico.Visible = False
                CargarComboBosch()
                grBoschEmulator.Visible = True
            ElseIf cboType.Text.Contains("Siemens") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdSiemensFS720
            ElseIf cboType.Text.Contains("DetNov") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdDetNov
            ElseIf cboType.Text.Contains("Advantronic Master") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdAdvantronicMaster
            ElseIf cboType.Text.Contains("Advantronic") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdAdvantronic
            ElseIf cboType.Text.Contains("INIM Max") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdINIMMax
            ElseIf cboType.Text.Contains("INIM Compact") Then
                _centralSeleccionada.TipoCentral = FireDSType.cdINIMCompact
            End If
            TipoCentral = _centralSeleccionada.TipoCentral
        End If
    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click
        End

    End Sub

    Private Sub cmdNewEvent_Click(sender As Object, e As EventArgs) Handles cmdNewEvent.Click
        Try
            Dim FileCreate As FileCreate = New FileCreate(mFolderPath, mFile)
            If FileCreate IsNot Nothing Then
                FileCreate.WriteFile(PanelCreate.Text, NGNCreate.Text, NNNCreate.Text, cboSubTipo.Text, NumCreate.Text, SubNumCreate.Text, cboState.Text)
            End If
        Catch ex As Exception
            MsgBox("Error NewEvent: " & ex.Message.ToString)
        End Try

    End Sub

    Private Sub cboSubTipo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSubTipo.SelectedIndexChanged

    End Sub

    Private Sub cboState_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboState.SelectedIndexChanged
        Try
            Dim IsPanel As Boolean = Not String.Equals(cboState.Text, "WATCHDOGRESTART")
            NNNCreate.Enabled = IsPanel
            NGNCreate.Enabled = IsPanel
            NumCreate.Enabled = IsPanel
            SubNumCreate.Enabled = IsPanel

        Catch ex As Exception

        End Try
    End Sub


End Class
