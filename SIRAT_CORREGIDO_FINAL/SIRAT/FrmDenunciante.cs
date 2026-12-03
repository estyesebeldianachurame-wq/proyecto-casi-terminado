using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmDenunciante : Form
    {
        private DataTable tablaReporte; 
        private string tituloReporte;
        private int filaReporte; 
      
        public FrmDenunciante()
        {
            InitializeComponent();
        }
        private void FrmDenunciante_Load(object sender, EventArgs e)
        {
            lblModo.BringToFront();
            if (Sesion.Rol == "ADMINISTRADOR")
            {
                btnModificar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            else
            {
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
            }
          
        
            CargarDenunciantes();
        }
      
        private bool EsNumero(string texto)
        {
            if (texto == "")
            {
                return false;
            }

            foreach (char letra in texto)
            {
                if (!char.IsDigit(letra))
                {
                    return false;
                }
            }

            return true;
        }
        private bool DatosCorrectos()
        {
            if (txtNombres.Text.Trim() == "" || txtApellidoP.Text.Trim() == "" || cmbParentesco.SelectedIndex == -1)
            {
                MessageBox.Show("Complete nombres, apellido paterno y parentesco");
                return false;
            }

            if (!EsNumero(txtCI.Text.Trim()))
            {
                MessageBox.Show("El CI debe ser un número");
                return false;
            }

            if (!EsNumero(txtTelefono.Text.Trim()))
            {
                MessageBox.Show("El teléfono debe ser un número");
                return false;
            }

            return true;
        }
        private void CargarDenunciantes()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT ID_Denunciante AS ID, Nombres AS Nombres, " +
                             "ApellidoP + ' ' + ISNULL(ApellidoM, '') AS Apellidos, " +
                             "CI, Telefono, Vinculo AS Parentesco FROM DENUNCIANTE " +
                             "WHERE Nombres LIKE @buscar OR ApellidoP LIKE @buscar OR CI LIKE @buscar";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@buscar", "%" + txtBuscar.Text.Trim() + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

                dgvDenunciantes.DataSource = tabla;
                lblTotal.Text = tabla.Rows.Count + " denunciantes";
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!DatosCorrectos())
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmdId = new SqlCommand("SELECT ISNULL(MAX(ID_Denunciante), 0) + 1 FROM DENUNCIANTE", con);
                int idDenunciante = Convert.ToInt32(cmdId.ExecuteScalar());

                string sql = "INSERT INTO DENUNCIANTE (ID_Denunciante, Nombres, ApellidoP, ApellidoM, CI, Telefono, Vinculo) " +
                             "VALUES (@id, @nombres, @paterno, @materno, @ci, @telefono, @vinculo)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idDenunciante);
                cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
                cmd.Parameters.AddWithValue("@paterno", txtApellidoP.Text.Trim());
                cmd.Parameters.AddWithValue("@materno", txtApellidoM.Text.Trim());
                cmd.Parameters.AddWithValue("@ci", Convert.ToInt32(txtCI.Text.Trim()));
                cmd.Parameters.AddWithValue("@telefono", Convert.ToInt32(txtTelefono.Text.Trim()));
                cmd.Parameters.AddWithValue("@vinculo", cmbParentesco.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Denunciante guardado correctamente");
                CargarDenunciantes();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Seleccione un denunciante de la lista");
                return;
            }

            if (!DatosCorrectos())
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "UPDATE DENUNCIANTE SET Nombres = @nombres, ApellidoP = @paterno, ApellidoM = @materno, " +
                             "CI = @ci, Telefono = @telefono, Vinculo = @vinculo WHERE ID_Denunciante = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
                cmd.Parameters.AddWithValue("@paterno", txtApellidoP.Text.Trim());
                cmd.Parameters.AddWithValue("@materno", txtApellidoM.Text.Trim());
                cmd.Parameters.AddWithValue("@ci", Convert.ToInt32(txtCI.Text.Trim()));
                cmd.Parameters.AddWithValue("@telefono", Convert.ToInt32(txtTelefono.Text.Trim()));
                cmd.Parameters.AddWithValue("@vinculo", cmbParentesco.Text);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Denunciante modificado correctamente");
                CargarDenunciantes();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Seleccione un denunciante de la lista");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Eliminar este denunciante?", "Confirmar", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmdReporta = new SqlCommand("DELETE FROM REPORTA WHERE ID_Denunciante = @id", con);
                cmdReporta.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));
                cmdReporta.ExecuteNonQuery();

                SqlCommand cmd = new SqlCommand("DELETE FROM DENUNCIANTE WHERE ID_Denunciante = @id", con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Denunciante eliminado");
               
                CargarDenunciantes();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtNombres.Clear();
            txtApellidoP.Clear();
            txtApellidoM.Clear();
            txtCI.Clear();
            txtTelefono.Clear();
            cmbParentesco.SelectedIndex = -1;
            txtDireccion.Clear();
            lblModo.Text = "NUEVO REGISTRO";
            txtAlterno.Clear();
        }

        private void btnVolvermenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarDenunciantes();
        }
        private void dgvDenunciantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT ID_Denunciante, Nombres, ApellidoP, ApellidoM, CI, Telefono, Vinculo " +
                             "FROM DENUNCIANTE WHERE ID_Denunciante = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dgvDenunciantes.CurrentRow.Cells["colID"].Value));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                con.Close();

                if (tabla.Rows.Count > 0)
                {
                    DataRow fila = tabla.Rows[0];
                    txtID.Text = fila["ID_Denunciante"].ToString();
                    txtNombres.Text = fila["Nombres"].ToString();
                    txtApellidoP.Text = fila["ApellidoP"].ToString();
                    txtApellidoM.Text = fila["ApellidoM"].ToString();
                    txtCI.Text = fila["CI"].ToString();
                    txtTelefono.Text = fila["Telefono"].ToString();
                    cmbParentesco.Text = fila["Vinculo"].ToString();
                    lblModo.Text = "EDITANDO";
                }
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void GenerarReporte(string sql, string titulo, SqlParameter parametro = null) 
        {     try  
            {    
                using (SqlConnection cn = ConexionBD.Conectar())    
                using (SqlCommand cmd = new SqlCommand(sql, cn))        
                {         
                    if (parametro != null)        
                        cmd.Parameters.Add(parametro);       
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))        
                {                
                        tablaReporte = new DataTable();       
                        da.Fill(tablaReporte);            
                }
                    dgvDenunciantes.DataSource = tablaReporte;        
                        tituloReporte = titulo;        
                }    
            }   
            catch (Exception ex)  
            {        
                tablaReporte = null;
                dgvDenunciantes.DataSource = null;    
                MessageBox.Show("Error: " + ex.Message);  
            }
        } 
     
        private void pnlLista_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dgvDenunciantes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
