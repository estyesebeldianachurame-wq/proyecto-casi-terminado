namespace SIRAT
{
    partial class FrmCaso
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
            this.pnlDatos = new System.Windows.Forms.Panel();
            this.lblHeaderDatos = new System.Windows.Forms.Label();
            this.lblModo = new System.Windows.Forms.Label();
            this.lblNumeroCaso = new System.Windows.Forms.Label();
            this.txtNumeroCaso = new System.Windows.Forms.TextBox();
            this.lblMenor = new System.Windows.Forms.Label();
            this.cmbMenor = new System.Windows.Forms.ComboBox();
            this.lblDenunciante = new System.Windows.Forms.Label();
            this.cmbDenunciante = new System.Windows.Forms.ComboBox();
            this.lblFechaDenuncia = new System.Windows.Forms.Label();
            this.dtpFechaDenuncia = new System.Windows.Forms.DateTimePicker();
            this.lblFechaDesap = new System.Windows.Forms.Label();
            this.dtpFechaDesaparicion = new System.Windows.Forms.DateTimePicker();
            this.lblDepartamento = new System.Windows.Forms.Label();
            this.cmbDepartamento = new System.Windows.Forms.ComboBox();
            this.lblLugar = new System.Windows.Forms.Label();
            this.txtLugar = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblEncargado = new System.Windows.Forms.Label();
            this.cmbEncargado = new System.Windows.Forms.ComboBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.rtbDescripcion = new System.Windows.Forms.RichTextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.pnlLista = new System.Windows.Forms.Panel();
            this.lblHeaderLista = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblFiltro = new System.Windows.Forms.Label();
            this.cmbFiltro = new System.Windows.Forms.ComboBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dgvCasos = new System.Windows.Forms.DataGridView();
            this.lblEspacio = new System.Windows.Forms.Label();
            this.btnModificar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlDatos.SuspendLayout();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.lblTitulo.Location = new System.Drawing.Point(24, 38);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(265, 37);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "REGISTRO DE CASO";
            // 
            // pnlDatos
            // 
            this.pnlDatos.BackColor = System.Drawing.Color.White;
            this.pnlDatos.Controls.Add(this.lblHeaderDatos);
            this.pnlDatos.Controls.Add(this.lblModo);
            this.pnlDatos.Controls.Add(this.lblNumeroCaso);
            this.pnlDatos.Controls.Add(this.txtNumeroCaso);
            this.pnlDatos.Controls.Add(this.lblMenor);
            this.pnlDatos.Controls.Add(this.cmbMenor);
            this.pnlDatos.Controls.Add(this.lblDenunciante);
            this.pnlDatos.Controls.Add(this.cmbDenunciante);
            this.pnlDatos.Controls.Add(this.lblFechaDenuncia);
            this.pnlDatos.Controls.Add(this.dtpFechaDenuncia);
            this.pnlDatos.Controls.Add(this.lblFechaDesap);
            this.pnlDatos.Controls.Add(this.dtpFechaDesaparicion);
            this.pnlDatos.Controls.Add(this.lblDepartamento);
            this.pnlDatos.Controls.Add(this.cmbDepartamento);
            this.pnlDatos.Controls.Add(this.lblLugar);
            this.pnlDatos.Controls.Add(this.txtLugar);
            this.pnlDatos.Controls.Add(this.lblEstado);
            this.pnlDatos.Controls.Add(this.cmbEstado);
            this.pnlDatos.Controls.Add(this.lblEncargado);
            this.pnlDatos.Controls.Add(this.cmbEncargado);
            this.pnlDatos.Controls.Add(this.lblDescripcion);
            this.pnlDatos.Controls.Add(this.rtbDescripcion);
            this.pnlDatos.Location = new System.Drawing.Point(28, 92);
            this.pnlDatos.Name = "pnlDatos";
            this.pnlDatos.Size = new System.Drawing.Size(1000, 426);
            this.pnlDatos.TabIndex = 2;
            this.pnlDatos.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDatos_Paint);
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
            this.lblHeaderDatos.Size = new System.Drawing.Size(1000, 38);
            this.lblHeaderDatos.TabIndex = 0;
            this.lblHeaderDatos.Text = "DATOS DEL CASO";
            this.lblHeaderDatos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // lblNumeroCaso
            // 
            this.lblNumeroCaso.AutoSize = true;
            this.lblNumeroCaso.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroCaso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblNumeroCaso.Location = new System.Drawing.Point(18, 52);
            this.lblNumeroCaso.Name = "lblNumeroCaso";
            this.lblNumeroCaso.Size = new System.Drawing.Size(111, 15);
            this.lblNumeroCaso.TabIndex = 2;
            this.lblNumeroCaso.Text = "NÚMERO DE CASO";
            // 
            // txtNumeroCaso
            // 
            this.txtNumeroCaso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.txtNumeroCaso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNumeroCaso.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeroCaso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtNumeroCaso.Location = new System.Drawing.Point(20, 74);
            this.txtNumeroCaso.Name = "txtNumeroCaso";
            this.txtNumeroCaso.ReadOnly = true;
            this.txtNumeroCaso.Size = new System.Drawing.Size(300, 26);
            this.txtNumeroCaso.TabIndex = 3;
            this.txtNumeroCaso.TextChanged += new System.EventHandler(this.txtNumeroCaso_TextChanged);
            // 
            // lblMenor
            // 
            this.lblMenor.AutoSize = true;
            this.lblMenor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblMenor.Location = new System.Drawing.Point(348, 52);
            this.lblMenor.Name = "lblMenor";
            this.lblMenor.Size = new System.Drawing.Size(148, 15);
            this.lblMenor.TabIndex = 4;
            this.lblMenor.Text = "MENOR DESAPARECIDO *";
            // 
            // cmbMenor
            // 
            this.cmbMenor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbMenor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMenor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMenor.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMenor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbMenor.FormattingEnabled = true;
            this.cmbMenor.Location = new System.Drawing.Point(350, 74);
            this.cmbMenor.Name = "cmbMenor";
            this.cmbMenor.Size = new System.Drawing.Size(630, 27);
            this.cmbMenor.TabIndex = 5;
            this.cmbMenor.SelectedIndexChanged += new System.EventHandler(this.cmbMenor_SelectedIndexChanged);
            // 
            // lblDenunciante
            // 
            this.lblDenunciante.AutoSize = true;
            this.lblDenunciante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDenunciante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblDenunciante.Location = new System.Drawing.Point(18, 116);
            this.lblDenunciante.Name = "lblDenunciante";
            this.lblDenunciante.Size = new System.Drawing.Size(161, 15);
            this.lblDenunciante.TabIndex = 6;
            this.lblDenunciante.Text = "DENUNCIANTE (REPORTA) *";
            // 
            // cmbDenunciante
            // 
            this.cmbDenunciante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbDenunciante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDenunciante.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDenunciante.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDenunciante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbDenunciante.FormattingEnabled = true;
            this.cmbDenunciante.Location = new System.Drawing.Point(20, 138);
            this.cmbDenunciante.Name = "cmbDenunciante";
            this.cmbDenunciante.Size = new System.Drawing.Size(630, 27);
            this.cmbDenunciante.TabIndex = 7;
            this.cmbDenunciante.SelectedIndexChanged += new System.EventHandler(this.cmbDenunciante_SelectedIndexChanged);
            // 
            // lblFechaDenuncia
            // 
            this.lblFechaDenuncia.AutoSize = true;
            this.lblFechaDenuncia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaDenuncia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblFechaDenuncia.Location = new System.Drawing.Point(678, 116);
            this.lblFechaDenuncia.Name = "lblFechaDenuncia";
            this.lblFechaDenuncia.Size = new System.Drawing.Size(133, 15);
            this.lblFechaDenuncia.TabIndex = 8;
            this.lblFechaDenuncia.Text = "FECHA DE DENUNCIA *";
            // 
            // dtpFechaDenuncia
            // 
            this.dtpFechaDenuncia.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaDenuncia.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDenuncia.Location = new System.Drawing.Point(680, 138);
            this.dtpFechaDenuncia.Name = "dtpFechaDenuncia";
            this.dtpFechaDenuncia.Size = new System.Drawing.Size(300, 26);
            this.dtpFechaDenuncia.TabIndex = 9;
            this.dtpFechaDenuncia.ValueChanged += new System.EventHandler(this.dtpFechaDenuncia_ValueChanged);
            // 
            // lblFechaDesap
            // 
            this.lblFechaDesap.AutoSize = true;
            this.lblFechaDesap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaDesap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblFechaDesap.Location = new System.Drawing.Point(18, 180);
            this.lblFechaDesap.Name = "lblFechaDesap";
            this.lblFechaDesap.Size = new System.Drawing.Size(157, 15);
            this.lblFechaDesap.TabIndex = 10;
            this.lblFechaDesap.Text = "FECHA DE DESAPARICIÓN *";
            // 
            // dtpFechaDesaparicion
            // 
            this.dtpFechaDesaparicion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaDesaparicion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaDesaparicion.Location = new System.Drawing.Point(20, 202);
            this.dtpFechaDesaparicion.Name = "dtpFechaDesaparicion";
            this.dtpFechaDesaparicion.Size = new System.Drawing.Size(300, 26);
            this.dtpFechaDesaparicion.TabIndex = 11;
            this.dtpFechaDesaparicion.ValueChanged += new System.EventHandler(this.dtpFechaDesaparicion_ValueChanged);
            // 
            // lblDepartamento
            // 
            this.lblDepartamento.AutoSize = true;
            this.lblDepartamento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartamento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblDepartamento.Location = new System.Drawing.Point(348, 180);
            this.lblDepartamento.Name = "lblDepartamento";
            this.lblDepartamento.Size = new System.Drawing.Size(58, 15);
            this.lblDepartamento.TabIndex = 12;
            this.lblDepartamento.Text = "CIUDAD*";
            // 
            // cmbDepartamento
            // 
            this.cmbDepartamento.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbDepartamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartamento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDepartamento.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDepartamento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbDepartamento.FormattingEnabled = true;
            this.cmbDepartamento.Items.AddRange(new object[] {
            "LA PAZ",
            "EL ALTO"});
            this.cmbDepartamento.Location = new System.Drawing.Point(350, 202);
            this.cmbDepartamento.Name = "cmbDepartamento";
            this.cmbDepartamento.Size = new System.Drawing.Size(300, 27);
            this.cmbDepartamento.TabIndex = 13;
            // 
            // lblLugar
            // 
            this.lblLugar.AutoSize = true;
            this.lblLugar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLugar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblLugar.Location = new System.Drawing.Point(678, 180);
            this.lblLugar.Name = "lblLugar";
            this.lblLugar.Size = new System.Drawing.Size(161, 15);
            this.lblLugar.TabIndex = 14;
            this.lblLugar.Text = "LUGAR DE DESAPARICIÓN *";
            // 
            // txtLugar
            // 
            this.txtLugar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtLugar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLugar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLugar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtLugar.Location = new System.Drawing.Point(680, 202);
            this.txtLugar.MaxLength = 120;
            this.txtLugar.Name = "txtLugar";
            this.txtLugar.Size = new System.Drawing.Size(300, 26);
            this.txtLugar.TabIndex = 15;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblEstado.Location = new System.Drawing.Point(18, 244);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(60, 15);
            this.lblEstado.TabIndex = 16;
            this.lblEstado.Text = "ESTADO *";
            // 
            // cmbEstado
            // 
            this.cmbEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
            "En_investigacion",
            "Resuelto",
            "Cerrado",
            "Archivado"});
            this.cmbEstado.Location = new System.Drawing.Point(20, 266);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(300, 27);
            this.cmbEstado.TabIndex = 17;
            // 
            // lblEncargado
            // 
            this.lblEncargado.AutoSize = true;
            this.lblEncargado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEncargado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblEncargado.Location = new System.Drawing.Point(678, 244);
            this.lblEncargado.Name = "lblEncargado";
            this.lblEncargado.Size = new System.Drawing.Size(151, 15);
            this.lblEncargado.TabIndex = 20;
            this.lblEncargado.Text = "PERSONAL ENCARGADO *";
            // 
            // cmbEncargado
            // 
            this.cmbEncargado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbEncargado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEncargado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEncargado.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEncargado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbEncargado.FormattingEnabled = true;
            this.cmbEncargado.Items.AddRange(new object[] {
            "Investigador",
            "Administrasdor"});
            this.cmbEncargado.Location = new System.Drawing.Point(680, 266);
            this.cmbEncargado.Name = "cmbEncargado";
            this.cmbEncargado.Size = new System.Drawing.Size(300, 27);
            this.cmbEncargado.TabIndex = 21;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblDescripcion.Location = new System.Drawing.Point(18, 308);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(177, 15);
            this.lblDescripcion.TabIndex = 22;
            this.lblDescripcion.Text = "DESCRIPCIÓN DE LOS HECHOS";
            // 
            // rtbDescripcion
            // 
            this.rtbDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbDescripcion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.rtbDescripcion.Location = new System.Drawing.Point(20, 330);
            this.rtbDescripcion.MaxLength = 1000;
            this.rtbDescripcion.Name = "rtbDescripcion";
            this.rtbDescripcion.Size = new System.Drawing.Size(960, 80);
            this.rtbDescripcion.TabIndex = 23;
            this.rtbDescripcion.Text = "";
            this.rtbDescripcion.TextChanged += new System.EventHandler(this.rtbDescripcion_TextChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(49, 534);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(130, 44);
            this.btnGuardar.TabIndex = 3;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.White;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.btnEliminar.Location = new System.Drawing.Point(277, 534);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(130, 44);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.btnLimpiar.Location = new System.Drawing.Point(483, 534);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 44);
            this.btnLimpiar.TabIndex = 5;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // pnlLista
            // 
            this.pnlLista.BackColor = System.Drawing.Color.White;
            this.pnlLista.Controls.Add(this.lblHeaderLista);
            this.pnlLista.Controls.Add(this.lblBuscar);
            this.pnlLista.Controls.Add(this.txtBuscar);
            this.pnlLista.Controls.Add(this.lblFiltro);
            this.pnlLista.Controls.Add(this.cmbFiltro);
            this.pnlLista.Controls.Add(this.lblTotal);
            this.pnlLista.Controls.Add(this.dgvCasos);
            this.pnlLista.Location = new System.Drawing.Point(28, 598);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Size = new System.Drawing.Size(1000, 410);
            this.pnlLista.TabIndex = 7;
            // 
            // lblHeaderLista
            // 
            this.lblHeaderLista.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(92)))));
            this.lblHeaderLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderLista.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderLista.ForeColor = System.Drawing.Color.White;
            this.lblHeaderLista.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderLista.Name = "lblHeaderLista";
            this.lblHeaderLista.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblHeaderLista.Size = new System.Drawing.Size(1000, 38);
            this.lblHeaderLista.TabIndex = 0;
            this.lblHeaderLista.Text = "LISTA DE CASOS";
            this.lblHeaderLista.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblBuscar.Location = new System.Drawing.Point(18, 50);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(54, 15);
            this.lblBuscar.TabIndex = 1;
            this.lblBuscar.Text = "BUSCAR";
            // 
            // txtBuscar
            // 
            this.txtBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.txtBuscar.Location = new System.Drawing.Point(20, 72);
            this.txtBuscar.MaxLength = 100;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(400, 26);
            this.txtBuscar.TabIndex = 2;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblFiltro
            // 
            this.lblFiltro.AutoSize = true;
            this.lblFiltro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblFiltro.Location = new System.Drawing.Point(438, 50);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(52, 15);
            this.lblFiltro.TabIndex = 3;
            this.lblFiltro.Text = "ESTADO";
            // 
            // cmbFiltro
            // 
            this.cmbFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFiltro.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.cmbFiltro.FormattingEnabled = true;
            this.cmbFiltro.Items.AddRange(new object[] {
            "Todos",
            "En_investigacion",
            "Resuelto",
            "Cerrado",
            "Archivado"});
            this.cmbFiltro.Location = new System.Drawing.Point(440, 72);
            this.cmbFiltro.Name = "cmbFiltro";
            this.cmbFiltro.Size = new System.Drawing.Size(220, 27);
            this.cmbFiltro.TabIndex = 4;
            this.cmbFiltro.SelectedIndexChanged += new System.EventHandler(this.cmbFiltro_SelectedIndexChanged);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblTotal.Location = new System.Drawing.Point(690, 76);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(0, 17);
            this.lblTotal.TabIndex = 5;
            // 
            // dgvCasos
            // 
            this.dgvCasos.AllowUserToAddRows = false;
            this.dgvCasos.AllowUserToDeleteRows = false;
            this.dgvCasos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCasos.BackgroundColor = System.Drawing.Color.White;
            this.dgvCasos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCasos.Location = new System.Drawing.Point(20, 116);
            this.dgvCasos.MultiSelect = false;
            this.dgvCasos.Name = "dgvCasos";
            this.dgvCasos.ReadOnly = true;
            this.dgvCasos.RowHeadersVisible = false;
            this.dgvCasos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCasos.Size = new System.Drawing.Size(960, 278);
            this.dgvCasos.TabIndex = 6;
            this.dgvCasos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCasos_CellClick);
            this.dgvCasos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCasos_CellContentClick);
            // 
            // lblEspacio
            // 
            this.lblEspacio.Location = new System.Drawing.Point(28, 1018);
            this.lblEspacio.Name = "lblEspacio";
            this.lblEspacio.Size = new System.Drawing.Size(10, 20);
            this.lblEspacio.TabIndex = 8;
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.White;
            this.btnModificar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModificar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.btnModificar.Location = new System.Drawing.Point(667, 534);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(130, 44);
            this.btnModificar.TabIndex = 9;
            this.btnModificar.Text = "MODIFICAR";
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click_1);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(855, 534);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 44);
            this.button1.TabIndex = 10;
            this.button1.Text = "IMPRIMIR";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // FrmCaso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(246)))));
            this.BackgroundImage = global::SIRAT.Properties.Resources.WhatsApp_Image_2026_11_26_at_04_231;
            this.ClientSize = new System.Drawing.Size(1077, 700);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pnlDatos);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.lblEspacio);
            this.Name = "FrmCaso";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Caso";
            this.Load += new System.EventHandler(this.FrmCaso_Load);
            this.pnlDatos.ResumeLayout(false);
            this.pnlDatos.PerformLayout();
            this.pnlLista.ResumeLayout(false);
            this.pnlLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlDatos;
        private System.Windows.Forms.Label lblHeaderDatos;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblNumeroCaso;
        private System.Windows.Forms.TextBox txtNumeroCaso;
        private System.Windows.Forms.Label lblMenor;
        private System.Windows.Forms.ComboBox cmbMenor;
        private System.Windows.Forms.Label lblDenunciante;
        private System.Windows.Forms.ComboBox cmbDenunciante;
        private System.Windows.Forms.Label lblFechaDenuncia;
        private System.Windows.Forms.DateTimePicker dtpFechaDenuncia;
        private System.Windows.Forms.Label lblFechaDesap;
        private System.Windows.Forms.DateTimePicker dtpFechaDesaparicion;
        private System.Windows.Forms.Label lblDepartamento;
        private System.Windows.Forms.ComboBox cmbDepartamento;
        private System.Windows.Forms.Label lblLugar;
        private System.Windows.Forms.TextBox txtLugar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblEncargado;
        private System.Windows.Forms.ComboBox cmbEncargado;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.RichTextBox rtbDescripcion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.Label lblHeaderLista;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cmbFiltro;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DataGridView dgvCasos;
        private System.Windows.Forms.Label lblEspacio;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button button1;
    }
}
