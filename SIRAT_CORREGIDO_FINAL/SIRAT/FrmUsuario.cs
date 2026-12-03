using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmUsuario : Form
    {
        public FrmUsuario()
        {
            InitializeComponent();
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            lblModo.BringToFront();

     
            dgvUsuarios.AutoGenerateColumns = false;
            colID.DataPropertyName = "ID";
            colUsuario.DataPropertyName = "Usuario";
            colPersonal.DataPropertyName = "Personal";
            colCargo.DataPropertyName = "Cargo";
            colRol.DataPropertyName = "Rol";
            colEstado.DataPropertyName = "Estado";
            cmbRol.Items.Remove("Operador");
            cmbRol.Items.Remove("Consulta");
            cmbFiltro.Items.Remove("Operador");
            cmbFiltro.Items.Remove("Consulta");

            CargarPersonal();
            Limpiar();
            cmbFiltro.SelectedIndex = 0;   
        }

        private void Limpiar()
        {
            foreach (Control c in pnlDatos.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
            }

            cmbPersonal.SelectedIndex = -1;
            cmbRol.SelectedIndex = 1;
            chkActivo.Checked = true;
            lblModo.Text = "NUEVO REGISTRO";
        }

   
        private void CargarPersonal()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT ID_Personal, Nombres FROM PERSONAL WHERE Estado = 'Activo'", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

                cmbPersonal.DisplayMember = "Nombres";
                cmbPersonal.ValueMember = "ID_Personal";
                cmbPersonal.DataSource = tabla;
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CargarUsuarios()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT u.ID_Usuario AS ID, u.Usuario, p.Nombres AS Personal, r.Nombre_Rol AS Rol, p.Estado " +
                                "FROM USUARIO u, PERSONAL p, ROL r " +
                                "WHERE u.ID_Usuario = p.ID_Personal " +
                                 "AND p.ID_Rol = r.ID_Rol " +
                                "AND (u.Usuario LIKE @buscar OR p.Nombres LIKE @buscar) " +
                                 "AND (@rol = 'Todos' OR r.Nombre_Rol = @rol)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@buscar", "%" + txtBuscar.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@rol", cmbFiltro.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

                dgvUsuarios.DataSource = tabla;
                lblTotal.Text = tabla.Rows.Count + " usuarios";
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
            if (cmbPersonal.SelectedIndex == -1 || txtUsuario.Text.Trim() == "" || txtClave.Text == "")
            {
                MessageBox.Show("Complete personal, nombre de usuario y contraseña");
                return;
            }

            if (txtClave.Text != txtConfirmar.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden");
                return;
            }

            string estado = "Inactivo";
            if (chkActivo.Checked)
            {
                estado = "Activo";
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();


                SqlCommand cmdPersonal = new SqlCommand("SELECT COUNT(*) FROM USUARIO WHERE ID_Usuario = @personal", con);
                cmdPersonal.Parameters.AddWithValue("@personal", Convert.ToInt32(cmbPersonal.SelectedValue));
                int yaTiene = Convert.ToInt32(cmdPersonal.ExecuteScalar());

                if (yaTiene > 0)
                {
                    con.Close();
                    MessageBox.Show("Ese personal ya tiene un usuario");
                    return;
                }
                string sql = "INSERT INTO USUARIO (ID_Usuario, Usuario, Contrasena) " +
                             "VALUES (@personal, @usuario, @clave)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@personal", Convert.ToInt32(cmbPersonal.SelectedValue));
                cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                cmd.Parameters.AddWithValue("@clave", txtClave.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Usuario guardado correctamente");
                Limpiar();
                CargarUsuarios();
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
                MessageBox.Show("Seleccione un usuario de la lista");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM USUARIO WHERE ID_Usuario = @id", con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Usuario eliminado");
                Limpiar();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

    
        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRol.Text == "Administrador")
            {
                lblDescripcionRol.Text = "Acceso total al sistema.";
            }
            else
            {
                lblDescripcionRol.Text = "Sin acceso a Personal ni Usuarios.";
            }
        }

    
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            txtID.Text = dgvUsuarios.CurrentRow.Cells["colID"].Value.ToString();
            lblModo.Text = "SELECCIONADO";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnVolvermenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
