namespace SIRAT
{
    partial class FrmReportes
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
            this.lblDepartamento = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btnReporteGeneral = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblHeaderResumen = new System.Windows.Forms.Label();
            this.dgvReporte = new System.Windows.Forms.DataGridView();
            this.lblEspacio = new System.Windows.Forms.Label();
            this.btnReporteEstado = new System.Windows.Forms.Button();
            this.btnResumen = new System.Windows.Forms.Button();
            this.pnlDatos.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.lblTitulo.Location = new System.Drawing.Point(426, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(230, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "REPORTES SIRAT";
            // 
            // pnlDatos
            // 
            this.pnlDatos.BackColor = System.Drawing.Color.White;
            this.pnlDatos.Controls.Add(this.btnResumen);
            this.pnlDatos.Controls.Add(this.lblHeaderDatos);
            this.pnlDatos.Controls.Add(this.btnLimpiar);
            this.pnlDatos.Controls.Add(this.btnReporteEstado);
            this.pnlDatos.Controls.Add(this.lblDepartamento);
            this.pnlDatos.Controls.Add(this.cmbEstado);
            this.pnlDatos.Controls.Add(this.btnImprimir);
            this.pnlDatos.Controls.Add(this.btnReporteGeneral);
            this.pnlDatos.Location = new System.Drawing.Point(28, 92);
            this.pnlDatos.Name = "pnlDatos";
            this.pnlDatos.Size = new System.Drawing.Size(1000, 262);
            this.pnlDatos.TabIndex = 1;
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
            this.lblHeaderDatos.Text = "1. OPCIONES DEL REPORTE";
            this.lblHeaderDatos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDepartamento
            // 
            this.lblDepartamento.AutoSize = true;
            this.lblDepartamento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartamento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(107)))), ((int)(((byte)(128)))));
            this.lblDepartamento.Location = new System.Drawing.Point(20, 57);
            this.lblDepartamento.Name = "lblDepartamento";
            this.lblDepartamento.Size = new System.Drawing.Size(90, 15);
            this.lblDepartamento.TabIndex = 5;
            this.lblDepartamento.Text = "Estado del caso";
            // 
            // cmbEstado
            // 
            this.cmbEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(133, 51);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(190, 27);
            this.cmbEstado.TabIndex = 6;
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.cmbEstado_SelectedIndexChanged);
            // 
            // btnReporteGeneral
            // 
            this.btnReporteGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.btnReporteGeneral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReporteGeneral.FlatAppearance.BorderSize = 0;
            this.btnReporteGeneral.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReporteGeneral.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReporteGeneral.ForeColor = System.Drawing.Color.White;
            this.btnReporteGeneral.Location = new System.Drawing.Point(66, 133);
            this.btnReporteGeneral.Name = "btnReporteGeneral";
            this.btnReporteGeneral.Size = new System.Drawing.Size(150, 44);
            this.btnReporteGeneral.TabIndex = 2;
            this.btnReporteGeneral.Text = "REPORTE GENERAL";
            this.btnReporteGeneral.UseVisualStyleBackColor = false;
            this.btnReporteGeneral.Click += new System.EventHandler(this.btnReporteGeneral_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Location = new System.Drawing.Point(256, 133);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(180, 44);
            this.btnImprimir.TabIndex = 3;
            this.btnImprimir.Text = "IMPRIMIR / EXPORTAR PDF";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click_1);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(50)))), ((int)(((byte)(74)))));
            this.btnLimpiar.Location = new System.Drawing.Point(464, 133);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 44);
            this.btnLimpiar.TabIndex = 4;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click_1);
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.White;
            this.pnlResumen.Controls.Add(this.lblHeaderResumen);
            this.pnlResumen.Controls.Add(this.dgvReporte);
            this.pnlResumen.Location = new System.Drawing.Point(28, 430);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(1000, 585);
            this.pnlResumen.TabIndex = 6;
            // 
            // lblHeaderResumen
            // 
            this.lblHeaderResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(92)))));
            this.lblHeaderResumen.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderResumen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderResumen.ForeColor = System.Drawing.Color.White;
            this.lblHeaderResumen.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderResumen.Name = "lblHeaderResumen";
            this.lblHeaderResumen.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblHeaderResumen.Size = new System.Drawing.Size(1000, 38);
            this.lblHeaderResumen.TabIndex = 0;
            this.lblHeaderResumen.Text = "2. RESULTADO DEL REPORTE";
            this.lblHeaderResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvReporte
            // 
            this.dgvReporte.AllowUserToAddRows = false;
            this.dgvReporte.AllowUserToDeleteRows = false;
            this.dgvReporte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReporte.Location = new System.Drawing.Point(18, 70);
            this.dgvReporte.MultiSelect = false;
            this.dgvReporte.Name = "dgvReporte";
            this.dgvReporte.ReadOnly = true;
            this.dgvReporte.RowHeadersVisible = false;
            this.dgvReporte.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgvReporte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReporte.Size = new System.Drawing.Size(960, 469);
            this.dgvReporte.TabIndex = 3;
            this.dgvReporte.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReporte_CellContentClick);
            this.dgvReporte.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvGrupoEtario_DataBindingComplete);
            // 
            // lblEspacio
            // 
            this.lblEspacio.Location = new System.Drawing.Point(28, 1034);
            this.lblEspacio.Name = "lblEspacio";
            this.lblEspacio.Size = new System.Drawing.Size(10, 30);
            this.lblEspacio.TabIndex = 8;
            // 
            // btnReporteEstado
            // 
            this.btnReporteEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.btnReporteEstado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReporteEstado.FlatAppearance.BorderSize = 0;
            this.btnReporteEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReporteEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReporteEstado.ForeColor = System.Drawing.Color.White;
            this.btnReporteEstado.Location = new System.Drawing.Point(828, 133);
            this.btnReporteEstado.Name = "btnReporteEstado";
            this.btnReporteEstado.Size = new System.Drawing.Size(150, 44);
            this.btnReporteEstado.TabIndex = 9;
            this.btnReporteEstado.Text = "REPORTE ESTADO";
            this.btnReporteEstado.UseVisualStyleBackColor = false;
            this.btnReporteEstado.Click += new System.EventHandler(this.btnReporteEstado_Click);
            // 
            // btnResumen
            // 
            this.btnResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(127)))), ((int)(((byte)(184)))));
            this.btnResumen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResumen.FlatAppearance.BorderSize = 0;
            this.btnResumen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResumen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResumen.ForeColor = System.Drawing.Color.White;
            this.btnResumen.Location = new System.Drawing.Point(624, 133);
            this.btnResumen.Name = "btnResumen";
            this.btnResumen.Size = new System.Drawing.Size(150, 44);
            this.btnResumen.TabIndex = 10;
            this.btnResumen.Text = "RESUMEN";
            this.btnResumen.UseVisualStyleBackColor = false;
            this.btnResumen.Click += new System.EventHandler(this.btnResumen_Click);
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(246)))));
            this.BackgroundImage = global::SIRAT.Properties.Resources.WhatsApp_Image_2026_11_26_at_04_23_20;
            this.ClientSize = new System.Drawing.Size(1060, 700);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pnlDatos);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.lblEspacio);
            this.Name = "FrmReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reporte estadístico";
            this.Load += new System.EventHandler(this.FrmReportes_Load);
            this.pnlDatos.ResumeLayout(false);
            this.pnlDatos.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlDatos;
        private System.Windows.Forms.Label lblHeaderDatos;
        private System.Windows.Forms.Label lblDepartamento;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnReporteGeneral;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblHeaderResumen;
        private System.Windows.Forms.DataGridView dgvReporte;
        private System.Windows.Forms.Label lblEspacio;
        private System.Windows.Forms.Button btnReporteEstado;
        private System.Windows.Forms.Button btnResumen;
    }
}
