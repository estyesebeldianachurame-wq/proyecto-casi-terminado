using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmCaso : Form
    {
        public FrmCaso()
        {
            InitializeComponent();
        }
        private void FrmCaso_Load(object sender, EventArgs e)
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
            dgvCasos.AutoGenerateColumns = false;
            LlenarCombo(cmbMenor, "SELECT ID_Menor, Nombres + ' ' + ApellidoP AS Nombres FROM M_DESAPARECIDO", "Nombres", "ID_Menor");
            LlenarCombo(cmbDenunciante, "SELECT ID_Denunciante, Nombres + ' ' + ApellidoP AS Nombres FROM DENUNCIANTE", "Nombres", "ID_Denunciante");
            LlenarCombo(cmbEncargado, "SELECT ID_Personal, Nombres + ' ' + ApellidoP AS Nombres FROM PERSONAL WHERE Estado = 'Activo'", "Nombres", "ID_Personal");
            cmbFiltro.SelectedIndex = 0;
        }
        private void LlenarCombo(ComboBox combo, string sql, string mostrar, string valor)
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                combo.DisplayMember = mostrar;
                combo.ValueMember = valor;
                combo.DataSource = tabla;
                combo.SelectedIndex = -1;
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private int BuscarIdEstado(SqlConnection con, string nombre)
        {
            SqlCommand cmd = new SqlCommand("SELECT ID_Estado FROM ESTADO_CASO WHERE Nombre_Estado = @nombre", con);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            object resultado = cmd.ExecuteScalar();

            if (resultado == null)
            {
                return 0;
            }

            return Convert.ToInt32(resultado);
        }
        private void Limpiar()
        {
            txtNumeroCaso.Text = "";
            cmbMenor.SelectedIndex = -1;
            cmbDenunciante.SelectedIndex = -1;
            dtpFechaDenuncia.Value = DateTime.Today;
            dtpFechaDesaparicion.Value = DateTime.Today;
            cmbDepartamento.SelectedIndex = 0; 
            txtLugar.Text = "";
            cmbEstado.SelectedIndex = 0;        
            cmbEncargado.SelectedIndex = -1;
            rtbDescripcion.Text = "";
            lblModo.Text = "NUEVO REGISTRO";
        }
        private bool DatosCorrectos()
        {
            if (txtNumeroCaso.Text.Trim() == "" || txtLugar.Text.Trim() == "")
            {
                MessageBox.Show("Complete el número de caso y el lugar");
                return false;
            }

            if (cmbMenor.SelectedIndex == -1 || cmbDenunciante.SelectedIndex == -1 ||
                cmbEstado.SelectedIndex == -1 || cmbDepartamento.SelectedIndex == -1 ||
                cmbEncargado.SelectedIndex == -1)
            {
                MessageBox.Show("Elija el menor, el denunciante, el estado, el departamento y el encargado");
                return false;
            }

            if (dtpFechaDesaparicion.Value.Date > dtpFechaDenuncia.Value.Date)
            {
                MessageBox.Show("La fecha de desaparición no puede ser posterior a la de la denuncia");
                return false;
            }

            return true;
        }
        private void CargarCasos()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT c.Numero_Caso AS Numero, m.Nombres + ' ' + m.ApellidoP AS Menor, " +
                             "d.Nombres + ' ' + d.ApellidoP AS Denunciante, m.Fecha_Desaparicion AS FechaDesap, " +
                             "e.Nombre_Estado AS Estado, p.Nombres + ' ' + p.ApellidoP AS Encargado " +
                             "FROM CASO c " +
                             "LEFT JOIN M_DESAPARECIDO m ON m.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN REPORTA r ON r.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN DENUNCIANTE d ON d.ID_Denunciante = r.ID_Denunciante " +
                             "LEFT JOIN ENCARGADO en ON en.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN PERSONAL p ON p.ID_Personal = en.ID_Personal " +
                             "LEFT JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado " +
                             "WHERE (c.Numero_Caso LIKE @buscar OR m.Nombres LIKE @buscar OR d.Nombres LIKE @buscar) " +
                             "AND (@estado = 'Todos' OR e.Nombre_Estado = @estado)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@buscar", "%" + txtBuscar.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@estado", cmbFiltro.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

                dgvCasos.DataSource = tabla;
                lblTotal.Text = tabla.Rows.Count + " casos";
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private int BuscarIdCaso(SqlConnection con, string numero)
        {
            SqlCommand cmd = new SqlCommand("SELECT ID_Caso FROM CASO WHERE Numero_Caso = @numero", con);
            cmd.Parameters.AddWithValue("@numero", numero);
            object resultado = cmd.ExecuteScalar();

            if (resultado == null)
            {
                return 0;
            }

            return Convert.ToInt32(resultado);
        }
        private void EjecutarConId(SqlConnection con, string sql, int idCaso)
        {
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", idCaso);
            cmd.ExecuteNonQuery();
        }
        private void GuardarVinculos(SqlConnection con, int idCaso)
        {
            EjecutarConId(con, "UPDATE M_DESAPARECIDO SET ID_Caso = NULL WHERE ID_Caso = @id", idCaso);
            EjecutarConId(con, "DELETE FROM REPORTA WHERE ID_Caso = @id", idCaso);
            EjecutarConId(con, "DELETE FROM ENCARGADO WHERE ID_Caso = @id", idCaso);
            SqlCommand cmdMenor = new SqlCommand("UPDATE M_DESAPARECIDO SET ID_Caso = @id, Fecha_Desaparicion = @fecha WHERE ID_Menor = @menor", con);
            cmdMenor.Parameters.AddWithValue("@id", idCaso);
            cmdMenor.Parameters.AddWithValue("@fecha", dtpFechaDesaparicion.Value.Date);
            cmdMenor.Parameters.AddWithValue("@menor", Convert.ToInt32(cmbMenor.SelectedValue));
            cmdMenor.ExecuteNonQuery();
            SqlCommand cmdReporta = new SqlCommand("INSERT INTO REPORTA (ID_Denunciante, ID_Caso, Hora, Lugar, Fecha_de_Reporte) VALUES (@den, @id, @hora, @lugar, @fecha)", con);
            cmdReporta.Parameters.AddWithValue("@den", Convert.ToInt32(cmbDenunciante.SelectedValue));
            cmdReporta.Parameters.AddWithValue("@id", idCaso);
            cmdReporta.Parameters.AddWithValue("@hora", DateTime.Now.TimeOfDay);
            cmdReporta.Parameters.AddWithValue("@lugar", txtLugar.Text.Trim());
            cmdReporta.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
            cmdReporta.ExecuteNonQuery();
            SqlCommand cmdEncargado = new SqlCommand("INSERT INTO ENCARGADO (ID_Personal, ID_Caso) VALUES (@per, @id)", con);
            cmdEncargado.Parameters.AddWithValue("@per", Convert.ToInt32(cmbEncargado.SelectedValue));
            cmdEncargado.Parameters.AddWithValue("@id", idCaso);
            cmdEncargado.ExecuteNonQuery();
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
                int idCaso = BuscarIdCaso(con, txtNumeroCaso.Text.Trim());
                int idEstado = BuscarIdEstado(con, cmbEstado.Text);

                if (idEstado == 0)
                {
                    con.Close();
                    MessageBox.Show("El estado " + cmbEstado.Text + " no existe en ESTADO_CASO.");
                    return;
                }

                if (idCaso > 0)
                {
                  
                    string sqlUp = "UPDATE CASO SET Relato = @relato, Fecha_Caso = @fecha, " +
                                   "Lugar_D = @lugar, ID_Estado = @estado, Departamento = @departamento " +
                                   "WHERE ID_Caso = @idcaso";
                    SqlCommand cmdUp = new SqlCommand(sqlUp, con);
                    cmdUp.Parameters.AddWithValue("@relato", rtbDescripcion.Text.Trim());
                    cmdUp.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
                    cmdUp.Parameters.AddWithValue("@lugar", txtLugar.Text.Trim());
                    cmdUp.Parameters.AddWithValue("@estado", idEstado);
                    cmdUp.Parameters.AddWithValue("@departamento", cmbDepartamento.Text);
                    cmdUp.Parameters.AddWithValue("@idcaso", idCaso);
                    cmdUp.ExecuteNonQuery();
                }
                else
                {
              
                    SqlCommand cmdId = new SqlCommand("SELECT ISNULL(MAX(ID_Caso),0)+1 FROM CASO", con);
                    idCaso = Convert.ToInt32(cmdId.ExecuteScalar());

                    string sql = "INSERT INTO CASO (ID_Caso, Numero_Caso, Relato, Fecha_Caso, Lugar_D, ID_Estado, Departamento) " +
                                 "VALUES (@idcaso, @numero, @relato, @fecha, @lugar, @estado, @departamento)";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@idcaso", idCaso);
                    cmd.Parameters.AddWithValue("@numero", txtNumeroCaso.Text.Trim());
                    cmd.Parameters.AddWithValue("@relato", rtbDescripcion.Text.Trim());
                    cmd.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
                    cmd.Parameters.AddWithValue("@lugar", txtLugar.Text.Trim());
                    cmd.Parameters.AddWithValue("@estado", idEstado);
                    cmd.Parameters.AddWithValue("@departamento", cmbDepartamento.Text);
                    cmd.ExecuteNonQuery();
                }

                GuardarVinculos(con, idCaso);
                con.Close();

                MessageBox.Show("Caso guardado correctamente");
                Limpiar();
                CargarCasos();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (!DatosCorrectos())
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                int idCaso = BuscarIdCaso(con, txtNumeroCaso.Text.Trim());

                if (idCaso == 0)
                {
                    con.Close();
                    MessageBox.Show("No existe un caso con ese número. Elíjalo de la lista");
                    return;
                }

                int idEstado = BuscarIdEstado(con, cmbEstado.Text);

                if (idEstado == 0)
                {
                    con.Close();
                    MessageBox.Show("El estado " + cmbEstado.Text + " no existe en ESTADO_CASO. Ejecute el script BaseDatos_SIRAT_Completa.sql");
                    return;
                }

                string sql = "UPDATE CASO SET Relato = @relato, Fecha_Caso = @fecha, Lugar_D = @lugar, " +
                             "ID_Estado = @estado, Departamento = @departamento WHERE ID_Caso = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@relato", rtbDescripcion.Text.Trim());
                cmd.Parameters.AddWithValue("@fecha", dtpFechaDenuncia.Value.Date);
                cmd.Parameters.AddWithValue("@lugar", txtLugar.Text.Trim());
                cmd.Parameters.AddWithValue("@estado", idEstado);
                cmd.Parameters.AddWithValue("@departamento", cmbDepartamento.Text);
                cmd.Parameters.AddWithValue("@id", idCaso);
                cmd.ExecuteNonQuery();

                GuardarVinculos(con, idCaso);
                con.Close();

                MessageBox.Show("Caso modificado correctamente");
                Limpiar();
                CargarCasos();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtNumeroCaso.Text.Trim() == "")
            {
                MessageBox.Show("Elija un caso de la lista");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Eliminar este caso?", "Confirmar", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                int idCaso = BuscarIdCaso(con, txtNumeroCaso.Text.Trim());

                if (idCaso == 0)
                {
                    con.Close();
                    MessageBox.Show("No existe un caso con ese número");
                    return;
                }
                EjecutarConId(con, "UPDATE M_DESAPARECIDO SET ID_Caso = NULL WHERE ID_Caso = @id", idCaso);
                EjecutarConId(con, "DELETE FROM REPORTA WHERE ID_Caso = @id", idCaso);
                EjecutarConId(con, "DELETE FROM ENCARGADO WHERE ID_Caso = @id", idCaso);
                EjecutarConId(con, "DELETE FROM CASO WHERE ID_Caso = @id", idCaso);
                con.Close();

                MessageBox.Show("Caso eliminado");
                Limpiar();
                CargarCasos();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnVolvermenu_Click(object sender, EventArgs e)
        {
    
        }
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarCasos();
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCasos();
        }
        private void dgvCasos_CellClick(object sender, DataGridViewCellEventArgs e)
        { }
            

        private void cmbPrioridad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblPrioridad_Click(object sender, EventArgs e)
        {

        }

        private void dtpFechaDesaparicion_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbMenor_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox cmb = (ComboBox)sender;
            int idMenor;
            if (cmb.SelectedValue == null || !int.TryParse(cmb.SelectedValue.ToString(), out idMenor))
                return;

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT c.Numero_Caso FROM M_DESAPARECIDO m " +
                    "INNER JOIN CASO c ON c.ID_Caso = m.ID_Caso WHERE m.ID_Menor = @id", con);
                cmd.Parameters.AddWithValue("@id", idMenor);
                object r = cmd.ExecuteScalar();

                if (r != null && r != DBNull.Value)
                {
                    txtNumeroCaso.Text = r.ToString();
                }
                else
                {
                
                    SqlCommand cmd2 = new SqlCommand("SELECT ISNULL(MAX(ID_Caso),0)+1 FROM CASO", con);
                    int sig = Convert.ToInt32(cmd2.ExecuteScalar());
                    txtNumeroCaso.Text = "C-" + sig.ToString().PadLeft(4, '0');
                }
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error al buscar el número de caso: " + ex.Message);
            }
        }

        private void txtNumeroCaso_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbDenunciante_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtpFechaDenuncia_ValueChanged(object sender, EventArgs e)
        {

        }

        private void rtbDescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvCasos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT c.Numro_Caso, c.Relato, c.Fecha_Caso, c.Lugar_D, e.Nombre_Estado, c.Departamento, " +
                             "m.ID_Menor, m.Fecha_Desaparicion, r.ID_Denunciante, en.ID_Personal " +
                             "FROM CASO c " +
                             "LEFT JOIN ESTADO_CASO e ON e.ID_Estado = c.ID_Estado " +
                             "LEFT JOIN M_DESAPARECIDO m ON m.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN REPORTA r ON r.ID_Caso = c.ID_Caso " +
                             "LEFT JOIN ENCARGADO en ON en.ID_Caso = c.ID_Caso " +
                             "WHERE c.Numero_Caso = @numero";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nro", dgvCasos.CurrentRow.Cells["colNumero"].Value.ToString());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                con.Close();

                if (tabla.Rows.Count == 0)
                {
                    return;
                }

                DataRow fila = tabla.Rows[0];
                txtNumeroCaso.Text = fila["Numero_Caso"].ToString();
                rtbDescripcion.Text = fila["Relato"].ToString();
                txtLugar.Text = fila["Lugar_D"].ToString();

                if (fila["Fecha_Caso"] != DBNull.Value)
                {
                    dtpFechaDenuncia.Value = Convert.ToDateTime(fila["Fecha_Caso"]);
                }

                if (fila["Fecha_Desaparicion"] != DBNull.Value)
                {
                    dtpFechaDesaparicion.Value = Convert.ToDateTime(fila["Fecha_Desaparicion"]);
                    { }
                    if (fila["Nombre_Estado"] != DBNull.Value)
                    {
                        cmbEstado.SelectedIndex = cmbEstado.FindStringExact(fila["Nombre_Estado"].ToString());
                    }
                    else
                    {
                        cmbEstado.SelectedIndex = -1;
                    }

                    if (fila["Departamento"] != DBNull.Value)
                    {
                        cmbDepartamento.SelectedIndex = cmbDepartamento.FindStringExact(fila["Departamento"].ToString());
                    }
                    else
                    {
                        cmbDepartamento.SelectedIndex = -1;
                    }

                    if (fila["ID_Menor"] != DBNull.Value)
                    {
                        cmbMenor.SelectedValue = Convert.ToInt32(fila["ID_Menor"]);
                    }
                    else
                    {
                        cmbMenor.SelectedIndex = -1;
                    }

                    if (fila["ID_Denunciante"] != DBNull.Value)
                    {
                        cmbDenunciante.SelectedValue = Convert.ToInt32(fila["ID_Denunciante"]);
                    }
                    else
                    {
                        cmbDenunciante.SelectedIndex = -1;
                    }

                    if (fila["ID_Personal"] != DBNull.Value)
                    {
                        cmbEncargado.SelectedValue = Convert.ToInt32(fila["ID_Personal"]);
                    }
                    else
                    {
                        cmbEncargado.SelectedIndex = -1;
                    }

                    lblModo.Text = "EDITANDO";
                }
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    
}
