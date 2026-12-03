using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;


namespace SIRAT
{
    public partial class FrmReportes : Form
    {

        private DataTable tablaReporte;
        private string tituloReporte;
        private int filaReporte;
        private int paginaReporte;
        private string consultaMenores=
          "SELECT m.ID_Menor AS [Código], m.Nombres AS Nombres, " +
          "m.ApellidoP + ' ' + ISNULL(m.ApellidoM, '') AS Apellidos, m.Genero AS [Género], " +
          "CONVERT(VARCHAR(10), m.Fecha_Desaparicion, 103) AS [Desaparición], " +
          "c.Numero_Caso AS Caso, e.Nombre_Estado AS Estado " +
          "FROM M_DESAPARECIDO m " +
          "LEFT JOIN CASO c ON c.ID_Caso = m.ID_Caso " +
          "LEFT JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado ";
        private void IniciarImpresion(object sender, PrintEventArgs e)
        {
            filaReporte = 0;
            paginaReporte = 1;
        }

        public FrmReportes()
        {
            InitializeComponent();
        }
        private void DibujarReporte(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            int columnas = tablaReporte.Columns.Count;
            float ancho = (float)e.MarginBounds.Width / columnas;
            float alto = 35;
            using (Font titulo = new Font("Arial", 16, FontStyle.Bold))
            using (Font normal = new Font("Arial", 9))
            using (Font negrita = new Font("Arial", 9, FontStyle.Bold))
            using (StringFormat formato = new StringFormat())
            {
                formato.Trimming = StringTrimming.EllipsisCharacter;
                g.DrawString("SIRAT Sistema Regitro y Alerta Temprana", titulo, Brushes.DarkBlue, x, y); y += 35;
                g.DrawString(tituloReporte, negrita, Brushes.Black, x, y); y += 25;
                g.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"),
                    normal, Brushes.Black, x, y); y += 25;

                for (int j = 0; j < columnas; j++)
                {
                    float px = x + j * ancho;
                    g.FillRectangle(Brushes.LightBlue, px, y, ancho, alto);
                    g.DrawRectangle(Pens.Gray, px, y, ancho, alto);
                    g.DrawString(tablaReporte.Columns[j].ColumnName,
                        negrita, Brushes.Black,
                        new RectangleF(px + 3, y + 3, ancho - 6, alto - 6),
                        formato);
                }
                y += alto;
            
                    while (filaReporte < tablaReporte.Rows.Count &&      
                    y + alto <= e.MarginBounds.Bottom - 45)       
                {           
                    for (int j = 0; j < columnas; j++)        
                    {         
                        float px = x + j * ancho;          
                        g.DrawRectangle(Pens.Gray, px, y, ancho, alto);      
                        
                        g.DrawString(tablaReporte.Rows[filaReporte][j].ToString(),       
                            normal, Brushes.Black,          
                            new RectangleF(px + 3, y + 3, ancho - 6, alto - 6),   
                            formato);         
                    }        
                    y += alto;    
                    filaReporte++; 
                }        
                g.DrawString("Total de registros: " + tablaReporte.Rows.Count,     
                    normal, Brushes.Black, x, e.MarginBounds.Bottom - 35);   
                g.DrawString("Página: " + paginaReporte, 
                    normal, Brushes.Black,                
                    x, e.MarginBounds.Bottom - 18);    
            }     e.HasMorePages = filaReporte < tablaReporte.Rows.Count; 
            paginaReporte++; 
        }
        private void CargarResponsables()
        {

        }
        private void CargarCasosResueltos()
        {

        }
        private void cmbResponsable_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {

        }



        private void btnImprimir_Click(object sender, EventArgs e)
        { }



        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void btnVolvermenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void cmbCasoResuelto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void btnGuardarCondicion_Click(object sender, EventArgs e)
        {
        }


        private void dgvResumen_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }

        private void dgvGrupoEtario_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            CargarEstados();
            if (cmbEstado.Items.Count > 0)cmbEstado.SelectedIndex = 0;
            
        }
        private void CargarEstados()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Nombre_Estado FROM ESTADO_CASO ORDER BY ID_Estado", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                con.Close();

                cmbEstado.Items.Clear();
                foreach (DataRow fila in dt.Rows)
                    cmbEstado.Items.Add(fila["Nombre_Estado"].ToString());

                if (cmbEstado.Items.Count == 0)
                    MessageBox.Show("La tabla ESTADO_CASO está vacía.");
                else
                    cmbEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error al cargar estados: " + ex.Message);
            }
        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            cmbEstado.SelectedIndex = -1;
            dgvReporte.DataSource = null;
            tablaReporte = null;
        }

        private void btnVolvermenu_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImprimir_Click_1(object sender, EventArgs e)
        {
            if (tablaReporte == null || tablaReporte.Rows.Count == 0)
            {
                MessageBox.Show("Primero genere un reporte con datos");
                return;
            }
            using (PrintDocument documento = new PrintDocument())
            {
                documento.DocumentName = tituloReporte;
                documento.DefaultPageSettings.Landscape = true;
                documento.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                documento.BeginPrint += IniciarImpresion;
                {
                    filaReporte = 0; paginaReporte = 1;
                };
                documento.PrintPage += DibujarReporte;
                using (PrintPreviewDialog vista = new PrintPreviewDialog())
                {
                    vista.Document = documento;
                    vista.Width = 1000; vista.Height = 700;
                    vista.ShowDialog();
                }
                using (PrintDialog imprimir = new PrintDialog())
                {
                    imprimir.Document = documento;
                    if (imprimir.ShowDialog() == DialogResult.OK)
                        documento.Print();
                }
            }
        }
        private void GenerarReporte(string sql, string titulo, SqlParameter parametro = null)
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                if (parametro != null)
                {
                    cmd.Parameters.Add(parametro);
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                tablaReporte = new DataTable();
                da.Fill(tablaReporte);
                con.Close();
                dgvReporte.DataSource = tablaReporte;
                tituloReporte = titulo;
            }
            catch (Exception ex)
            {
                con.Close();
                tablaReporte = null;
                dgvReporte.DataSource = null;
                MessageBox.Show("Error: " + ex.Message);
            }
        }
       

        private void dgvReporte_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReporteGeneral_Click(object sender, EventArgs e)
        {
            GenerarReporte(consultaMenores + "ORDER BY m.ApellidoP",
                   "LISTADO GENERAL DE MENORES DESAPARECIDOS");

        }

        private void btnReporteEstado_Click(object sender, EventArgs e)
        {
            if (cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un estado");
                return;
            }
            string estado = cmbEstado.Text;
            string sql = consultaMenores + "WHERE e.Nombre_Estado = @estado ORDER BY m.ApellidoP";
            SqlParameter parametro = new SqlParameter("@estado", SqlDbType.VarChar, 50);
            parametro.Value = estado;
            GenerarReporte(sql, "MENORES CON CASO EN ESTADO: " + estado, parametro);
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            string sql = "SELECT e.Nombre_Estado AS Estado, COUNT(*) AS [Cantidad de menores] " +
                 "FROM M_DESAPARECIDO m " +
                 "INNER JOIN CASO c ON c.ID_Caso = m.ID_Caso " +
                 "INNER JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado " +
                 "GROUP BY e.Nombre_Estado ORDER BY e.Nombre_Estado";
            GenerarReporte(sql, "CANTIDAD DE MENORES POR ESTADO DEL CASO");
        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}

