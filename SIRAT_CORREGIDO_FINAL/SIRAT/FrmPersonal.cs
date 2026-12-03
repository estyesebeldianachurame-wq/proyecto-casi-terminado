using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmPersonal : Form
    {
        public FrmPersonal()
        {
            InitializeComponent();
            lblModo.BringToFront();
            dgvPersonal.AutoGenerateColumns = false;   
            colID.DataPropertyName = "ID";
            colNombres.DataPropertyName = "Nombres";
            colApellidos.DataPropertyName = "APELLIDOS";
            colCI.DataPropertyName = "CI";
            colCargo.DataPropertyName = "Cargo";
            colUnidad.DataPropertyName = "Unidad";
            colTelefono.DataPropertyName = "Telefono";
            colEstado.DataPropertyName = "Estado";
            cmbFiltro.SelectedIndex = 0;   
            Limpiar();
        }

        private void Limpiar()
        {
            foreach (Control c in pnlDatos.Controls)
            {
                if (c is TextBox) { c.Text = ""; }
            }
            cmbCargo.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarPersonal()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                string sql = "SELECT p.ID_Personal AS ID, p.Nombres, " +
                        "p.ApellidoP + ' ' + ISNULL(p.ApellidoM, '') AS APELLIDOS, " +
                        "p.CI, r.Nombre_Rol AS Cargo, p.Correo, p.Estado " +
                        "FROM PERSONAL p, ROL r " +
                        "WHERE p.ID_Rol = r.ID_Rol " +
                        "AND (p.Nombres LIKE @buscar OR p.ApellidoP LIKE @buscar OR p.CI LIKE @buscar) " +
                        "AND (@cargo = 'Todos' OR r.Nombre_Rol = @cargo)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@buscar", "%" + txtBuscar.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@cargo", cmbFiltro.Text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                dgvPersonal.DataSource = tabla;
                lblTotal.Text = tabla.Rows.Count + " registros";
                con.Close();
            }
            catch (Exception ex) { con.Close(); MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombres.Text.Trim() == "" || txtApellidoP.Text.Trim() == "" || txtCI.Text.Trim() == "" ||
                cmbCargo.SelectedIndex == -1)
            { MessageBox.Show("Complete nombres, apellido paterno, CI y cargo"); return; }
            SqlConnection con = ConexionBD.Conectar();
            try
            {
              
                con.Open();
                SqlCommand cmdRol = new SqlCommand("SELECT ID_Rol FROM ROL WHERE Nombre_Rol = @cargo", con);
                cmdRol.Parameters.AddWithValue("@cargo", cmbCargo.Text);
                object resultadoRol = cmdRol.ExecuteScalar();

                if (resultadoRol == null)
                {
                    con.Close();
                    MessageBox.Show("El cargo elegido no existe en la tabla ROL");
                    return;
                }
                int idRol = Convert.ToInt32(resultadoRol);

            
                SqlCommand cmdId = new SqlCommand("SELECT ISNULL(MAX(ID_Personal), 0) + 1 FROM PERSONAL", con);
                int idPersonal = Convert.ToInt32(cmdId.ExecuteScalar());

                string sql = "INSERT INTO PERSONAL (ID_Personal, Nombres, ApellidoP, ApellidoM, CI, Correo, Estado, ID_Rol) " +
                             "VALUES (@id, @nombres, @paterno, @materno, @ci, @correo, @estado, @idrol)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idPersonal);
                cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
                cmd.Parameters.AddWithValue("@paterno", txtApellidoP.Text.Trim());
                cmd.Parameters.AddWithValue("@materno", txtApellidoM.Text.Trim());
                cmd.Parameters.AddWithValue("@ci", Convert.ToInt32(txtCI.Text.Trim()));
                cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                cmd.Parameters.AddWithValue("@estado", cmbEstado.Text);
                cmd.Parameters.AddWithValue("@idrol", idRol);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Personal guardado correctamente");
                Limpiar();
                CargarPersonal();
            }
            catch (Exception ex) { con.Close(); MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "") { MessageBox.Show("Seleccione un personal de la lista"); return; }
            DialogResult respuesta = MessageBox.Show("¿Eliminar este personal?", "Confirmar", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.No) { return; }
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM PERSONAL WHERE ID_Personal = @id", con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));
                cmd.ExecuteNonQuery();
                con.Close();
                Limpiar();
                CargarPersonal();
            }
            catch (Exception ex) { con.Close(); MessageBox.Show("Error: " + ex.Message); }
        }

        private void dgvPersonal_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) { return; }
            txtID.Text = dgvPersonal.CurrentRow.Cells["colID"].Value.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e) { Limpiar(); }
        private void btnVolvermenu_Click(object sender, EventArgs e) { this.Close(); }
        private void txtBuscar_TextChanged(object sender, EventArgs e) { CargarPersonal(); }
        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e) { CargarPersonal(); }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmPersonal_Load(object sender, EventArgs e)
        {

        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
