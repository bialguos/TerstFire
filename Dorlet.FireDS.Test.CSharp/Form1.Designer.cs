namespace Dorlet.FireDS.Test
{
    partial class CentralesIncendios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.LstMensajes = new System.Windows.Forms.ListBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmdBorrar = new System.Windows.Forms.Button();
            this.grBasico = new System.Windows.Forms.GroupBox();
            this.txtElemento = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.txtElementoCentral = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtElementoNumero = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtElementoLazo = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnAñadir = new System.Windows.Forms.Button();
            this.txtCentral = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.txtDirIp = new System.Windows.Forms.TextBox();
            this.lblDirIp = new System.Windows.Forms.Label();
            this.txtPuerto = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.btnRearmar = new System.Windows.Forms.Button();
            this.btnEnviarHora = new System.Windows.Forms.Button();
            this.btnSilenciarZum = new System.Windows.Forms.Button();
            this.btnEstadosElementos = new System.Windows.Forms.Button();
            this.lstCentrales = new System.Windows.Forms.ListBox();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.btnConectar = new System.Windows.Forms.Button();
            this.btnConectarTodas = new System.Windows.Forms.Button();
            this.btnDesconectarTodas = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.Label8 = new System.Windows.Forms.Label();
            this.GroupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSilenciarSirenas = new System.Windows.Forms.Button();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmdClose = new System.Windows.Forms.Button();
            this.grCommands = new System.Windows.Forms.GroupBox();
            this.btnDessactivarSalida = new System.Windows.Forms.Button();
            this.btnActivarSalida = new System.Windows.Forms.Button();
            this.btnHabilitar = new System.Windows.Forms.Button();
            this.btnDeshabilitar = new System.Windows.Forms.Button();
            this.grBosch = new System.Windows.Forms.GroupBox();
            this.txtSubNumero = new System.Windows.Forms.TextBox();
            this.Label14 = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.Label13 = new System.Windows.Forms.Label();
            this.txtSubTipo = new System.Windows.Forms.TextBox();
            this.Label12 = new System.Windows.Forms.Label();
            this.txtNNN = new System.Windows.Forms.TextBox();
            this.Label11 = new System.Windows.Forms.Label();
            this.txtNGN = new System.Windows.Forms.TextBox();
            this.Label10 = new System.Windows.Forms.Label();
            this.grBoschEmulator = new System.Windows.Forms.GroupBox();
            this.PanelCreate = new System.Windows.Forms.TextBox();
            this.Label21 = new System.Windows.Forms.Label();
            this.cboSubTipo = new System.Windows.Forms.ComboBox();
            this.cboState = new System.Windows.Forms.ComboBox();
            this.Label20 = new System.Windows.Forms.Label();
            this.cmdNewEvent = new System.Windows.Forms.Button();
            this.SubNumCreate = new System.Windows.Forms.TextBox();
            this.Label15 = new System.Windows.Forms.Label();
            this.NumCreate = new System.Windows.Forms.TextBox();
            this.Label16 = new System.Windows.Forms.Label();
            this.Label17 = new System.Windows.Forms.Label();
            this.NNNCreate = new System.Windows.Forms.TextBox();
            this.Label18 = new System.Windows.Forms.Label();
            this.NGNCreate = new System.Windows.Forms.TextBox();
            this.Label19 = new System.Windows.Forms.Label();

            this.grBasico.SuspendLayout();
            this.GroupBox2.SuspendLayout();
            this.grCommands.SuspendLayout();
            this.grBosch.SuspendLayout();
            this.grBoschEmulator.SuspendLayout();
            this.SuspendLayout();

            //
            // LstMensajes
            //
            this.LstMensajes.FormattingEnabled = true;
            this.LstMensajes.Location = new System.Drawing.Point(198, 394);
            this.LstMensajes.Name = "LstMensajes";
            this.LstMensajes.Size = new System.Drawing.Size(1034, 238);
            this.LstMensajes.TabIndex = 7;

            //
            // lblEstado
            //
            this.lblEstado.BackColor = System.Drawing.Color.DarkRed;
            this.lblEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.White;
            this.lblEstado.Location = new System.Drawing.Point(300, 69);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(108, 17);
            this.lblEstado.TabIndex = 8;
            this.lblEstado.Text = "Disconnected";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // cmdBorrar
            //
            this.cmdBorrar.Location = new System.Drawing.Point(1147, 363);
            this.cmdBorrar.Name = "cmdBorrar";
            this.cmdBorrar.Size = new System.Drawing.Size(85, 25);
            this.cmdBorrar.TabIndex = 9;
            this.cmdBorrar.Text = "Clear events";
            this.cmdBorrar.UseVisualStyleBackColor = true;
            this.cmdBorrar.Click += new System.EventHandler(this.cmdBorrar_Click);

            //
            // grBasico
            //
            this.grBasico.Controls.Add(this.txtElemento);
            this.grBasico.Controls.Add(this.Label9);
            this.grBasico.Controls.Add(this.txtElementoCentral);
            this.grBasico.Controls.Add(this.Label6);
            this.grBasico.Controls.Add(this.txtElementoNumero);
            this.grBasico.Controls.Add(this.Label4);
            this.grBasico.Controls.Add(this.txtElementoLazo);
            this.grBasico.Controls.Add(this.Label3);
            this.grBasico.Location = new System.Drawing.Point(208, 275);
            this.grBasico.Name = "grBasico";
            this.grBasico.Size = new System.Drawing.Size(515, 99);
            this.grBasico.TabIndex = 22;
            this.grBasico.TabStop = false;
            this.grBasico.Text = "Element parameters";

            //
            // txtElemento
            //
            this.txtElemento.Enabled = false;
            this.txtElemento.Location = new System.Drawing.Point(188, 61);
            this.txtElemento.Name = "txtElemento";
            this.txtElemento.Size = new System.Drawing.Size(69, 20);
            this.txtElemento.TabIndex = 48;
            this.txtElemento.Text = "101001001";
            this.txtElemento.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label9
            //
            this.Label9.AutoSize = true;
            this.Label9.Location = new System.Drawing.Point(138, 64);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(45, 13);
            this.Label9.TabIndex = 47;
            this.Label9.Text = "Element";

            //
            // txtElementoCentral
            //
            this.txtElementoCentral.Location = new System.Drawing.Point(61, 24);
            this.txtElementoCentral.Name = "txtElementoCentral";
            this.txtElementoCentral.Size = new System.Drawing.Size(69, 20);
            this.txtElementoCentral.TabIndex = 46;
            this.txtElementoCentral.Text = "1";
            this.txtElementoCentral.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label6
            //
            this.Label6.AutoSize = true;
            this.Label6.Location = new System.Drawing.Point(15, 27);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(40, 13);
            this.Label6.TabIndex = 45;
            this.Label6.Text = "Central";

            //
            // txtElementoNumero
            //
            this.txtElementoNumero.Location = new System.Drawing.Point(61, 61);
            this.txtElementoNumero.Name = "txtElementoNumero";
            this.txtElementoNumero.Size = new System.Drawing.Size(69, 20);
            this.txtElementoNumero.TabIndex = 28;
            this.txtElementoNumero.Text = "1";
            this.txtElementoNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label4
            //
            this.Label4.AutoSize = true;
            this.Label4.Location = new System.Drawing.Point(11, 64);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(44, 13);
            this.Label4.TabIndex = 27;
            this.Label4.Text = "Number";

            //
            // txtElementoLazo
            //
            this.txtElementoLazo.Location = new System.Drawing.Point(188, 24);
            this.txtElementoLazo.Name = "txtElementoLazo";
            this.txtElementoLazo.Size = new System.Drawing.Size(69, 20);
            this.txtElementoLazo.TabIndex = 26;
            this.txtElementoLazo.Text = "1";
            this.txtElementoLazo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label3
            //
            this.Label3.AutoSize = true;
            this.Label3.Location = new System.Drawing.Point(152, 27);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(31, 13);
            this.Label3.TabIndex = 25;
            this.Label3.Text = "Loop";

            //
            // btnQuitar
            //
            this.btnQuitar.Location = new System.Drawing.Point(542, 31);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(85, 25);
            this.btnQuitar.TabIndex = 40;
            this.btnQuitar.Text = "Remove";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);

            //
            // btnAñadir
            //
            this.btnAñadir.Location = new System.Drawing.Point(451, 31);
            this.btnAñadir.Name = "btnAñadir";
            this.btnAñadir.Size = new System.Drawing.Size(85, 25);
            this.btnAñadir.TabIndex = 39;
            this.btnAñadir.Text = "Add";
            this.btnAñadir.UseVisualStyleBackColor = true;
            this.btnAñadir.Click += new System.EventHandler(this.btnAñadir_Click);

            //
            // txtCentral
            //
            this.txtCentral.Location = new System.Drawing.Point(339, 34);
            this.txtCentral.Name = "txtCentral";
            this.txtCentral.Size = new System.Drawing.Size(69, 20);
            this.txtCentral.TabIndex = 24;
            this.txtCentral.Text = "1";
            this.txtCentral.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label2
            //
            this.Label2.AutoSize = true;
            this.Label2.Location = new System.Drawing.Point(293, 37);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(40, 13);
            this.Label2.TabIndex = 23;
            this.Label2.Text = "Central";

            //
            // txtDirIp
            //
            this.txtDirIp.Location = new System.Drawing.Point(61, 34);
            this.txtDirIp.Name = "txtDirIp";
            this.txtDirIp.Size = new System.Drawing.Size(69, 20);
            this.txtDirIp.TabIndex = 26;
            this.txtDirIp.Text = "127.0.0.1";
            this.txtDirIp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // lblDirIp
            //
            this.lblDirIp.AutoSize = true;
            this.lblDirIp.Location = new System.Drawing.Point(15, 37);
            this.lblDirIp.Name = "lblDirIp";
            this.lblDirIp.Size = new System.Drawing.Size(17, 13);
            this.lblDirIp.TabIndex = 25;
            this.lblDirIp.Text = "IP";

            //
            // txtPuerto
            //
            this.txtPuerto.Location = new System.Drawing.Point(210, 34);
            this.txtPuerto.Name = "txtPuerto";
            this.txtPuerto.Size = new System.Drawing.Size(69, 20);
            this.txtPuerto.TabIndex = 28;
            this.txtPuerto.Text = "3000";
            this.txtPuerto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label5
            //
            this.Label5.AutoSize = true;
            this.Label5.Location = new System.Drawing.Point(142, 37);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(26, 13);
            this.Label5.TabIndex = 27;
            this.Label5.Text = "Port";

            //
            // btnRearmar
            //
            this.btnRearmar.Location = new System.Drawing.Point(248, 145);
            this.btnRearmar.Name = "btnRearmar";
            this.btnRearmar.Size = new System.Drawing.Size(85, 25);
            this.btnRearmar.TabIndex = 29;
            this.btnRearmar.Text = "Rearm";
            this.btnRearmar.UseVisualStyleBackColor = true;
            this.btnRearmar.Click += new System.EventHandler(this.btnRearmar_Click);

            //
            // btnEnviarHora
            //
            this.btnEnviarHora.Location = new System.Drawing.Point(248, 114);
            this.btnEnviarHora.Name = "btnEnviarHora";
            this.btnEnviarHora.Size = new System.Drawing.Size(85, 25);
            this.btnEnviarHora.TabIndex = 30;
            this.btnEnviarHora.Text = "Send DateTime";
            this.btnEnviarHora.UseVisualStyleBackColor = true;
            this.btnEnviarHora.Click += new System.EventHandler(this.btnEnviarHora_Click);

            //
            // btnSilenciarZum
            //
            this.btnSilenciarZum.Location = new System.Drawing.Point(339, 114);
            this.btnSilenciarZum.Name = "btnSilenciarZum";
            this.btnSilenciarZum.Size = new System.Drawing.Size(106, 25);
            this.btnSilenciarZum.TabIndex = 31;
            this.btnSilenciarZum.Text = "Mute buzzer";
            this.btnSilenciarZum.UseVisualStyleBackColor = true;
            this.btnSilenciarZum.Click += new System.EventHandler(this.btnSilenciarZum_Click);

            //
            // btnEstadosElementos
            //
            this.btnEstadosElementos.Location = new System.Drawing.Point(339, 145);
            this.btnEstadosElementos.Name = "btnEstadosElementos";
            this.btnEstadosElementos.Size = new System.Drawing.Size(106, 25);
            this.btnEstadosElementos.TabIndex = 34;
            this.btnEstadosElementos.Text = "Elements States";
            this.btnEstadosElementos.UseVisualStyleBackColor = true;
            this.btnEstadosElementos.Click += new System.EventHandler(this.btnEstadosElementos_Click);

            //
            // lstCentrales
            //
            this.lstCentrales.FormattingEnabled = true;
            this.lstCentrales.Location = new System.Drawing.Point(12, 4);
            this.lstCentrales.Name = "lstCentrales";
            this.lstCentrales.Size = new System.Drawing.Size(178, 628);
            this.lstCentrales.TabIndex = 36;
            this.lstCentrales.SelectedIndexChanged += new System.EventHandler(this.LstCentrales_SelectedIndexChanged);

            //
            // btnDesconectar
            //
            this.btnDesconectar.Location = new System.Drawing.Point(122, 114);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(96, 35);
            this.btnDesconectar.TabIndex = 38;
            this.btnDesconectar.Text = "Disconnect";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            this.btnDesconectar.Click += new System.EventHandler(this.btnDesconectar_Click);

            //
            // btnConectar
            //
            this.btnConectar.Location = new System.Drawing.Point(19, 114);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(97, 35);
            this.btnConectar.TabIndex = 37;
            this.btnConectar.Text = "Connect";
            this.btnConectar.UseVisualStyleBackColor = true;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);

            //
            // btnConectarTodas
            //
            this.btnConectarTodas.Location = new System.Drawing.Point(19, 163);
            this.btnConectarTodas.Name = "btnConectarTodas";
            this.btnConectarTodas.Size = new System.Drawing.Size(96, 35);
            this.btnConectarTodas.TabIndex = 40;
            this.btnConectarTodas.Text = "Connect All";
            this.btnConectarTodas.UseVisualStyleBackColor = true;
            this.btnConectarTodas.Click += new System.EventHandler(this.btnConectarTodas_Click);

            //
            // btnDesconectarTodas
            //
            this.btnDesconectarTodas.Location = new System.Drawing.Point(122, 163);
            this.btnDesconectarTodas.Name = "btnDesconectarTodas";
            this.btnDesconectarTodas.Size = new System.Drawing.Size(96, 35);
            this.btnDesconectarTodas.TabIndex = 42;
            this.btnDesconectarTodas.Text = "Disconnect All";
            this.btnDesconectarTodas.UseVisualStyleBackColor = true;
            this.btnDesconectarTodas.Click += new System.EventHandler(this.btnDesconectarTodas_Click);

            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(210, 66);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(69, 20);
            this.txtPassword.TabIndex = 44;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label7
            //
            this.Label7.AutoSize = true;
            this.Label7.Location = new System.Drawing.Point(142, 69);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(53, 13);
            this.Label7.TabIndex = 43;
            this.Label7.Text = "Password";

            //
            // txtUsuario
            //
            this.txtUsuario.Location = new System.Drawing.Point(61, 66);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(69, 20);
            this.txtUsuario.TabIndex = 42;
            this.txtUsuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // Label8
            //
            this.Label8.AutoSize = true;
            this.Label8.Location = new System.Drawing.Point(15, 69);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(29, 13);
            this.Label8.TabIndex = 41;
            this.Label8.Text = "User";

            //
            // GroupBox2
            //
            this.GroupBox2.Controls.Add(this.btnSilenciarSirenas);
            this.GroupBox2.Controls.Add(this.btnQuitar);
            this.GroupBox2.Controls.Add(this.btnAñadir);
            this.GroupBox2.Controls.Add(this.lblDirIp);
            this.GroupBox2.Controls.Add(this.btnDesconectarTodas);
            this.GroupBox2.Controls.Add(this.txtPassword);
            this.GroupBox2.Controls.Add(this.btnConectarTodas);
            this.GroupBox2.Controls.Add(this.Label7);
            this.GroupBox2.Controls.Add(this.btnDesconectar);
            this.GroupBox2.Controls.Add(this.txtDirIp);
            this.GroupBox2.Controls.Add(this.btnConectar);
            this.GroupBox2.Controls.Add(this.Label5);
            this.GroupBox2.Controls.Add(this.btnEstadosElementos);
            this.GroupBox2.Controls.Add(this.btnEnviarHora);
            this.GroupBox2.Controls.Add(this.btnRearmar);
            this.GroupBox2.Controls.Add(this.txtUsuario);
            this.GroupBox2.Controls.Add(this.btnSilenciarZum);
            this.GroupBox2.Controls.Add(this.txtPuerto);
            this.GroupBox2.Controls.Add(this.Label8);
            this.GroupBox2.Controls.Add(this.txtCentral);
            this.GroupBox2.Controls.Add(this.Label2);
            this.GroupBox2.Controls.Add(this.lblEstado);
            this.GroupBox2.Location = new System.Drawing.Point(208, 45);
            this.GroupBox2.Name = "GroupBox2";
            this.GroupBox2.Size = new System.Drawing.Size(644, 212);
            this.GroupBox2.TabIndex = 45;
            this.GroupBox2.TabStop = false;
            this.GroupBox2.Text = "Communications parameters";

            //
            // btnSilenciarSirenas
            //
            this.btnSilenciarSirenas.Location = new System.Drawing.Point(451, 114);
            this.btnSilenciarSirenas.Name = "btnSilenciarSirenas";
            this.btnSilenciarSirenas.Size = new System.Drawing.Size(106, 25);
            this.btnSilenciarSirenas.TabIndex = 45;
            this.btnSilenciarSirenas.Text = "Mute sirens";
            this.btnSilenciarSirenas.UseVisualStyleBackColor = true;
            this.btnSilenciarSirenas.Click += new System.EventHandler(this.btnSilenciarSirenas_Click);

            //
            // cboType
            //
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.FormattingEnabled = true;
            this.cboType.Location = new System.Drawing.Point(269, 12);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(211, 21);
            this.cboType.TabIndex = 47;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.cboType_SelectedIndexChanged_1);

            //
            // Label1
            //
            this.Label1.AutoSize = true;
            this.Label1.Location = new System.Drawing.Point(219, 15);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(31, 13);
            this.Label1.TabIndex = 46;
            this.Label1.Text = "Type";

            //
            // cmdClose
            //
            this.cmdClose.Location = new System.Drawing.Point(1089, 15);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(126, 26);
            this.cmdClose.TabIndex = 48;
            this.cmdClose.Text = "CLOSE";
            this.cmdClose.UseVisualStyleBackColor = false;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);

            //
            // grCommands
            //
            this.grCommands.Controls.Add(this.btnDessactivarSalida);
            this.grCommands.Controls.Add(this.btnActivarSalida);
            this.grCommands.Controls.Add(this.btnHabilitar);
            this.grCommands.Controls.Add(this.btnDeshabilitar);
            this.grCommands.Location = new System.Drawing.Point(729, 287);
            this.grCommands.Name = "grCommands";
            this.grCommands.Size = new System.Drawing.Size(224, 93);
            this.grCommands.TabIndex = 52;
            this.grCommands.TabStop = false;

            //
            // btnDessactivarSalida
            //
            this.btnDessactivarSalida.Location = new System.Drawing.Point(129, 49);
            this.btnDessactivarSalida.Name = "btnDessactivarSalida";
            this.btnDessactivarSalida.Size = new System.Drawing.Size(85, 25);
            this.btnDessactivarSalida.TabIndex = 37;
            this.btnDessactivarSalida.Text = "DesActivar Salida";
            this.btnDessactivarSalida.UseVisualStyleBackColor = true;
            this.btnDessactivarSalida.Click += new System.EventHandler(this.btnDessactivarSalida_Click);

            //
            // btnActivarSalida
            //
            this.btnActivarSalida.Location = new System.Drawing.Point(129, 18);
            this.btnActivarSalida.Name = "btnActivarSalida";
            this.btnActivarSalida.Size = new System.Drawing.Size(85, 25);
            this.btnActivarSalida.TabIndex = 36;
            this.btnActivarSalida.Text = "Activar Salida";
            this.btnActivarSalida.UseVisualStyleBackColor = true;
            this.btnActivarSalida.Click += new System.EventHandler(this.btnActivarSalida_Click);

            //
            // btnHabilitar
            //
            this.btnHabilitar.Location = new System.Drawing.Point(28, 18);
            this.btnHabilitar.Name = "btnHabilitar";
            this.btnHabilitar.Size = new System.Drawing.Size(85, 25);
            this.btnHabilitar.TabIndex = 35;
            this.btnHabilitar.Text = "Enable";
            this.btnHabilitar.UseVisualStyleBackColor = true;
            this.btnHabilitar.Click += new System.EventHandler(this.btnHabilitar_Click);

            //
            // btnDeshabilitar
            //
            this.btnDeshabilitar.Location = new System.Drawing.Point(28, 49);
            this.btnDeshabilitar.Name = "btnDeshabilitar";
            this.btnDeshabilitar.Size = new System.Drawing.Size(85, 25);
            this.btnDeshabilitar.TabIndex = 34;
            this.btnDeshabilitar.Text = "Disable";
            this.btnDeshabilitar.UseVisualStyleBackColor = true;
            this.btnDeshabilitar.Click += new System.EventHandler(this.btnDeshabilitar_Click);

            //
            // grBosch (simplified - add more controls as needed)
            //
            this.grBosch.Controls.Add(this.txtSubNumero);
            this.grBosch.Controls.Add(this.Label14);
            this.grBosch.Controls.Add(this.txtNumero);
            this.grBosch.Controls.Add(this.Label13);
            this.grBosch.Controls.Add(this.txtSubTipo);
            this.grBosch.Controls.Add(this.Label12);
            this.grBosch.Controls.Add(this.txtNNN);
            this.grBosch.Controls.Add(this.Label11);
            this.grBosch.Controls.Add(this.txtNGN);
            this.grBosch.Controls.Add(this.Label10);
            this.grBosch.Location = new System.Drawing.Point(208, 281);
            this.grBosch.Name = "grBosch";
            this.grBosch.Size = new System.Drawing.Size(515, 93);
            this.grBosch.TabIndex = 53;
            this.grBosch.TabStop = false;
            this.grBosch.Text = "Elementos Bosch";
            this.grBosch.Visible = false;

            // Initialize Bosch controls (simplified)
            this.txtSubNumero = new System.Windows.Forms.TextBox();
            this.txtSubNumero.Location = new System.Drawing.Point(392, 27);
            this.txtSubNumero.Size = new System.Drawing.Size(69, 20);
            this.txtSubNumero.Text = "5";

            this.Label14 = new System.Windows.Forms.Label();
            this.Label14.Text = "SubNumero";
            this.Label14.Location = new System.Drawing.Point(323, 30);

            this.txtNumero = new System.Windows.Forms.TextBox();
            this.txtNumero.Location = new System.Drawing.Point(221, 61);
            this.txtNumero.Size = new System.Drawing.Size(69, 20);
            this.txtNumero.Text = "55";

            this.Label13 = new System.Windows.Forms.Label();
            this.Label13.Text = "Número";
            this.Label13.Location = new System.Drawing.Point(172, 64);

            this.txtSubTipo = new System.Windows.Forms.TextBox();
            this.txtSubTipo.Location = new System.Drawing.Point(221, 27);
            this.txtSubTipo.Size = new System.Drawing.Size(69, 20);
            this.txtSubTipo.Text = "0";

            this.Label12 = new System.Windows.Forms.Label();
            this.Label12.Text = "Subtipo";
            this.Label12.Location = new System.Drawing.Point(172, 30);

            this.txtNNN = new System.Windows.Forms.TextBox();
            this.txtNNN.Location = new System.Drawing.Point(62, 61);
            this.txtNNN.Size = new System.Drawing.Size(69, 20);
            this.txtNNN.Text = "1";

            this.Label11 = new System.Windows.Forms.Label();
            this.Label11.Text = "NNN";
            this.Label11.Location = new System.Drawing.Point(16, 64);

            this.txtNGN = new System.Windows.Forms.TextBox();
            this.txtNGN.Location = new System.Drawing.Point(62, 27);
            this.txtNGN.Size = new System.Drawing.Size(69, 20);
            this.txtNGN.Text = "3";

            this.Label10 = new System.Windows.Forms.Label();
            this.Label10.Text = "NGN";
            this.Label10.Location = new System.Drawing.Point(16, 30);

            //
            // grBoschEmulator (simplified - add more controls as needed)
            //
            this.grBoschEmulator.BackColor = System.Drawing.SystemColors.Info;
            this.grBoschEmulator.Controls.Add(this.PanelCreate);
            this.grBoschEmulator.Controls.Add(this.Label21);
            this.grBoschEmulator.Controls.Add(this.cboSubTipo);
            this.grBoschEmulator.Controls.Add(this.cboState);
            this.grBoschEmulator.Controls.Add(this.Label20);
            this.grBoschEmulator.Controls.Add(this.cmdNewEvent);
            this.grBoschEmulator.Controls.Add(this.SubNumCreate);
            this.grBoschEmulator.Controls.Add(this.Label15);
            this.grBoschEmulator.Controls.Add(this.NumCreate);
            this.grBoschEmulator.Controls.Add(this.Label16);
            this.grBoschEmulator.Controls.Add(this.Label17);
            this.grBoschEmulator.Controls.Add(this.NNNCreate);
            this.grBoschEmulator.Controls.Add(this.Label18);
            this.grBoschEmulator.Controls.Add(this.NGNCreate);
            this.grBoschEmulator.Controls.Add(this.Label19);
            this.grBoschEmulator.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grBoschEmulator.ForeColor = System.Drawing.Color.Black;
            this.grBoschEmulator.Location = new System.Drawing.Point(858, 47);
            this.grBoschEmulator.Name = "grBoschEmulator";
            this.grBoschEmulator.Size = new System.Drawing.Size(382, 210);
            this.grBoschEmulator.TabIndex = 54;
            this.grBoschEmulator.TabStop = false;
            this.grBoschEmulator.Text = "Bosch EMULATOR";
            this.grBoschEmulator.Visible = false;

            // Initialize Bosch Emulator controls (simplified)
            this.PanelCreate = new System.Windows.Forms.TextBox();
            this.PanelCreate.Text = "30108";
            this.PanelCreate.Location = new System.Drawing.Point(77, 32);
            this.PanelCreate.Size = new System.Drawing.Size(69, 22);

            this.Label21 = new System.Windows.Forms.Label();
            this.Label21.Text = "Panel";
            this.Label21.Location = new System.Drawing.Point(5, 33);

            this.cboSubTipo = new System.Windows.Forms.ComboBox();
            this.cboSubTipo.Location = new System.Drawing.Point(218, 27);
            this.cboSubTipo.Size = new System.Drawing.Size(156, 24);

            this.cboState = new System.Windows.Forms.ComboBox();
            this.cboState.Location = new System.Drawing.Point(218, 66);
            this.cboState.Size = new System.Drawing.Size(156, 24);

            this.Label20 = new System.Windows.Forms.Label();
            this.Label20.Text = "State";
            this.Label20.Location = new System.Drawing.Point(152, 67);

            this.cmdNewEvent = new System.Windows.Forms.Button();
            this.cmdNewEvent.Text = "New Event";
            this.cmdNewEvent.Location = new System.Drawing.Point(200, 112);
            this.cmdNewEvent.Size = new System.Drawing.Size(120, 25);
            this.cmdNewEvent.Click += new System.EventHandler(this.cmdNewEvent_Click);

            this.SubNumCreate = new System.Windows.Forms.TextBox();
            this.SubNumCreate.Text = "5";
            this.SubNumCreate.Location = new System.Drawing.Point(77, 157);
            this.SubNumCreate.Size = new System.Drawing.Size(69, 22);

            this.Label15 = new System.Windows.Forms.Label();
            this.Label15.Text = "SubNumb";
            this.Label15.Location = new System.Drawing.Point(5, 163);

            this.NumCreate = new System.Windows.Forms.TextBox();
            this.NumCreate.Text = "55";
            this.NumCreate.Location = new System.Drawing.Point(77, 128);
            this.NumCreate.Size = new System.Drawing.Size(69, 22);

            this.Label16 = new System.Windows.Forms.Label();
            this.Label16.Text = "Number";
            this.Label16.Location = new System.Drawing.Point(5, 133);

            this.Label17 = new System.Windows.Forms.Label();
            this.Label17.Text = "Subtype";
            this.Label17.Location = new System.Drawing.Point(151, 30);

            this.NNNCreate = new System.Windows.Forms.TextBox();
            this.NNNCreate.Text = "1";
            this.NNNCreate.Location = new System.Drawing.Point(77, 97);
            this.NNNCreate.Size = new System.Drawing.Size(69, 22);

            this.Label18 = new System.Windows.Forms.Label();
            this.Label18.Text = "NNN";
            this.Label18.Location = new System.Drawing.Point(5, 103);

            this.NGNCreate = new System.Windows.Forms.TextBox();
            this.NGNCreate.Text = "3";
            this.NGNCreate.Location = new System.Drawing.Point(77, 68);
            this.NGNCreate.Size = new System.Drawing.Size(69, 22);

            this.Label19 = new System.Windows.Forms.Label();
            this.Label19.Text = "NGN";
            this.Label19.Location = new System.Drawing.Point(5, 69);

            //
            // CentralesIncendios
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1244, 638);
            this.Controls.Add(this.grBoschEmulator);
            this.Controls.Add(this.grCommands);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.cboType);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.GroupBox2);
            this.Controls.Add(this.lstCentrales);
            this.Controls.Add(this.cmdBorrar);
            this.Controls.Add(this.LstMensajes);
            this.Controls.Add(this.grBosch);
            this.Controls.Add(this.grBasico);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CentralesIncendios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fire Stations";
            this.Load += new System.EventHandler(this.FrmTestKilsen_Load);
            this.Disposed += new System.EventHandler(this.FrmTestKilsen_Disposed);

            this.grBasico.ResumeLayout(false);
            this.grBasico.PerformLayout();
            this.GroupBox2.ResumeLayout(false);
            this.GroupBox2.PerformLayout();
            this.grCommands.ResumeLayout(false);
            this.grBosch.ResumeLayout(false);
            this.grBosch.PerformLayout();
            this.grBoschEmulator.ResumeLayout(false);
            this.grBoschEmulator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox LstMensajes;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button cmdBorrar;
        private System.Windows.Forms.GroupBox grBasico;
        private System.Windows.Forms.TextBox txtElemento;
        private System.Windows.Forms.Label Label9;
        private System.Windows.Forms.TextBox txtElementoCentral;
        private System.Windows.Forms.Label Label6;
        private System.Windows.Forms.TextBox txtElementoNumero;
        private System.Windows.Forms.Label Label4;
        private System.Windows.Forms.TextBox txtElementoLazo;
        private System.Windows.Forms.Label Label3;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnAñadir;
        private System.Windows.Forms.TextBox txtCentral;
        private System.Windows.Forms.Label Label2;
        private System.Windows.Forms.TextBox txtDirIp;
        private System.Windows.Forms.Label lblDirIp;
        private System.Windows.Forms.TextBox txtPuerto;
        private System.Windows.Forms.Label Label5;
        private System.Windows.Forms.Button btnRearmar;
        private System.Windows.Forms.Button btnEnviarHora;
        private System.Windows.Forms.Button btnSilenciarZum;
        private System.Windows.Forms.Button btnEstadosElementos;
        private System.Windows.Forms.ListBox lstCentrales;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnConectarTodas;
        private System.Windows.Forms.Button btnDesconectarTodas;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label Label7;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label Label8;
        private System.Windows.Forms.GroupBox GroupBox2;
        private System.Windows.Forms.Button btnSilenciarSirenas;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.GroupBox grCommands;
        private System.Windows.Forms.Button btnDessactivarSalida;
        private System.Windows.Forms.Button btnActivarSalida;
        private System.Windows.Forms.Button btnHabilitar;
        private System.Windows.Forms.Button btnDeshabilitar;
        private System.Windows.Forms.GroupBox grBosch;
        private System.Windows.Forms.TextBox txtSubNumero;
        private System.Windows.Forms.Label Label14;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label Label13;
        private System.Windows.Forms.TextBox txtSubTipo;
        private System.Windows.Forms.Label Label12;
        private System.Windows.Forms.TextBox txtNNN;
        private System.Windows.Forms.Label Label11;
        private System.Windows.Forms.TextBox txtNGN;
        private System.Windows.Forms.Label Label10;
        private System.Windows.Forms.GroupBox grBoschEmulator;
        private System.Windows.Forms.TextBox PanelCreate;
        private System.Windows.Forms.Label Label21;
        private System.Windows.Forms.ComboBox cboSubTipo;
        private System.Windows.Forms.ComboBox cboState;
        private System.Windows.Forms.Label Label20;
        private System.Windows.Forms.Button cmdNewEvent;
        private System.Windows.Forms.TextBox SubNumCreate;
        private System.Windows.Forms.Label Label15;
        private System.Windows.Forms.TextBox NumCreate;
        private System.Windows.Forms.Label Label16;
        private System.Windows.Forms.Label Label17;
        private System.Windows.Forms.TextBox NNNCreate;
        private System.Windows.Forms.Label Label18;
        private System.Windows.Forms.TextBox NGNCreate;
        private System.Windows.Forms.Label Label19;
    }
}
