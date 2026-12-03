using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    MessageBox.Show("Conexión exitosa con SQL Server");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }

        }

        private void INGRESAR_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = CLAVE.Text;

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña");
                return;
            }

            try
            {
                using (SqlConnection conexion = ConexionBD.Conectar())
                {
                    conexion.Open();
                    string sql = @"SELECT r.Nombre_Rol
               FROM USUARIO u
               INNER JOIN PERSONAL p ON p.ID_Personal = u.ID_Usuario
               INNER JOIN ROL r ON r.ID_Rol = p.ID_Rol
               WHERE u.Usuario = @usuario
               AND u.Contrasena = @clave";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.Add("@usuario",
                            System.Data.SqlDbType.VarChar, 30).Value = usuario;
                        cmd.Parameters.Add("@clave",
                            System.Data.SqlDbType.VarChar, 255).Value = clave;

                        object rol = cmd.ExecuteScalar();
                        if (rol != null)
                        {
                            Sesion.Rol = rol.ToString().Trim().ToUpper();
                            MessageBox.Show("Bienvenido al sistema");
                            CLAVE.Clear();
                            this.Hide();
                            using (FrmMenu menu = new FrmMenu())
                            {
                                menu.ShowDialog();
                            }
                            this.Show();
                            txtUsuario.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Usuario o contraseña incorrectos");
                            CLAVE.Clear();
                            CLAVE.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ingresar: " + ex.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            CLAVE.Clear();
            chkMostrarClave.Checked = false;
            txtUsuario.Focus();
        }


        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            CLAVE.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmación", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
