<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CentralesIncendios
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LstMensajes = New System.Windows.Forms.ListBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.cmdBorrar = New System.Windows.Forms.Button()
        Me.grBasico = New System.Windows.Forms.GroupBox()
        Me.txtElemento = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtElementoCentral = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtElementoNumero = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtElementoLazo = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnQuitar = New System.Windows.Forms.Button()
        Me.btnAñadir = New System.Windows.Forms.Button()
        Me.txtCentral = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtDirIp = New System.Windows.Forms.TextBox()
        Me.lblDirIp = New System.Windows.Forms.Label()
        Me.txtPuerto = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnRearmar = New System.Windows.Forms.Button()
        Me.btnEnviarHora = New System.Windows.Forms.Button()
        Me.btnSilenciarZum = New System.Windows.Forms.Button()
        Me.btnEstadosElementos = New System.Windows.Forms.Button()
        Me.lstCentrales = New System.Windows.Forms.ListBox()
        Me.btnDesconectar = New System.Windows.Forms.Button()
        Me.btnConectar = New System.Windows.Forms.Button()
        Me.btnConectarTodas = New System.Windows.Forms.Button()
        Me.btnDesconectarTodas = New System.Windows.Forms.Button()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnSilenciarSirenas = New System.Windows.Forms.Button()
        Me.cboType = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.grCommands = New System.Windows.Forms.GroupBox()
        Me.btnDessactivarSalida = New System.Windows.Forms.Button()
        Me.btnActivarSalida = New System.Windows.Forms.Button()
        Me.btnHabilitar = New System.Windows.Forms.Button()
        Me.btnDeshabilitar = New System.Windows.Forms.Button()
        Me.grBosch = New System.Windows.Forms.GroupBox()
        Me.txtSubNumero = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtSubTipo = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtNNN = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtNGN = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.grBoschEmulator = New System.Windows.Forms.GroupBox()
        Me.PanelCreate = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.cboSubTipo = New System.Windows.Forms.ComboBox()
        Me.cboState = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.cmdNewEvent = New System.Windows.Forms.Button()
        Me.SubNumCreate = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.NumCreate = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.NNNCreate = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.NGNCreate = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.grBasico.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.grCommands.SuspendLayout()
        Me.grBosch.SuspendLayout()
        Me.grBoschEmulator.SuspendLayout()
        Me.SuspendLayout()
        '
        'LstMensajes
        '
        Me.LstMensajes.FormattingEnabled = True
        Me.LstMensajes.Location = New System.Drawing.Point(198, 394)
        Me.LstMensajes.Name = "LstMensajes"
        Me.LstMensajes.Size = New System.Drawing.Size(1034, 238)
        Me.LstMensajes.TabIndex = 7
        '
        'lblEstado
        '
        Me.lblEstado.BackColor = System.Drawing.Color.DarkRed
        Me.lblEstado.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEstado.ForeColor = System.Drawing.Color.White
        Me.lblEstado.Location = New System.Drawing.Point(300, 69)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(108, 17)
        Me.lblEstado.TabIndex = 8
        Me.lblEstado.Text = "Disconnected"
        Me.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cmdBorrar
        '
        Me.cmdBorrar.Location = New System.Drawing.Point(1147, 363)
        Me.cmdBorrar.Name = "cmdBorrar"
        Me.cmdBorrar.Size = New System.Drawing.Size(85, 25)
        Me.cmdBorrar.TabIndex = 9
        Me.cmdBorrar.Text = "Clear events"
        Me.cmdBorrar.UseVisualStyleBackColor = True
        '
        'grBasico
        '
        Me.grBasico.CausesValidation = False
        Me.grBasico.Controls.Add(Me.txtElemento)
        Me.grBasico.Controls.Add(Me.Label9)
        Me.grBasico.Controls.Add(Me.txtElementoCentral)
        Me.grBasico.Controls.Add(Me.Label6)
        Me.grBasico.Controls.Add(Me.txtElementoNumero)
        Me.grBasico.Controls.Add(Me.Label4)
        Me.grBasico.Controls.Add(Me.txtElementoLazo)
        Me.grBasico.Controls.Add(Me.Label3)
        Me.grBasico.Location = New System.Drawing.Point(208, 275)
        Me.grBasico.Name = "grBasico"
        Me.grBasico.Size = New System.Drawing.Size(515, 99)
        Me.grBasico.TabIndex = 22
        Me.grBasico.TabStop = False
        Me.grBasico.Text = "Element parameters"
        '
        'txtElemento
        '
        Me.txtElemento.Enabled = False
        Me.txtElemento.Location = New System.Drawing.Point(188, 61)
        Me.txtElemento.Name = "txtElemento"
        Me.txtElemento.Size = New System.Drawing.Size(69, 20)
        Me.txtElemento.TabIndex = 48
        Me.txtElemento.Text = "101001001"
        Me.txtElemento.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(138, 64)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(45, 13)
        Me.Label9.TabIndex = 47
        Me.Label9.Text = "Element"
        '
        'txtElementoCentral
        '
        Me.txtElementoCentral.Location = New System.Drawing.Point(61, 24)
        Me.txtElementoCentral.Name = "txtElementoCentral"
        Me.txtElementoCentral.Size = New System.Drawing.Size(69, 20)
        Me.txtElementoCentral.TabIndex = 46
        Me.txtElementoCentral.Text = "1"
        Me.txtElementoCentral.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 27)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(40, 13)
        Me.Label6.TabIndex = 45
        Me.Label6.Text = "Central"
        '
        'txtElementoNumero
        '
        Me.txtElementoNumero.Location = New System.Drawing.Point(61, 61)
        Me.txtElementoNumero.Name = "txtElementoNumero"
        Me.txtElementoNumero.Size = New System.Drawing.Size(69, 20)
        Me.txtElementoNumero.TabIndex = 28
        Me.txtElementoNumero.Text = "1"
        Me.txtElementoNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(11, 64)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(44, 13)
        Me.Label4.TabIndex = 27
        Me.Label4.Text = "Number"
        '
        'txtElementoLazo
        '
        Me.txtElementoLazo.Location = New System.Drawing.Point(188, 24)
        Me.txtElementoLazo.Name = "txtElementoLazo"
        Me.txtElementoLazo.Size = New System.Drawing.Size(69, 20)
        Me.txtElementoLazo.TabIndex = 26
        Me.txtElementoLazo.Text = "1"
        Me.txtElementoLazo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(152, 27)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(31, 13)
        Me.Label3.TabIndex = 25
        Me.Label3.Text = "Loop"
        '
        'btnQuitar
        '
        Me.btnQuitar.Location = New System.Drawing.Point(542, 31)
        Me.btnQuitar.Name = "btnQuitar"
        Me.btnQuitar.Size = New System.Drawing.Size(85, 25)
        Me.btnQuitar.TabIndex = 40
        Me.btnQuitar.Text = "Remove"
        Me.btnQuitar.UseVisualStyleBackColor = True
        '
        'btnAñadir
        '
        Me.btnAñadir.Location = New System.Drawing.Point(451, 31)
        Me.btnAñadir.Name = "btnAñadir"
        Me.btnAñadir.Size = New System.Drawing.Size(85, 25)
        Me.btnAñadir.TabIndex = 39
        Me.btnAñadir.Text = "Add"
        Me.btnAñadir.UseVisualStyleBackColor = True
        '
        'txtCentral
        '
        Me.txtCentral.Location = New System.Drawing.Point(339, 34)
        Me.txtCentral.Name = "txtCentral"
        Me.txtCentral.Size = New System.Drawing.Size(69, 20)
        Me.txtCentral.TabIndex = 24
        Me.txtCentral.Text = "1"
        Me.txtCentral.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(293, 37)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(40, 13)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "Central"
        '
        'txtDirIp
        '
        Me.txtDirIp.Location = New System.Drawing.Point(61, 34)
        Me.txtDirIp.Name = "txtDirIp"
        Me.txtDirIp.Size = New System.Drawing.Size(69, 20)
        Me.txtDirIp.TabIndex = 26
        Me.txtDirIp.Text = "127.0.0.1"
        Me.txtDirIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblDirIp
        '
        Me.lblDirIp.AutoSize = True
        Me.lblDirIp.Location = New System.Drawing.Point(15, 37)
        Me.lblDirIp.Name = "lblDirIp"
        Me.lblDirIp.Size = New System.Drawing.Size(17, 13)
        Me.lblDirIp.TabIndex = 25
        Me.lblDirIp.Text = "IP"
        '
        'txtPuerto
        '
        Me.txtPuerto.Location = New System.Drawing.Point(210, 34)
        Me.txtPuerto.Name = "txtPuerto"
        Me.txtPuerto.Size = New System.Drawing.Size(69, 20)
        Me.txtPuerto.TabIndex = 28
        Me.txtPuerto.Text = "3000"
        Me.txtPuerto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(142, 37)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(26, 13)
        Me.Label5.TabIndex = 27
        Me.Label5.Text = "Port"
        '
        'btnRearmar
        '
        Me.btnRearmar.Location = New System.Drawing.Point(248, 145)
        Me.btnRearmar.Name = "btnRearmar"
        Me.btnRearmar.Size = New System.Drawing.Size(85, 25)
        Me.btnRearmar.TabIndex = 29
        Me.btnRearmar.Text = "Rearm"
        Me.btnRearmar.UseVisualStyleBackColor = True
        '
        'btnEnviarHora
        '
        Me.btnEnviarHora.Location = New System.Drawing.Point(248, 114)
        Me.btnEnviarHora.Name = "btnEnviarHora"
        Me.btnEnviarHora.Size = New System.Drawing.Size(85, 25)
        Me.btnEnviarHora.TabIndex = 30
        Me.btnEnviarHora.Text = "Send DateTime"
        Me.btnEnviarHora.UseVisualStyleBackColor = True
        '
        'btnSilenciarZum
        '
        Me.btnSilenciarZum.Location = New System.Drawing.Point(339, 114)
        Me.btnSilenciarZum.Name = "btnSilenciarZum"
        Me.btnSilenciarZum.Size = New System.Drawing.Size(106, 25)
        Me.btnSilenciarZum.TabIndex = 31
        Me.btnSilenciarZum.Text = "Mute buzzer"
        Me.btnSilenciarZum.UseVisualStyleBackColor = True
        '
        'btnEstadosElementos
        '
        Me.btnEstadosElementos.Location = New System.Drawing.Point(339, 145)
        Me.btnEstadosElementos.Name = "btnEstadosElementos"
        Me.btnEstadosElementos.Size = New System.Drawing.Size(106, 25)
        Me.btnEstadosElementos.TabIndex = 34
        Me.btnEstadosElementos.Text = "Elements Sates"
        Me.btnEstadosElementos.UseVisualStyleBackColor = True
        '
        'lstCentrales
        '
        Me.lstCentrales.FormattingEnabled = True
        Me.lstCentrales.Location = New System.Drawing.Point(12, 4)
        Me.lstCentrales.Name = "lstCentrales"
        Me.lstCentrales.Size = New System.Drawing.Size(178, 628)
        Me.lstCentrales.TabIndex = 36
        '
        'btnDesconectar
        '
        Me.btnDesconectar.Location = New System.Drawing.Point(122, 114)
        Me.btnDesconectar.Name = "btnDesconectar"
        Me.btnDesconectar.Size = New System.Drawing.Size(96, 35)
        Me.btnDesconectar.TabIndex = 38
        Me.btnDesconectar.Text = "Disconnect"
        Me.btnDesconectar.UseVisualStyleBackColor = True
        '
        'btnConectar
        '
        Me.btnConectar.Location = New System.Drawing.Point(19, 114)
        Me.btnConectar.Name = "btnConectar"
        Me.btnConectar.Size = New System.Drawing.Size(97, 35)
        Me.btnConectar.TabIndex = 37
        Me.btnConectar.Text = "Connect"
        Me.btnConectar.UseVisualStyleBackColor = True
        '
        'btnConectarTodas
        '
        Me.btnConectarTodas.Location = New System.Drawing.Point(19, 163)
        Me.btnConectarTodas.Name = "btnConectarTodas"
        Me.btnConectarTodas.Size = New System.Drawing.Size(96, 35)
        Me.btnConectarTodas.TabIndex = 40
        Me.btnConectarTodas.Text = "Connect All"
        Me.btnConectarTodas.UseVisualStyleBackColor = True
        '
        'btnDesconectarTodas
        '
        Me.btnDesconectarTodas.Location = New System.Drawing.Point(122, 163)
        Me.btnDesconectarTodas.Name = "btnDesconectarTodas"
        Me.btnDesconectarTodas.Size = New System.Drawing.Size(96, 35)
        Me.btnDesconectarTodas.TabIndex = 42
        Me.btnDesconectarTodas.Text = "Disconnect All"
        Me.btnDesconectarTodas.UseVisualStyleBackColor = True
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(210, 66)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(69, 20)
        Me.txtPassword.TabIndex = 44
        Me.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(142, 69)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(53, 13)
        Me.Label7.TabIndex = 43
        Me.Label7.Text = "Password"
        '
        'txtUsuario
        '
        Me.txtUsuario.Location = New System.Drawing.Point(61, 66)
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(69, 20)
        Me.txtUsuario.TabIndex = 42
        Me.txtUsuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(15, 69)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(29, 13)
        Me.Label8.TabIndex = 41
        Me.Label8.Text = "User"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnSilenciarSirenas)
        Me.GroupBox2.Controls.Add(Me.btnQuitar)
        Me.GroupBox2.Controls.Add(Me.btnAñadir)
        Me.GroupBox2.Controls.Add(Me.lblDirIp)
        Me.GroupBox2.Controls.Add(Me.btnDesconectarTodas)
        Me.GroupBox2.Controls.Add(Me.txtPassword)
        Me.GroupBox2.Controls.Add(Me.btnConectarTodas)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.btnDesconectar)
        Me.GroupBox2.Controls.Add(Me.txtDirIp)
        Me.GroupBox2.Controls.Add(Me.btnConectar)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.btnEstadosElementos)
        Me.GroupBox2.Controls.Add(Me.btnEnviarHora)
        Me.GroupBox2.Controls.Add(Me.btnRearmar)
        Me.GroupBox2.Controls.Add(Me.txtUsuario)
        Me.GroupBox2.Controls.Add(Me.btnSilenciarZum)
        Me.GroupBox2.Controls.Add(Me.txtPuerto)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.txtCentral)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.lblEstado)
        Me.GroupBox2.Location = New System.Drawing.Point(208, 45)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(644, 212)
        Me.GroupBox2.TabIndex = 45
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Communications parameters"
        '
        'btnSilenciarSirenas
        '
        Me.btnSilenciarSirenas.Location = New System.Drawing.Point(451, 114)
        Me.btnSilenciarSirenas.Name = "btnSilenciarSirenas"
        Me.btnSilenciarSirenas.Size = New System.Drawing.Size(106, 25)
        Me.btnSilenciarSirenas.TabIndex = 45
        Me.btnSilenciarSirenas.Text = "Mute sirens"
        Me.btnSilenciarSirenas.UseVisualStyleBackColor = True
        '
        'cboType
        '
        Me.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboType.FormattingEnabled = True
        Me.cboType.Location = New System.Drawing.Point(269, 12)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(211, 21)
        Me.cboType.TabIndex = 47
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(219, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(31, 13)
        Me.Label1.TabIndex = 46
        Me.Label1.Text = "Type"
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(1089, 15)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(126, 26)
        Me.cmdClose.TabIndex = 48
        Me.cmdClose.Text = "CLOSE"
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'grCommands
        '
        Me.grCommands.Controls.Add(Me.btnDessactivarSalida)
        Me.grCommands.Controls.Add(Me.btnActivarSalida)
        Me.grCommands.Controls.Add(Me.btnHabilitar)
        Me.grCommands.Controls.Add(Me.btnDeshabilitar)
        Me.grCommands.Location = New System.Drawing.Point(729, 287)
        Me.grCommands.Name = "grCommands"
        Me.grCommands.Size = New System.Drawing.Size(224, 93)
        Me.grCommands.TabIndex = 52
        Me.grCommands.TabStop = False
        '
        'btnDessactivarSalida
        '
        Me.btnDessactivarSalida.Location = New System.Drawing.Point(129, 49)
        Me.btnDessactivarSalida.Name = "btnDessactivarSalida"
        Me.btnDessactivarSalida.Size = New System.Drawing.Size(85, 25)
        Me.btnDessactivarSalida.TabIndex = 37
        Me.btnDessactivarSalida.Text = "DesActivar Salida"
        Me.btnDessactivarSalida.UseVisualStyleBackColor = True
        '
        'btnActivarSalida
        '
        Me.btnActivarSalida.Location = New System.Drawing.Point(129, 18)
        Me.btnActivarSalida.Name = "btnActivarSalida"
        Me.btnActivarSalida.Size = New System.Drawing.Size(85, 25)
        Me.btnActivarSalida.TabIndex = 36
        Me.btnActivarSalida.Text = "Activar Salida"
        Me.btnActivarSalida.UseVisualStyleBackColor = True
        '
        'btnHabilitar
        '
        Me.btnHabilitar.Location = New System.Drawing.Point(28, 18)
        Me.btnHabilitar.Name = "btnHabilitar"
        Me.btnHabilitar.Size = New System.Drawing.Size(85, 25)
        Me.btnHabilitar.TabIndex = 35
        Me.btnHabilitar.Text = "Enable"
        Me.btnHabilitar.UseVisualStyleBackColor = True
        '
        'btnDeshabilitar
        '
        Me.btnDeshabilitar.Location = New System.Drawing.Point(28, 49)
        Me.btnDeshabilitar.Name = "btnDeshabilitar"
        Me.btnDeshabilitar.Size = New System.Drawing.Size(85, 25)
        Me.btnDeshabilitar.TabIndex = 34
        Me.btnDeshabilitar.Text = "Disable"
        Me.btnDeshabilitar.UseVisualStyleBackColor = True
        '
        'grBosch
        '
        Me.grBosch.Controls.Add(Me.txtSubNumero)
        Me.grBosch.Controls.Add(Me.Label14)
        Me.grBosch.Controls.Add(Me.txtNumero)
        Me.grBosch.Controls.Add(Me.Label13)
        Me.grBosch.Controls.Add(Me.txtSubTipo)
        Me.grBosch.Controls.Add(Me.Label12)
        Me.grBosch.Controls.Add(Me.txtNNN)
        Me.grBosch.Controls.Add(Me.Label11)
        Me.grBosch.Controls.Add(Me.txtNGN)
        Me.grBosch.Controls.Add(Me.Label10)
        Me.grBosch.Location = New System.Drawing.Point(208, 281)
        Me.grBosch.Name = "grBosch"
        Me.grBosch.Size = New System.Drawing.Size(515, 93)
        Me.grBosch.TabIndex = 53
        Me.grBosch.TabStop = False
        Me.grBosch.Text = "Elementos Bosch"
        Me.grBosch.Visible = False
        '
        'txtSubNumero
        '
        Me.txtSubNumero.Location = New System.Drawing.Point(392, 27)
        Me.txtSubNumero.Name = "txtSubNumero"
        Me.txtSubNumero.Size = New System.Drawing.Size(69, 20)
        Me.txtSubNumero.TabIndex = 56
        Me.txtSubNumero.Text = "5"
        Me.txtSubNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(323, 30)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(63, 13)
        Me.Label14.TabIndex = 55
        Me.Label14.Text = "SubNumero"
        '
        'txtNumero
        '
        Me.txtNumero.Location = New System.Drawing.Point(221, 61)
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(69, 20)
        Me.txtNumero.TabIndex = 54
        Me.txtNumero.Text = "55"
        Me.txtNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(172, 64)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(44, 13)
        Me.Label13.TabIndex = 53
        Me.Label13.Text = "Número"
        '
        'txtSubTipo
        '
        Me.txtSubTipo.Location = New System.Drawing.Point(221, 27)
        Me.txtSubTipo.Name = "txtSubTipo"
        Me.txtSubTipo.Size = New System.Drawing.Size(69, 20)
        Me.txtSubTipo.TabIndex = 52
        Me.txtSubTipo.Text = "0"
        Me.txtSubTipo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(172, 30)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(43, 13)
        Me.Label12.TabIndex = 51
        Me.Label12.Text = "Subtipo"
        '
        'txtNNN
        '
        Me.txtNNN.Location = New System.Drawing.Point(62, 61)
        Me.txtNNN.Name = "txtNNN"
        Me.txtNNN.Size = New System.Drawing.Size(69, 20)
        Me.txtNNN.TabIndex = 50
        Me.txtNNN.Text = "1"
        Me.txtNNN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(16, 64)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(31, 13)
        Me.Label11.TabIndex = 49
        Me.Label11.Text = "NGN"
        '
        'txtNGN
        '
        Me.txtNGN.Location = New System.Drawing.Point(62, 27)
        Me.txtNGN.Name = "txtNGN"
        Me.txtNGN.Size = New System.Drawing.Size(69, 20)
        Me.txtNGN.TabIndex = 48
        Me.txtNGN.Text = "3"
        Me.txtNGN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(16, 30)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(31, 13)
        Me.Label10.TabIndex = 47
        Me.Label10.Text = "NGN"
        '
        'grBoschEmulator
        '
        Me.grBoschEmulator.BackColor = System.Drawing.SystemColors.Info
        Me.grBoschEmulator.Controls.Add(Me.PanelCreate)
        Me.grBoschEmulator.Controls.Add(Me.Label21)
        Me.grBoschEmulator.Controls.Add(Me.cboSubTipo)
        Me.grBoschEmulator.Controls.Add(Me.cboState)
        Me.grBoschEmulator.Controls.Add(Me.Label20)
        Me.grBoschEmulator.Controls.Add(Me.cmdNewEvent)
        Me.grBoschEmulator.Controls.Add(Me.SubNumCreate)
        Me.grBoschEmulator.Controls.Add(Me.Label15)
        Me.grBoschEmulator.Controls.Add(Me.NumCreate)
        Me.grBoschEmulator.Controls.Add(Me.Label16)
        Me.grBoschEmulator.Controls.Add(Me.Label17)
        Me.grBoschEmulator.Controls.Add(Me.NNNCreate)
        Me.grBoschEmulator.Controls.Add(Me.Label18)
        Me.grBoschEmulator.Controls.Add(Me.NGNCreate)
        Me.grBoschEmulator.Controls.Add(Me.Label19)
        Me.grBoschEmulator.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grBoschEmulator.ForeColor = System.Drawing.Color.Black
        Me.grBoschEmulator.Location = New System.Drawing.Point(858, 47)
        Me.grBoschEmulator.Name = "grBoschEmulator"
        Me.grBoschEmulator.Size = New System.Drawing.Size(382, 210)
        Me.grBoschEmulator.TabIndex = 54
        Me.grBoschEmulator.TabStop = False
        Me.grBoschEmulator.Text = "Bosch EMULATOR"
        Me.grBoschEmulator.Visible = False
        '
        'PanelCreate
        '
        Me.PanelCreate.Location = New System.Drawing.Point(77, 32)
        Me.PanelCreate.Name = "PanelCreate"
        Me.PanelCreate.Size = New System.Drawing.Size(69, 22)
        Me.PanelCreate.TabIndex = 60
        Me.PanelCreate.Text = "30108"
        Me.PanelCreate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(5, 33)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(47, 16)
        Me.Label21.TabIndex = 59
        Me.Label21.Text = "Panel"
        '
        'cboSubTipo
        '
        Me.cboSubTipo.FormattingEnabled = True
        Me.cboSubTipo.Location = New System.Drawing.Point(218, 27)
        Me.cboSubTipo.Name = "cboSubTipo"
        Me.cboSubTipo.Size = New System.Drawing.Size(156, 24)
        Me.cboSubTipo.TabIndex = 52
        '
        'cboState
        '
        Me.cboState.FormattingEnabled = True
        Me.cboState.Location = New System.Drawing.Point(218, 66)
        Me.cboState.Name = "cboState"
        Me.cboState.Size = New System.Drawing.Size(156, 24)
        Me.cboState.TabIndex = 53
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(152, 67)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(43, 16)
        Me.Label20.TabIndex = 58
        Me.Label20.Text = "State"
        '
        'cmdNewEvent
        '
        Me.cmdNewEvent.Location = New System.Drawing.Point(200, 112)
        Me.cmdNewEvent.Name = "cmdNewEvent"
        Me.cmdNewEvent.Size = New System.Drawing.Size(120, 25)
        Me.cmdNewEvent.TabIndex = 54
        Me.cmdNewEvent.Text = "New Event"
        Me.cmdNewEvent.UseVisualStyleBackColor = True
        '
        'SubNumCreate
        '
        Me.SubNumCreate.Location = New System.Drawing.Point(77, 157)
        Me.SubNumCreate.Name = "SubNumCreate"
        Me.SubNumCreate.Size = New System.Drawing.Size(69, 22)
        Me.SubNumCreate.TabIndex = 51
        Me.SubNumCreate.Text = "5"
        Me.SubNumCreate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(5, 163)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(74, 16)
        Me.Label15.TabIndex = 55
        Me.Label15.Text = "SubNumb"
        '
        'NumCreate
        '
        Me.NumCreate.Location = New System.Drawing.Point(77, 128)
        Me.NumCreate.Name = "NumCreate"
        Me.NumCreate.Size = New System.Drawing.Size(69, 22)
        Me.NumCreate.TabIndex = 50
        Me.NumCreate.Text = "55"
        Me.NumCreate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(5, 133)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(61, 16)
        Me.Label16.TabIndex = 53
        Me.Label16.Text = "Number"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(151, 30)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(64, 16)
        Me.Label17.TabIndex = 51
        Me.Label17.Text = "Subtype"
        '
        'NNNCreate
        '
        Me.NNNCreate.Location = New System.Drawing.Point(77, 97)
        Me.NNNCreate.Name = "NNNCreate"
        Me.NNNCreate.Size = New System.Drawing.Size(69, 22)
        Me.NNNCreate.TabIndex = 49
        Me.NNNCreate.Text = "1"
        Me.NNNCreate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(5, 103)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(40, 16)
        Me.Label18.TabIndex = 49
        Me.Label18.Text = "NGN"
        '
        'NGNCreate
        '
        Me.NGNCreate.Location = New System.Drawing.Point(77, 68)
        Me.NGNCreate.Name = "NGNCreate"
        Me.NGNCreate.Size = New System.Drawing.Size(69, 22)
        Me.NGNCreate.TabIndex = 48
        Me.NGNCreate.Text = "3"
        Me.NGNCreate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(5, 69)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(40, 16)
        Me.Label19.TabIndex = 47
        Me.Label19.Text = "NGN"
        '
        'CentralesIncendios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1244, 638)
        Me.Controls.Add(Me.grBoschEmulator)
        Me.Controls.Add(Me.grCommands)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cboType)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.lstCentrales)
        Me.Controls.Add(Me.cmdBorrar)
        Me.Controls.Add(Me.LstMensajes)
        Me.Controls.Add(Me.grBosch)
        Me.Controls.Add(Me.grBasico)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CentralesIncendios"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Fire Stations"
        Me.grBasico.ResumeLayout(False)
        Me.grBasico.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.grCommands.ResumeLayout(False)
        Me.grBosch.ResumeLayout(False)
        Me.grBosch.PerformLayout()
        Me.grBoschEmulator.ResumeLayout(False)
        Me.grBoschEmulator.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LstMensajes As System.Windows.Forms.ListBox
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents cmdBorrar As System.Windows.Forms.Button
    Friend WithEvents grBasico As GroupBox
    Friend WithEvents txtElementoNumero As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtElementoLazo As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCentral As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtDirIp As TextBox
    Friend WithEvents lblDirIp As Label
    Friend WithEvents txtPuerto As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnRearmar As Button
    Friend WithEvents btnEnviarHora As Button
    Friend WithEvents btnSilenciarZum As Button
    Friend WithEvents btnEstadosElementos As Button
    Friend WithEvents lstCentrales As ListBox
    Friend WithEvents btnDesconectar As Button
    Friend WithEvents btnConectar As Button
    Friend WithEvents btnAñadir As Button
    Friend WithEvents btnConectarTodas As Button
    Friend WithEvents btnDesconectarTodas As Button
    Friend WithEvents btnQuitar As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtElementoCentral As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cboType As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtElemento As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents btnSilenciarSirenas As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents grCommands As GroupBox
    Friend WithEvents btnHabilitar As Button
    Friend WithEvents btnDeshabilitar As Button
    Friend WithEvents grBosch As GroupBox
    Friend WithEvents txtSubNumero As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtNumero As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtSubTipo As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtNNN As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtNGN As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents grBoschEmulator As GroupBox
    Friend WithEvents SubNumCreate As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents NumCreate As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents NNNCreate As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents NGNCreate As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents cmdNewEvent As Button
    Friend WithEvents cboState As ComboBox
    Friend WithEvents Label20 As Label
    Friend WithEvents cboSubTipo As ComboBox
    Friend WithEvents PanelCreate As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents btnActivarSalida As Button
    Friend WithEvents btnDessactivarSalida As Button
End Class
