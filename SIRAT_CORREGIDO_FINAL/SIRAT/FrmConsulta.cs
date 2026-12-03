using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmConsulta : Form
    {
        public FrmConsulta()
        {
            InitializeComponent();
        }
        
        
        private void BuscarDiscapacidad()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT m.ID_Menor AS ID, m.Nombres, m.Apellido_P + ' ' + ISNULL(m.Apellido_M, '') AS Apellidos, " +
                             "DATEDIFF(YEAR, m.Fecha_Nacimiento, GETDATE()) AS Edad, m.Genero, " +
                             "d.Tipo, d.Nombre_Discapacidad AS Discapacidad, m.Fecha_Desaparicion AS FechaDesap, c.Numero_Caso AS Caso " +
                             "FROM M_DESAPARECIDO m " +
                             "JOIN DETALLE_DISCAPACIDAD dd ON dd.ID_Menor = m.ID_Menor " +
                             "JOIN DISCAPACIDAD d ON d.ID_Discapacidad = dd.ID_Discapacidad " +
                             "LEFT JOIN CASO c ON c.ID_Caso = m.ID_Caso " +
                             "WHERE (m.Nombres LIKE @buscar OR m.Apellido_P LIKE @buscar OR d.Nombre_Discapacidad LIKE @buscar) " +
                             "AND (@tipo = 'Todas' OR d.Tipo = @tipo)";
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

         
                lblResultados.Text = tabla.Rows.Count + " resultados";
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void BuscarGeneral()
        {
            

        }
        private void AbrirMenor(string idMenor)
        {
            if (this.ParentForm == null)
            {
                return;
            }

            FrmMenu menu = (FrmMenu)this.ParentForm;
            menu.AbrirMenor(idMenor);

        }
        private void txtBuscarMenor_TextChanged(object sender, EventArgs e)
        {
            BuscarDiscapacidad();
        }

        private void cmbFiltroDiscapacidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            BuscarDiscapacidad();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarDiscapacidad();
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
           
            BuscarDiscapacidad();
        }
        private void dgvMenoresDiscapacidad_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

          
        }
        private void txtBuscarGeneral_TextChanged(object sender, EventArgs e)
        {
            BuscarGeneral();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BuscarGeneral();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void dgvMenoresGeneral_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void lblHeaderFiltros_Click(object sender, EventArgs e)
        {
        }

        private void dgvMenoresDiscapacidad_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvMenoresGeneral_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
