namespace SIRAT
{
    partial class FrmMenorDesaparecido
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlDatosMenor = new System.Windows.Forms.Panel();
            this.textEdad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblHeaderDatos = new System.Windows.Forms.Label();
            this.lblModo = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblNombres = new System.Windows.Forms.Label();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.lblApellidoP = new System.Windows.Forms.Label();
            this.txtApellidoP = new System.Windows.Forms.TextBox();
            this.lblApellidoM = new System.Windows.Forms.Label();
            this.txtApellidoM = new System.Windows.Forms.TextBox();
            this.lblCI = new System.Windows.Forms.Label();
            this.txtCI = new System.Windows.Forms.TextBox();
            this.lblFechaNac = new System.Windows.Forms.Label();
            this.dtime = new System.Windows.Forms.DateTimePicker();
            this.lblSexo = new System.Windows.Forms.Label();
            this.cmbSexo = new System.Windows.Forms.ComboBox();
            this.lblNacionalidad = new System.Windows.Forms.Label();
            this.txtNacionalidad = new System.Windows.Forms.TextBox();
            this.lblEstatura = new System.Windows.Forms.Label();
            this.txtEstatura = new System.Windows.Forms.TextBox();
            this.lblFechaDesap = new System.Windows.Forms.Label();
            this.dtpFechaDesaparicion = new System.Windows.Forms.DateTimePicker();
            this.lblNumeroCaso = new System.Windows.Forms.Label();
            this.txtNumeroCaso = new System.Windows.Forms.TextBox();
            this.lblSenas = new System.Windows.Forms.Label();
            this.txtSeñas = new System.Windows.Forms.TextBox();
            this.picMenor = new System.Windows.Forms.PictureBox();
            this.btnFoto = new System.Windows.Forms.Button();
            this.pnlDatosDiscapacidad = new System.Windows.Forms.Panel();
            this.lblHeaderDiscapacidad = new System.Windows.Forms.Label();
            this.lblConteo = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.pnlDiscapacidad = new System.Windows.Forms.Panel();
            this.lblIDDiscapacidad = new System.Windows.Forms.Label();
            this.cmbIDDiscapacidad = new System.Windows.Forms.ComboBox();
            this.lblNombreDiscapacidad = new System.Windows.Forms.Label();
            this.txtNombreDiscapacidad = new System.Windows.Forms.TextBox();
            this.lblDescripcionDiscapacidad = new System.Windows.Forms.Label();
            this.rtbDescripcionDiscapacidad = new System.Windows.Forms.RichTextBox();
            this.btnAgregarDiscapacidad = new System.Windows.Forms.Button();
            this.dgvDiscapacidadesMenor = new System.Windows.Forms.DataGridView();
            this.colDiscID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiscNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiscTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiscDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiscQuitar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.rbTieneDiscapacidad = new System.Windows.Forms.RadioButton();
            this.rbNoTieneDiscapacidad = new System.Windows.Forms.RadioButton();
            this.btnEliminarM = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblEspacio = new System.Windows.Forms.Label();
            this.btnMODIFICARM = new System.Windows.Forms.Button();
            this.tnGuardar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblResultadosGeneral = new System.Windows.Forms.Label();
            this.txtBuscarGeneral = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dgvMenoresGeneral = new System.Windows.Forms.DataGridView();
            this.pnlDatosMenor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMenor)).BeginInit();
            this.pnlDatosDiscapacidad.SuspendLayout();
            this.pnlDiscapacidad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscapacidadesMenor)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenoresGeneral)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.lblTitulo.Location = new System.Drawing.Point(404, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(500, 37);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "REGISTRO DE MENOR DESAPARECIDO";
            this.lblTitulo.Click += new System.EventHandler(this.lblTitulo_Click);
            // 
            // pnlDatosMenor
            // 
            this.pnlDatosMenor.BackColor = System.Drawing.Color.White;
            this.pnlDatosMenor.Controls.Add(this.textEdad);
            this.pnlDatosMenor.Controls.Add(this.label1);
            this.pnlDatosMenor.Controls.Add(this.lblHeaderDatos);
            this.pnlDatosMenor.Controls.Add(this.lblModo);
            this.pnlDatosMenor.Controls.Add(this.lblID);
            this.pnlDatosMenor.Controls.Add(this.txtID);
            this.pnlDatosMenor.Controls.Add(this.lblNombres);
            this.pnlDatosMenor.Controls.Add(this.txtNombres);
            this.pnlDatosMenor.Controls.Add(this.lblApellidoP);
            this.pnlDatosMenor.Controls.Add(this.txtApellidoP);
            this.pnlDatosMenor.Controls.Add(this.lblApellidoM);
            this.pnlDatosMenor.Controls.Add(this.txtApellidoM);
            this.pnlDatosMenor.Controls.Add(this.lblCI);
            this.pnlDatosMenor.Controls.Add(this.txtCI);
            this.pnlDatosMenor.Controls.Add(this.lblFechaNac);
            this.pnlDatosMenor.Controls.Add(this.dtime);
            this.pnlDatosMenor.Controls.Add(this.lblSexo);
            this.pnlDatosMenor.Controls.Add(this.cmbSexo);
            this.pnlDatosMenor.Controls.Add(this.lblNacionalidad);
            this.pnlDatosMenor.Controls.Add(this.txtNacionalidad);
            this.pnlDatosMenor.Controls.Add(this.lblEstatura);
            this.pnlDatosMenor.Controls.Add(this.txtEstatura);
            this.pnlDatosMenor.Controls.Add(this.lblFechaDesap);
            this.pnlDatosMenor.Controls.Add(this.dtpFechaDesaparicion);
            this.pnlDatosMenor.Controls.Add(this.lblNumeroCaso);
            this.pnlDatosMenor.Controls.Add(this.txtNumeroCaso);
            this.pnlDatosMenor.Controls.Add(this.lblSenas);
            this.pnlDatosMenor.Controls.Add(this.txtSeñas);
            this.pnlDatosMenor.Controls.Add(this.picMenor);
            this.pnlDatosMenor.Controls.Add(this.btnFoto);
            this.pnlDatosMenor.Location = new System.Drawing.Point(31, 58);
            this.pnlDatosMenor.Name = "pnlDatosMenor";
            this.pnlDatosMenor.Size = new System.Drawing.Size(1000, 334);
            this.pnlDatosMenor.TabIndex = 2;
            this.pnlDatosMenor.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDatosMenor_Paint);
            // 
            // textEdad
            // 
            this.textEdad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.textEdad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textEdad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEdad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.textEdad.Location = new System.Drawing.Point(506, 235);
            this.textEdad.MaxLength = 20;
            this.textEdad.Name = "textEdad";
            this.textEdad.ReadOnly = true;
            this.textEdad.Size = new System.Drawing.Size(225, 26);
            this.textEdad.TabIndex = 29;
            this.textEdad.TextChanged += new System.EventHandler(this.textEdad_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(507, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 15);
            this.label1.TabIndex = 28;
            this.label1.Text = "EDAD";
            // 
            // lblHeaderDatos
            // 
            this.lblHeaderDatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(92)))));
            this.lblHeaderDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderDatos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderDatos.ForeColor = System.Drawing.Color.White;
            this.lblHeaderDatos.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderDatos.Name = "lblHeaderDatos";
            this.lblHeaderDatos.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblHeaderDatos.Size = new System.Drawing.Size(1000, 27);
            this.lblHeaderDatos.TabIndex = 0;
            this.lblHeaderDatos.Text = "DATOS DEL MENOR DE EDAD";
            this.lblHeaderDatos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeaderDatos.Click += new System.EventHandler(this.lblHeaderDatos_Click);
            // 
            // lblModo
            // 
            this.lblModo.AutoSize = true;
            this.lblModo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.lblModo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.lblModo.Location = new System.Drawing.Point(860, 10);
            this.lblModo.Name = "lblModo";
            this.lblModo.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.lblModo.Size = new System.Drawing.Size(111, 17);
            this.lblModo.TabIndex = 1;
            this.lblModo.Text = "NUEVO REGISTRO";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblID.Location = new System.Drawing.Point(18, 36);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(66, 15);
            this.lblID.TabIndex = 2;
            this.lblID.Text = "ID MENOR";
            this.lblID.Click += new System.EventHandler(this.lblID_Click);
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtID.Location = new System.Drawing.Point(18, 54);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(225, 26);
            this.txtID.TabIndex = 3;
            this.txtID.TextChanged += new System.EventHandler(this.txtID_TextChanged);
            // 
            // lblNombres
            // 
            this.lblNombres.AutoSize = true;
            this.lblNombres.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblNombres.Location = new System.Drawing.Point(262, 36);
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.Size = new System.Drawing.Size(73, 15);
            this.lblNombres.TabIndex = 4;
            this.lblNombres.Text = "NOMBRES *";
            // 
            // txtNombres
            // 
            this.txtNombres.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtNombres.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombres.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtNombres.Location = new System.Drawing.Point(265, 54);
            this.txtNombres.MaxLength = 60;
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(225, 26);
            this.txtNombres.TabIndex = 5;
            this.txtNombres.TextChanged += new System.EventHandler(this.txtNombres_TextChanged);
            // 
            // lblApellidoP
            // 
            this.lblApellidoP.AutoSize = true;
            this.lblApellidoP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellidoP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblApellidoP.Location = new System.Drawing.Point(503, 36);
            this.lblApellidoP.Name = "lblApellidoP";
            this.lblApellidoP.Size = new System.Drawing.Size(125, 15);
            this.lblApellidoP.TabIndex = 6;
            this.lblApellidoP.Text = "APELLIDO PATERNO *";
            this.lblApellidoP.Click += new System.EventHandler(this.lblApellidoP_Click);
            // 
            // txtApellidoP
            // 
            this.txtApellidoP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtApellidoP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApellidoP.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApellidoP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtApellidoP.Location = new System.Drawing.Point(506, 54);
            this.txtApellidoP.MaxLength = 40;
            this.txtApellidoP.Name = "txtApellidoP";
            this.txtApellidoP.Size = new System.Drawing.Size(225, 26);
            this.txtApellidoP.TabIndex = 7;
            // 
            // lblApellidoM
            // 
            this.lblApellidoM.AutoSize = true;
            this.lblApellidoM.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellidoM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblApellidoM.Location = new System.Drawing.Point(18, 87);
            this.lblApellidoM.Name = "lblApellidoM";
            this.lblApellidoM.Size = new System.Drawing.Size(122, 15);
            this.lblApellidoM.TabIndex = 8;
            this.lblApellidoM.Text = "APELLIDO MATERNO";
            // 
            // txtApellidoM
            // 
            this.txtApellidoM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtApellidoM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApellidoM.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApellidoM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtApellidoM.Location = new System.Drawing.Point(18, 111);
            this.txtApellidoM.MaxLength = 40;
            this.txtApellidoM.Name = "txtApellidoM";
            this.txtApellidoM.Size = new System.Drawing.Size(225, 26);
            this.txtApellidoM.TabIndex = 9;
            // 
            // lblCI
            // 
            this.lblCI.AutoSize = true;
            this.lblCI.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblCI.Location = new System.Drawing.Point(263, 87);
            this.lblCI.Name = "lblCI";
            this.lblCI.Size = new System.Drawing.Size(18, 15);
            this.lblCI.TabIndex = 10;
            this.lblCI.Text = "CI";
            // 
            // txtCI
            // 
            this.txtCI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtCI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCI.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtCI.Location = new System.Drawing.Point(265, 116);
            this.txtCI.MaxLength = 15;
            this.txtCI.Name = "txtCI";
            this.txtCI.Size = new System.Drawing.Size(225, 26);
            this.txtCI.TabIndex = 11;
            // 
            // lblFechaNac
            // 
            this.lblFechaNac.AutoSize = true;
            this.lblFechaNac.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaNac.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblFechaNac.Location = new System.Drawing.Point(507, 87);
            this.lblFechaNac.Name = "lblFechaNac";
            this.lblFechaNac.Size = new System.Drawing.Size(146, 15);
            this.lblFechaNac.TabIndex = 12;
            this.lblFechaNac.Text = "FECHA DE NACIMIENTO *";
            // 
            // dtime
            // 
            this.dtime.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtime.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtime.Location = new System.Drawing.Point(506, 112);
            this.dtime.Name = "dtime";
            this.dtime.Size = new System.Drawing.Size(225, 26);
            this.dtime.TabIndex = 13;
            this.dtime.ValueChanged += new System.EventHandler(this.dtime_ValueChanged);
            // 
            // lblSexo
            // 
            this.lblSexo.AutoSize = true;
            this.lblSexo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSexo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblSexo.Location = new System.Drawing.Point(18, 143);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(54, 15);
            this.lblSexo.TabIndex = 14;
            this.lblSexo.Text = "GENERO";
            // 
            // cmbSexo
            // 
            this.cmbSexo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSexo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSexo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbSexo.FormattingEnabled = true;
            this.cmbSexo.Items.AddRange(new object[] {
            "Femenino",
            "Masculino"});
            this.cmbSexo.Location = new System.Drawing.Point(20, 172);
            this.cmbSexo.Name = "cmbSexo";
            this.cmbSexo.Size = new System.Drawing.Size(225, 27);
            this.cmbSexo.TabIndex = 15;
            // 
            // lblNacionalidad
            // 
            this.lblNacionalidad.AutoSize = true;
            this.lblNacionalidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNacionalidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblNacionalidad.Location = new System.Drawing.Point(263, 155);
            this.lblNacionalidad.Name = "lblNacionalidad";
            this.lblNacionalidad.Size = new System.Drawing.Size(97, 15);
            this.lblNacionalidad.TabIndex = 16;
            this.lblNacionalidad.Text = "NACIONALIDAD";
            // 
            // txtNacionalidad
            // 
            this.txtNacionalidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtNacionalidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNacionalidad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNacionalidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtNacionalidad.Location = new System.Drawing.Point(266, 173);
            this.txtNacionalidad.MaxLength = 40;
            this.txtNacionalidad.Name = "txtNacionalidad";
            this.txtNacionalidad.Size = new System.Drawing.Size(225, 26);
            this.txtNacionalidad.TabIndex = 17;
            // 
            // lblEstatura
            // 
            this.lblEstatura.AutoSize = true;
            this.lblEstatura.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstatura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblEstatura.Location = new System.Drawing.Point(507, 143);
            this.lblEstatura.Name = "lblEstatura";
            this.lblEstatura.Size = new System.Drawing.Size(87, 15);
            this.lblEstatura.TabIndex = 18;
            this.lblEstatura.Text = "ESTATURA (m)";
            // 
            // txtEstatura
            // 
            this.txtEstatura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtEstatura.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEstatura.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEstatura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtEstatura.Location = new System.Drawing.Point(506, 173);
            this.txtEstatura.MaxLength = 5;
            this.txtEstatura.Name = "txtEstatura";
            this.txtEstatura.Size = new System.Drawing.Size(225, 26);
            this.txtEstatura.TabIndex = 19;
            // 
            // lblFechaDesap
            // 
            this.lblFechaDesap.AutoSize = true;
            this.lblFechaDesap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaDesap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblFechaDesap.Location = new System.Drawing.Point(17, 205);
            this.lblFechaDesap.Name = "lblFechaDesap";
            this.lblFechaDesap.Size = new System.Drawing.Size(157, 15);
            this.lblFechaDesap.TabIndex = 20;
            this.lblFechaDesap.Text = "FECHA DE DESAPARICIÓN *";
            // 
            // dtpFechaDesaparicion
            // 
            this.dtpFechaDesaparicion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaDesaparicion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesaparicion.Location = new System.Drawing.Point(18, 223);
            this.dtpFechaDesaparicion.Name = "dtpFechaDesaparicion";
            this.dtpFechaDesaparicion.Size = new System.Drawing.Size(225, 26);
            this.dtpFechaDesaparicion.TabIndex = 21;
            // 
            // lblNumeroCaso
            // 
            this.lblNumeroCaso.AutoSize = true;
            this.lblNumeroCaso.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroCaso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblNumeroCaso.Location = new System.Drawing.Point(263, 214);
            this.lblNumeroCaso.Name = "lblNumeroCaso";
            this.lblNumeroCaso.Size = new System.Drawing.Size(111, 15);
            this.lblNumeroCaso.TabIndex = 22;
            this.lblNumeroCaso.Text = "NÚMERO DE CASO";
            // 
            // txtNumeroCaso
            // 
            this.txtNumeroCaso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtNumeroCaso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNumeroCaso.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeroCaso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtNumeroCaso.Location = new System.Drawing.Point(265, 235);
            this.txtNumeroCaso.MaxLength = 20;
            this.txtNumeroCaso.Name = "txtNumeroCaso";
            this.txtNumeroCaso.Size = new System.Drawing.Size(225, 26);
            this.txtNumeroCaso.TabIndex = 23;
            this.txtNumeroCaso.TextChanged += new System.EventHandler(this.txtNumeroCaso_TextChanged);
            // 
            // lblSenas
            // 
            this.lblSenas.AutoSize = true;
            this.lblSenas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSenas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblSenas.Location = new System.Drawing.Point(18, 275);
            this.lblSenas.Name = "lblSenas";
            this.lblSenas.Size = new System.Drawing.Size(131, 15);
            this.lblSenas.TabIndex = 24;
            this.lblSenas.Text = "SEÑAS PARTICULARES";
            // 
            // txtSeñas
            // 
            this.txtSeñas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtSeñas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSeñas.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSeñas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtSeñas.Location = new System.Drawing.Point(20, 293);
            this.txtSeñas.MaxLength = 200;
            this.txtSeñas.Name = "txtSeñas";
            this.txtSeñas.Size = new System.Drawing.Size(715, 26);
            this.txtSeñas.TabIndex = 25;
            // 
            // picMenor
            // 
            this.picMenor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.picMenor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMenor.Location = new System.Drawing.Point(770, 36);
            this.picMenor.Name = "picMenor";
            this.picMenor.Size = new System.Drawing.Size(210, 236);
            this.picMenor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMenor.TabIndex = 26;
            this.picMenor.TabStop = false;
            this.picMenor.Click += new System.EventHandler(this.picMenor_Click);
            // 
            // btnFoto
            // 
            this.btnFoto.BackColor = System.Drawing.Color.White;
            this.btnFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.btnFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFoto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.btnFoto.Location = new System.Drawing.Point(770, 284);
            this.btnFoto.Name = "btnFoto";
            this.btnFoto.Size = new System.Drawing.Size(210, 40);
            this.btnFoto.TabIndex = 27;
            this.btnFoto.Text = "CARGAR FOTO";
            this.btnFoto.UseVisualStyleBackColor = false;
            this.btnFoto.Click += new System.EventHandler(this.btnFoto_Click);
            // 
            // pnlDatosDiscapacidad
            // 
            this.pnlDatosDiscapacidad.BackColor = System.Drawing.Color.White;
            this.pnlDatosDiscapacidad.Controls.Add(this.lblHeaderDiscapacidad);
            this.pnlDatosDiscapacidad.Controls.Add(this.lblConteo);
            this.pnlDatosDiscapacidad.Controls.Add(this.btnGuardar);
            this.pnlDatosDiscapacidad.Controls.Add(this.pnlDiscapacidad);
            this.pnlDatosDiscapacidad.Location = new System.Drawing.Point(12, 448);
            this.pnlDatosDiscapacidad.Name = "pnlDatosDiscapacidad";
            this.pnlDatosDiscapacidad.Size = new System.Drawing.Size(1036, 214);
            this.pnlDatosDiscapacidad.TabIndex = 3;
            // 
            // lblHeaderDiscapacidad
            // 
            this.lblHeaderDiscapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(92)))));
            this.lblHeaderDiscapacidad.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderDiscapacidad.ForeColor = System.Drawing.Color.White;
            this.lblHeaderDiscapacidad.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderDiscapacidad.Name = "lblHeaderDiscapacidad";
            this.lblHeaderDiscapacidad.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblHeaderDiscapacidad.Size = new System.Drawing.Size(1036, 38);
            this.lblHeaderDiscapacidad.TabIndex = 0;
            this.lblHeaderDiscapacidad.Text = "DATOS DE DISCAPACIDAD";
            this.lblHeaderDiscapacidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblConteo
            // 
            this.lblConteo.AutoSize = true;
            this.lblConteo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.lblConteo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConteo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.lblConteo.Location = new System.Drawing.Point(880, 10);
            this.lblConteo.Name = "lblConteo";
            this.lblConteo.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.lblConteo.Size = new System.Drawing.Size(101, 17);
            this.lblConteo.TabIndex = 1;
            this.lblConteo.Text = "0 REGISTRADAS";
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(182, -7);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(130, 44);
            this.btnGuardar.TabIndex = 4;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // pnlDiscapacidad
            // 
            this.pnlDiscapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.pnlDiscapacidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDiscapacidad.Controls.Add(this.lblIDDiscapacidad);
            this.pnlDiscapacidad.Controls.Add(this.cmbIDDiscapacidad);
            this.pnlDiscapacidad.Controls.Add(this.lblNombreDiscapacidad);
            this.pnlDiscapacidad.Controls.Add(this.txtNombreDiscapacidad);
            this.pnlDiscapacidad.Controls.Add(this.lblDescripcionDiscapacidad);
            this.pnlDiscapacidad.Controls.Add(this.rtbDescripcionDiscapacidad);
            this.pnlDiscapacidad.Controls.Add(this.btnAgregarDiscapacidad);
            this.pnlDiscapacidad.Controls.Add(this.dgvDiscapacidadesMenor);
            this.pnlDiscapacidad.Location = new System.Drawing.Point(23, 43);
            this.pnlDiscapacidad.Name = "pnlDiscapacidad";
            this.pnlDiscapacidad.Size = new System.Drawing.Size(996, 160);
            this.pnlDiscapacidad.TabIndex = 5;
            this.pnlDiscapacidad.Visible = false;
            // 
            // lblIDDiscapacidad
            // 
            this.lblIDDiscapacidad.AutoSize = true;
            this.lblIDDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblIDDiscapacidad.Location = new System.Drawing.Point(13, 12);
            this.lblIDDiscapacidad.Name = "lblIDDiscapacidad";
            this.lblIDDiscapacidad.Size = new System.Drawing.Size(109, 15);
            this.lblIDDiscapacidad.TabIndex = 0;
            this.lblIDDiscapacidad.Text = "ID DISCAPACIDAD";
            // 
            // cmbIDDiscapacidad
            // 
            this.cmbIDDiscapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbIDDiscapacidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIDDiscapacidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbIDDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbIDDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbIDDiscapacidad.FormattingEnabled = true;
            this.cmbIDDiscapacidad.Location = new System.Drawing.Point(15, 34);
            this.cmbIDDiscapacidad.Name = "cmbIDDiscapacidad";
            this.cmbIDDiscapacidad.Size = new System.Drawing.Size(168, 27);
            this.cmbIDDiscapacidad.TabIndex = 1;
            this.cmbIDDiscapacidad.SelectedIndexChanged += new System.EventHandler(this.cmbIDDiscapacidad_SelectedIndexChanged);
            // 
            // lblNombreDiscapacidad
            // 
            this.lblNombreDiscapacidad.AutoSize = true;
            this.lblNombreDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblNombreDiscapacidad.Location = new System.Drawing.Point(198, 12);
            this.lblNombreDiscapacidad.Name = "lblNombreDiscapacidad";
            this.lblNombreDiscapacidad.Size = new System.Drawing.Size(165, 15);
            this.lblNombreDiscapacidad.TabIndex = 2;
            this.lblNombreDiscapacidad.Text = "NOMBRE DE DISCAPACIDAD";
            // 
            // txtNombreDiscapacidad
            // 
            this.txtNombreDiscapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtNombreDiscapacidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombreDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombreDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtNombreDiscapacidad.Location = new System.Drawing.Point(201, 34);
            this.txtNombreDiscapacidad.MaxLength = 80;
            this.txtNombreDiscapacidad.Name = "txtNombreDiscapacidad";
            this.txtNombreDiscapacidad.Size = new System.Drawing.Size(210, 26);
            this.txtNombreDiscapacidad.TabIndex = 3;
            // 
            // lblDescripcionDiscapacidad
            // 
            this.lblDescripcionDiscapacidad.AutoSize = true;
            this.lblDescripcionDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcionDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblDescripcionDiscapacidad.Location = new System.Drawing.Point(13, 72);
            this.lblDescripcionDiscapacidad.Name = "lblDescripcionDiscapacidad";
            this.lblDescripcionDiscapacidad.Size = new System.Drawing.Size(84, 15);
            this.lblDescripcionDiscapacidad.TabIndex = 6;
            this.lblDescripcionDiscapacidad.Text = "DESCRIPCIÓN";
            // 
            // rtbDescripcionDiscapacidad
            // 
            this.rtbDescripcionDiscapacidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbDescripcionDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbDescripcionDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.rtbDescripcionDiscapacidad.Location = new System.Drawing.Point(15, 86);
            this.rtbDescripcionDiscapacidad.MaxLength = 400;
            this.rtbDescripcionDiscapacidad.Name = "rtbDescripcionDiscapacidad";
            this.rtbDescripcionDiscapacidad.Size = new System.Drawing.Size(372, 60);
            this.rtbDescripcionDiscapacidad.TabIndex = 7;
            this.rtbDescripcionDiscapacidad.Text = "";
            // 
            // btnAgregarDiscapacidad
            // 
            this.btnAgregarDiscapacidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(92)))));
            this.btnAgregarDiscapacidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarDiscapacidad.FlatAppearance.BorderSize = 0;
            this.btnAgregarDiscapacidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarDiscapacidad.ForeColor = System.Drawing.Color.White;
            this.btnAgregarDiscapacidad.Location = new System.Drawing.Point(885, 63);
            this.btnAgregarDiscapacidad.Name = "btnAgregarDiscapacidad";
            this.btnAgregarDiscapacidad.Size = new System.Drawing.Size(106, 30);
            this.btnAgregarDiscapacidad.TabIndex = 8;
            this.btnAgregarDiscapacidad.Text = "+ AGREGAR";
            this.btnAgregarDiscapacidad.UseVisualStyleBackColor = false;
            this.btnAgregarDiscapacidad.Click += new System.EventHandler(this.btnAgregarDiscapacidad_Click);
            // 
            // dgvDiscapacidadesMenor
            // 
            this.dgvDiscapacidadesMenor.AllowUserToAddRows = false;
            this.dgvDiscapacidadesMenor.AllowUserToDeleteRows = false;
            this.dgvDiscapacidadesMenor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiscapacidadesMenor.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiscapacidadesMenor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiscapacidadesMenor.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDiscID,
            this.colDiscNombre,
            this.colDiscTipo,
            this.colDiscDescripcion,
            this.colDiscQuitar});
            this.dgvDiscapacidadesMenor.Location = new System.Drawing.Point(429, 21);
            this.dgvDiscapacidadesMenor.MultiSelect = false;
            this.dgvDiscapacidadesMenor.Name = "dgvDiscapacidadesMenor";
            this.dgvDiscapacidadesMenor.ReadOnly = true;
            this.dgvDiscapacidadesMenor.RowHeadersVisible = false;
            this.dgvDiscapacidadesMenor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiscapacidadesMenor.Size = new System.Drawing.Size(440, 125);
            this.dgvDiscapacidadesMenor.TabIndex = 9;
            this.dgvDiscapacidadesMenor.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiscapacidadesMenor_CellContentClick);
            // 
            // colDiscID
            // 
            this.colDiscID.FillWeight = 55F;
            this.colDiscID.HeaderText = "ID";
            this.colDiscID.Name = "colDiscID";
            this.colDiscID.ReadOnly = true;
            // 
            // colDiscNombre
            // 
            this.colDiscNombre.FillWeight = 150F;
            this.colDiscNombre.HeaderText = "NOMBRE";
            this.colDiscNombre.Name = "colDiscNombre";
            this.colDiscNombre.ReadOnly = true;
            // 
            // colDiscTipo
            // 
            this.colDiscTipo.FillWeight = 80F;
            this.colDiscTipo.HeaderText = "TIPO";
            this.colDiscTipo.Name = "colDiscTipo";
            this.colDiscTipo.ReadOnly = true;
            // 
            // colDiscDescripcion
            // 
            this.colDiscDescripcion.FillWeight = 220F;
            this.colDiscDescripcion.HeaderText = "DESCRIPCIÓN";
            this.colDiscDescripcion.Name = "colDiscDescripcion";
            this.colDiscDescripcion.ReadOnly = true;
            // 
            // colDiscQuitar
            // 
            this.colDiscQuitar.FillWeight = 55F;
            this.colDiscQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiscQuitar.HeaderText = "";
            this.colDiscQuitar.Name = "colDiscQuitar";
            this.colDiscQuitar.ReadOnly = true;
            this.colDiscQuitar.Text = "Quitar";
            this.colDiscQuitar.UseColumnTextForButtonValue = true;
            // 
            // rbTieneDiscapacidad
            // 
            this.rbTieneDiscapacidad.AutoSize = true;
            this.rbTieneDiscapacidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbTieneDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTieneDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.rbTieneDiscapacidad.Location = new System.Drawing.Point(749, 408);
            this.rbTieneDiscapacidad.Name = "rbTieneDiscapacidad";
            this.rbTieneDiscapacidad.Size = new System.Drawing.Size(39, 24);
            this.rbTieneDiscapacidad.TabIndex = 3;
            this.rbTieneDiscapacidad.Text = "Sí";
            this.rbTieneDiscapacidad.UseVisualStyleBackColor = true;
            this.rbTieneDiscapacidad.CheckedChanged += new System.EventHandler(this.rbTieneDiscapacidad_CheckedChanged);
            // 
            // rbNoTieneDiscapacidad
            // 
            this.rbNoTieneDiscapacidad.AutoSize = true;
            this.rbNoTieneDiscapacidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbNoTieneDiscapacidad.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbNoTieneDiscapacidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.rbNoTieneDiscapacidad.Location = new System.Drawing.Point(681, 408);
            this.rbNoTieneDiscapacidad.Name = "rbNoTieneDiscapacidad";
            this.rbNoTieneDiscapacidad.Size = new System.Drawing.Size(48, 24);
            this.rbNoTieneDiscapacidad.TabIndex = 4;
            this.rbNoTieneDiscapacidad.Text = "No";
            this.rbNoTieneDiscapacidad.UseVisualStyleBackColor = true;
            this.rbNoTieneDiscapacidad.CheckedChanged += new System.EventHandler(this.rbNoTieneDiscapacidad_CheckedChanged);
            // 
            // btnEliminarM
            // 
            this.btnEliminarM.BackColor = System.Drawing.Color.White;
            this.btnEliminarM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarM.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.btnEliminarM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarM.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.btnEliminarM.Location = new System.Drawing.Point(31, 398);
            this.btnEliminarM.Name = "btnEliminarM";
            this.btnEliminarM.Size = new System.Drawing.Size(130, 44);
            this.btnEliminarM.TabIndex = 5;
            this.btnEliminarM.Text = "ELIMINAR";
            this.btnEliminarM.UseVisualStyleBackColor = false;
            this.btnEliminarM.Click += new System.EventHandler(this.btnEliminarM_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.btnLimpiar.Location = new System.Drawing.Point(182, 398);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 44);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblEspacio
            // 
            this.lblEspacio.Location = new System.Drawing.Point(28, 980);
            this.lblEspacio.Name = "lblEspacio";
            this.lblEspacio.Size = new System.Drawing.Size(10, 20);
            this.lblEspacio.TabIndex = 9;
            // 
            // btnMODIFICARM
            // 
            this.btnMODIFICARM.BackColor = System.Drawing.Color.White;
            this.btnMODIFICARM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMODIFICARM.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.btnMODIFICARM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMODIFICARM.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMODIFICARM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.btnMODIFICARM.Location = new System.Drawing.Point(495, 398);
            this.btnMODIFICARM.Name = "btnMODIFICARM";
            this.btnMODIFICARM.Size = new System.Drawing.Size(130, 44);
            this.btnMODIFICARM.TabIndex = 10;
            this.btnMODIFICARM.Text = "MODIFICAR";
            this.btnMODIFICARM.UseVisualStyleBackColor = false;
            this.btnMODIFICARM.Click += new System.EventHandler(this.btnMODIFICARM_Click);
            // 
            // tnGuardar
            // 
            this.tnGuardar.BackColor = System.Drawing.Color.White;
            this.tnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.tnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tnGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.tnGuardar.Location = new System.Drawing.Point(331, 398);
            this.tnGuardar.Name = "tnGuardar";
            this.tnGuardar.Size = new System.Drawing.Size(130, 44);
            this.tnGuardar.TabIndex = 11;
            this.tnGuardar.Text = "GUARDAR";
            this.tnGuardar.UseVisualStyleBackColor = false;
            this.tnGuardar.Click += new System.EventHandler(this.tnGuardar_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblResultadosGeneral);
            this.panel1.Controls.Add(this.txtBuscarGeneral);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Location = new System.Drawing.Point(12, 668);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(998, 111);
            this.panel1.TabIndex = 12;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(92)))));
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(998, 38);
            this.label2.TabIndex = 0;
            this.label2.Text = "CRITERIOS DE BÚSQUEDA";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblResultadosGeneral
            // 
            this.lblResultadosGeneral.AutoSize = true;
            this.lblResultadosGeneral.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultadosGeneral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblResultadosGeneral.Location = new System.Drawing.Point(18, 50);
            this.lblResultadosGeneral.Name = "lblResultadosGeneral";
            this.lblResultadosGeneral.Size = new System.Drawing.Size(148, 15);
            this.lblResultadosGeneral.TabIndex = 1;
            this.lblResultadosGeneral.Text = "NOMBRE, APELLIDO  O CI";
            // 
            // txtBuscarGeneral
            // 
            this.txtBuscarGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtBuscarGeneral.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscarGeneral.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarGeneral.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtBuscarGeneral.Location = new System.Drawing.Point(20, 72);
            this.txtBuscarGeneral.MaxLength = 100;
            this.txtBuscarGeneral.Name = "txtBuscarGeneral";
            this.txtBuscarGeneral.Size = new System.Drawing.Size(400, 26);
            this.txtBuscarGeneral.TabIndex = 2;
            this.txtBuscarGeneral.TextChanged += new System.EventHandler(this.txtBuscarGeneral_TextChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(600, 64);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 38);
            this.button1.TabIndex = 5;
            this.button1.Text = "BUSCAR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.button2.Location = new System.Drawing.Point(771, 63);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(130, 38);
            this.button2.TabIndex = 6;
            this.button2.Text = "LIMPIAR";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // dgvMenoresGeneral
            // 
            this.dgvMenoresGeneral.AllowUserToAddRows = false;
            this.dgvMenoresGeneral.AllowUserToDeleteRows = false;
            this.dgvMenoresGeneral.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMenoresGeneral.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMenoresGeneral.BackgroundColor = System.Drawing.Color.White;
            this.dgvMenoresGeneral.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenoresGeneral.Location = new System.Drawing.Point(12, 785);
            this.dgvMenoresGeneral.MultiSelect = false;
            this.dgvMenoresGeneral.Name = "dgvMenoresGeneral";
            this.dgvMenoresGeneral.ReadOnly = true;
            this.dgvMenoresGeneral.RowHeadersVisible = false;
            this.dgvMenoresGeneral.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenoresGeneral.Size = new System.Drawing.Size(1002, 192);
            this.dgvMenoresGeneral.TabIndex = 13;
            this.dgvMenoresGeneral.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMenoresGeneral_CellContentClick);
            // 
            // FrmMenorDesaparecido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(246)))));
            this.BackgroundImage = global::SIRAT.Properties.Resources.WhatsApp_Image_2026_11_26_at_04_23_20__1_;
            this.ClientSize = new System.Drawing.Size(1077, 749);
            this.Controls.Add(this.dgvMenoresGeneral);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tnGuardar);
            this.Controls.Add(this.btnMODIFICARM);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.rbNoTieneDiscapacidad);
            this.Controls.Add(this.rbTieneDiscapacidad);
            this.Controls.Add(this.pnlDatosMenor);
            this.Controls.Add(this.pnlDatosDiscapacidad);
            this.Controls.Add(this.btnEliminarM);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.lblEspacio);
            this.Name = "FrmMenorDesaparecido";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro de menor desaparecido";
            this.Load += new System.EventHandler(this.FrmMenorDesaparecido_Load);
            this.pnlDatosMenor.ResumeLayout(false);
            this.pnlDatosMenor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMenor)).EndInit();
            this.pnlDatosDiscapacidad.ResumeLayout(false);
            this.pnlDatosDiscapacidad.PerformLayout();
            this.pnlDiscapacidad.ResumeLayout(false);
            this.pnlDiscapacidad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscapacidadesMenor)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenoresGeneral)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlDatosMenor;
        private System.Windows.Forms.Label lblHeaderDatos;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.Label lblApellidoP;
        private System.Windows.Forms.TextBox txtApellidoP;
        private System.Windows.Forms.Label lblApellidoM;
        private System.Windows.Forms.TextBox txtApellidoM;
        private System.Windows.Forms.Label lblCI;
        private System.Windows.Forms.TextBox txtCI;
        private System.Windows.Forms.Label lblFechaNac;
        private System.Windows.Forms.DateTimePicker dtime;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.ComboBox cmbSexo;
        private System.Windows.Forms.Label lblNacionalidad;
        private System.Windows.Forms.TextBox txtNacionalidad;
        private System.Windows.Forms.Label lblEstatura;
        private System.Windows.Forms.TextBox txtEstatura;
        private System.Windows.Forms.Label lblFechaDesap;
        private System.Windows.Forms.DateTimePicker dtpFechaDesaparicion;
        private System.Windows.Forms.Label lblNumeroCaso;
        private System.Windows.Forms.TextBox txtNumeroCaso;
        private System.Windows.Forms.Label lblSenas;
        private System.Windows.Forms.TextBox txtSeñas;
        private System.Windows.Forms.PictureBox picMenor;
        private System.Windows.Forms.Button btnFoto;
        private System.Windows.Forms.Panel pnlDatosDiscapacidad;
        private System.Windows.Forms.Label lblHeaderDiscapacidad;
        private System.Windows.Forms.Label lblConteo;
        private System.Windows.Forms.RadioButton rbTieneDiscapacidad;
        private System.Windows.Forms.RadioButton rbNoTieneDiscapacidad;
        private System.Windows.Forms.Panel pnlDiscapacidad;
        private System.Windows.Forms.Label lblIDDiscapacidad;
        private System.Windows.Forms.ComboBox cmbIDDiscapacidad;
        private System.Windows.Forms.Label lblNombreDiscapacidad;
        private System.Windows.Forms.TextBox txtNombreDiscapacidad;
        private System.Windows.Forms.Label lblDescripcionDiscapacidad;
        private System.Windows.Forms.RichTextBox rtbDescripcionDiscapacidad;
        private System.Windows.Forms.Button btnAgregarDiscapacidad;
        private System.Windows.Forms.DataGridView dgvDiscapacidadesMenor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscDescripcion;
        private System.Windows.Forms.DataGridViewButtonColumn colDiscQuitar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminarM;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblEspacio;
        private System.Windows.Forms.Button btnMODIFICARM;
        private System.Windows.Forms.Button tnGuardar;
        private System.Windows.Forms.TextBox textEdad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblResultadosGeneral;
        private System.Windows.Forms.TextBox txtBuscarGeneral;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView dgvMenoresGeneral;
    }
}
