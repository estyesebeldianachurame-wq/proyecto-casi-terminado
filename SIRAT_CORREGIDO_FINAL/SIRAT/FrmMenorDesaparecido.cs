using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmMenorDesaparecido : Form
    {
        private string rutaFoto = "";
        private DataTable tablaDiscapacidades = new DataTable();

        public FrmMenorDesaparecido()
        {
            InitializeComponent();
            CalcularEdad();
            dtime.MinDate =
            DateTime.Today.AddYears(-18).AddYears(1);
            dtime.MaxDate = DateTime.Today;
            lblModo.BringToFront();
            lblConteo.BringToFront();


            CargarDiscapacidades();
            Limpiar();
        }
        private void GenerarNroCaso()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(ID_Caso), 0) + 1 FROM CASO", con);
                int siguiente = Convert.ToInt32(cmd.ExecuteScalar());
                txtNumeroCaso.Text = "C-" + siguiente.ToString().PadLeft(4, '0');
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error al generar el número de caso: " + ex.Message);
            }
        }
        private void CargarDiscapacidades()
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ID_Discapacidad, Nombre_Discapacidad, Descripcion FROM DISCAPACIDAD", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                tablaDiscapacidades = new DataTable();
                da.Fill(tablaDiscapacidades);
                con.Close();

                cmbIDDiscapacidad.Items.Clear();
                cmbIDDiscapacidad.Items.Add("NUEVA");

                foreach (DataRow fila in tablaDiscapacidades.Rows)
                {
                    cmbIDDiscapacidad.Items.Add(fila["ID_Discapacidad"].ToString());
                }

                cmbIDDiscapacidad.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void Limpiar()
        {
            txtID.Text = "";
            txtNombres.Text = "";
            txtApellidoP.Text = "";
            txtApellidoM.Text = "";
            txtCI.Text = "";
            dtime.Value = DateTime.Today;
            cmbSexo.SelectedIndex = -1;
            txtNacionalidad.Text = "";
            txtEstatura.Text = "";
            dtpFechaDesaparicion.Value = DateTime.Today;
            GenerarNroCaso();
            txtSeñas.Text = "";
            picMenor.Image = null;
            rutaFoto = "";
            txtNombreDiscapacidad.Text = "";
            rtbDescripcionDiscapacidad.Text = "";

            rbNoTieneDiscapacidad.Checked = true;
            pnlDiscapacidad.Visible = false;
            dgvDiscapacidadesMenor.Rows.Clear();
            lblConteo.Text = "0 REGISTRADAS";


            lblModo.Text = "NUEVO REGISTRO";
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
            if (txtNombres.Text.Trim() == "" || txtApellidoP.Text.Trim() == "" || txtEstatura.Text.Trim() == "")
            {
                MessageBox.Show("Complete nombres, apellido paterno y estatura");
                return false;
            }

            if (!EsNumero(txtCI.Text.Trim()))
            {
                MessageBox.Show("El CI debe ser un número");
                return false;
            }

            if (dtime.Value.Date > dtpFechaDesaparicion.Value.Date)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser posterior a la fecha de desaparición");
                return false;
            }

            if (rbTieneDiscapacidad.Checked && dgvDiscapacidadesMenor.Rows.Count == 0)
            {
                MessageBox.Show("Agregue al menos una discapacidad o marque la opción No");
                return false;
            }

            return true;
        }
        private object BuscarIdCaso(SqlConnection con)
        {
            if (txtNumeroCaso.Text.Trim() == "")
            {
                return DBNull.Value;
            }

            SqlCommand cmd = new SqlCommand("SELECT ID_Caso FROM CASO WHERE Numero_Caso = @numero", con);
            cmd.Parameters.AddWithValue("@numero", txtNumeroCaso.Text.Trim());
            object resultado = cmd.ExecuteScalar();

            if (resultado == null)
            {
                MessageBox.Show("El número de caso no existe. Primero regístrelo en CASO");
                return null;
            }

            return Convert.ToInt32(resultado);
        }
        private void LlenarParametros(SqlCommand cmd, object idCaso)
        {
            cmd.Parameters.AddWithValue("@nombres", txtNombres.Text.Trim());
            cmd.Parameters.AddWithValue("@paterno", txtApellidoP.Text.Trim());
            cmd.Parameters.AddWithValue("@materno", txtApellidoM.Text.Trim());
            cmd.Parameters.AddWithValue("@ci", Convert.ToInt32(txtCI.Text.Trim()));
            cmd.Parameters.AddWithValue("@nacimiento", dtime.Value.Date);
            cmd.Parameters.AddWithValue("@genero", cmbSexo.Text);
            cmd.Parameters.AddWithValue("@nacionalidad", txtNacionalidad.Text.Trim());
            cmd.Parameters.AddWithValue("@estatura", txtEstatura.Text.Trim().Replace(",", "."));
            cmd.Parameters.AddWithValue("@senas", txtSeñas.Text.Trim());
            cmd.Parameters.AddWithValue("@foto", rutaFoto);
            cmd.Parameters.AddWithValue("@desaparicion", dtpFechaDesaparicion.Value.Date);
            cmd.Parameters.AddWithValue("@idcaso", idCaso);
        }
        private void GuardarDiscapacidades(SqlConnection con, int idMenor)
        {
            foreach (DataGridViewRow fila in dgvDiscapacidadesMenor.Rows)
            {
                int idDisc = Convert.ToInt32(fila.Cells["colDiscID"].Value);


                if (idDisc == 0)
                {
                    SqlCommand cmdMax = new SqlCommand("SELECT ISNULL(MAX(ID_Discapacidad), 0) + 1 FROM DISCAPACIDAD", con);
                    idDisc = Convert.ToInt32(cmdMax.ExecuteScalar());

                    SqlCommand cmdNueva = new SqlCommand("INSERT INTO DISCAPACIDAD (ID_Discapacidad, Nombre_Discapacidad, Descripcion) VALUES (@id, @nombre, @descripcion)", con);
                    cmdNueva.Parameters.AddWithValue("@id", idDisc);
                    cmdNueva.Parameters.AddWithValue("@nombre", fila.Cells["colDiscNombre"].Value.ToString());
                    cmdNueva.Parameters.AddWithValue("@descripcion", fila.Cells["colDiscDescripcion"].Value.ToString());
                    cmdNueva.ExecuteNonQuery();
                }

                SqlCommand cmdMaxDet = new SqlCommand("SELECT ISNULL(MAX(ID_Detalle), 0) + 1 FROM DETALLE_DISCAPACIDAD", con);
                int idDetalle = Convert.ToInt32(cmdMaxDet.ExecuteScalar());

                SqlCommand cmdDetalle = new SqlCommand("INSERT INTO DETALLE_DISCAPACIDAD (ID_Detalle, ID_Menor, ID_Discapacidad) VALUES (@detalle, @menor, @disc)", con);
                cmdDetalle.Parameters.AddWithValue("@detalle", idDetalle);
                cmdDetalle.Parameters.AddWithValue("@menor", idMenor);
                cmdDetalle.Parameters.AddWithValue("@disc", idDisc);
                cmdDetalle.ExecuteNonQuery();
            }
        }
        private int BuscarIdMenor(SqlConnection con)
        {
            if (txtID.Text.Trim() == "")
            {
                return 0;
            }

            SqlCommand cmd = new SqlCommand("SELECT ID_Menor FROM M_DESAPARECIDO WHERE ID_Menor = @id", con);
            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text.Trim()));
            object resultado = cmd.ExecuteScalar();

            if (resultado == null)
            {
                return 0;
            }

            return Convert.ToInt32(resultado);
        }
        public void CargarMenor(string idMenor)
        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT m.ID_Menor, m.Nombres, m.ApellidoP, m.ApellidoM, m.CI, m.Fecha_Nacimiento, m.Genero, " +
                             "m.Nacionalidad, m.Estatura, m.Senas_Particulares, m.Fotografia, m.Fecha_Desaparicion, c.Numero_Caso " +
                             "FROM M_DESAPARECIDO m LEFT JOIN CASO c ON c.ID_Caso = m.ID_Caso " +
                             "WHERE m.ID_Menor = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(idMenor));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                string sqlDisc = "SELECT d.ID_Discapacidad, d.Nombre_Discapacidad, '' d.Descripcion " +
                                 "FROM DETALLE_DISCAPACIDAD dd, DISCAPACIDAD d " +
                                 "WHERE dd.ID_Discapacidad = d.ID_Discapacidad AND dd.ID_Menor = @id";
                SqlCommand cmdDisc = new SqlCommand(sqlDisc, con);
                cmdDisc.Parameters.AddWithValue("@id", Convert.ToInt32(idMenor));
                SqlDataAdapter daDisc = new SqlDataAdapter(cmdDisc);
                DataTable tablaDisc = new DataTable();
                daDisc.Fill(tablaDisc);
                con.Close();

                if (tabla.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontró el menor");
                    return;
                }

                DataRow fila = tabla.Rows[0];
                txtID.Text = fila["ID_Menor"].ToString();
                txtNombres.Text = fila["Nombres"].ToString();
                txtApellidoP.Text = fila["ApellidoP"].ToString();
                txtApellidoM.Text = fila["ApellidoM"].ToString();
                txtCI.Text = fila["CI"].ToString();
                cmbSexo.Text = fila["Genero"].ToString();
                txtNacionalidad.Text = fila["Nacionalidad"].ToString();
                txtEstatura.Text = fila["Estatura"].ToString();
                txtSeñas.Text = fila["Senas_Particulares"].ToString();
                txtNumeroCaso.Text = fila["Numero_Caso"].ToString();

                if (fila["Fecha_Nacimiento"] != DBNull.Value)
                {
                    dtime.Value = Convert.ToDateTime(fila["Fecha_Nacimiento"]);
                }

                if (fila["Fecha_Desaparicion"] != DBNull.Value)
                {
                    dtpFechaDesaparicion.Value = Convert.ToDateTime(fila["Fecha_Desaparicion"]);
                }
                rutaFoto = fila["Fotografia"].ToString();

                if (rutaFoto != "" && File.Exists(rutaFoto))
                {
                    picMenor.Image = Image.FromFile(rutaFoto);
                }
                else
                {
                    picMenor.Image = null;
                }
                dgvDiscapacidadesMenor.Rows.Clear();

                if (tablaDisc.Rows.Count > 0)
                {
                    rbTieneDiscapacidad.Checked = true;
                }
                else
                {
                    rbNoTieneDiscapacidad.Checked = true;
                }

                foreach (DataRow disc in tablaDisc.Rows)
                {
                    dgvDiscapacidadesMenor.Rows.Add(disc["ID_Discapacidad"].ToString(), disc["Nombre_Discapacidad"].ToString(),
                                               disc["Descripcion"].ToString(), "Quitar");
                }

                lblConteo.Text = dgvDiscapacidadesMenor.Rows.Count + " REGISTRADAS";
                lblModo.Text = "EDITANDO";
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog abrir = new OpenFileDialog();
                abrir.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";

                if (abrir.ShowDialog() == DialogResult.OK)
                {
                    rutaFoto = abrir.FileName;
                    picMenor.Image = Image.FromFile(rutaFoto);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
        }

 
        private void btnMODIFICARM_Click(object sender, EventArgs e)
        {
            if (!DatosCorrectos())
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                int idMenor = BuscarIdMenor(con);

                if (idMenor == 0)
                {
                    con.Close();
                    MessageBox.Show("No existe un menor con ese CI");
                    return;
                }

                object idCaso = BuscarIdCaso(con);

                if (idCaso == null)
                {
                    con.Close();
                    return;
                }

                string sql = "UPDATE M_DESAPARECIDO SET Nombres = @nombres, ApellidoP = @paterno, ApellidoM = @materno, " +
                         "CI = @ci, Fecha_Nacimiento = @nacimiento, Genero = @genero, Nacionalidad = @nacionalidad, " +
                          "Estatura = @estatura, Senas_Particulares = @senas, Fotografia = @foto, " +
                          "Fecha_Desaparicion = @desaparicion, ID_Caso = @idcaso WHERE ID_Menor = @idmenor";
                SqlCommand cmd = new SqlCommand(sql, con);
                LlenarParametros(cmd, idCaso);
                cmd.Parameters.AddWithValue("@idmenor", idMenor);
                cmd.ExecuteNonQuery();
                SqlCommand cmdBorrar = new SqlCommand("DELETE FROM DETALLE_DISCAPACIDAD WHERE ID_Menor = @menor", con);
                cmdBorrar.Parameters.AddWithValue("@menor", idMenor);
                cmdBorrar.ExecuteNonQuery();
                GuardarDiscapacidades(con, idMenor);
                con.Close();

                MessageBox.Show("Menor modificado correctamente");
                Limpiar();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnEliminarM_Click(object sender, EventArgs e)
        {
            if (!EsNumero(txtCI.Text.Trim()))
            {
                MessageBox.Show("Escriba el CI del menor o búsquelo con el botón de búsqueda");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Desea eliminar este menor?", "Confirmar", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                int idMenor = BuscarIdMenor(con);

                if (idMenor == 0)
                {
                    con.Close();
                    MessageBox.Show("No existe un menor con ese CI");
                    return;
                }
                SqlCommand cmdDetalle = new SqlCommand("DELETE FROM DETALLE_DISCAPACIDAD WHERE ID_Menor = @menor", con);
                cmdDetalle.Parameters.AddWithValue("@menor", idMenor);
                cmdDetalle.ExecuteNonQuery();

                SqlCommand cmd = new SqlCommand("DELETE FROM M_DESAPARECIDO WHERE ID_Menor = @menor", con);
                cmd.Parameters.AddWithValue("@menor", idMenor);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Menor eliminado");
                Limpiar();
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
            this.Close();
        }
        private void btnIrBusqueda_Click(object sender, EventArgs e)
        {
            if (this.ParentForm == null)
            {
                return;
            }

            FrmMenu menu = (FrmMenu)this.ParentForm;
            menu.AbrirConsulta();
        }
        private void rbTieneDiscapacidad_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTieneDiscapacidad.Checked)
            {
                pnlDiscapacidad.Visible = true;
            }
        }
        private void rbNoTieneDiscapacidad_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoTieneDiscapacidad.Checked)
            {
                pnlDiscapacidad.Visible = false;
                dgvDiscapacidadesMenor.Rows.Clear();
                lblConteo.Text = "0 REGISTRADAS";
            }
        }
        private void cmbIDDiscapacidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIDDiscapacidad.SelectedIndex <= 0)
            {
                return;
            }

            foreach (DataRow fila in tablaDiscapacidades.Rows)
            {
                if (fila["ID_Discapacidad"].ToString() == cmbIDDiscapacidad.Text)
                {
                    txtNombreDiscapacidad.Text = fila["Nombre_Discapacidad"].ToString();
                    rtbDescripcionDiscapacidad.Text = fila["Descripcion"].ToString();
                }
            }
        }
        private void btnAgregarDiscapacidad_Click(object sender, EventArgs e)
        {
            if (txtNombreDiscapacidad.Text.Trim() == "" )
            {
                MessageBox.Show("Escriba el nombre ");
                return;
            }
            string id = "0";
            if (cmbIDDiscapacidad.SelectedIndex > 0)
            {
                id = cmbIDDiscapacidad.Text;
            }

            dgvDiscapacidadesMenor.Rows.Add(id, txtNombreDiscapacidad.Text.Trim(), 
                                            rtbDescripcionDiscapacidad.Text.Trim(), "Quitar");
            lblConteo.Text = dgvDiscapacidadesMenor.Rows.Count + " REGISTRADAS";

        }
        private void dgvDiscapacidadesMenor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (e.ColumnIndex == colDiscQuitar.Index)
            {
                dgvDiscapacidadesMenor.Rows.RemoveAt(e.RowIndex);
                lblConteo.Text = dgvDiscapacidadesMenor.Rows.Count + " REGISTRADAS";
            }
        }
        private void pnlDatosMenor_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblHeaderDatos_Click(object sender, EventArgs e)
        {
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombres_TextChanged(object sender, EventArgs e)
        {

        }

        private void tnGuardar_Click(object sender, EventArgs e)
        {
            if (!DatosCorrectos())
            {
                return;
            }

            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();
              
                if (txtCI.Text.Trim() != "")
                {
                    SqlCommand cmdCI = new SqlCommand("SELECT COUNT(*) FROM M_DESAPARECIDO WHERE CI = @ci", con);
                    cmdCI.Parameters.AddWithValue("@ci", txtCI.Text.Trim());
                    int repetidos = Convert.ToInt32(cmdCI.ExecuteScalar());

                    if (repetidos > 0)
                    {
                        con.Close();
                        MessageBox.Show("Ya existe un menor con ese CI");
                        return;
                    }
                }
                SqlCommand cmdMaxCaso = new SqlCommand("SELECT ISNULL(MAX(ID_Caso), 0) + 1 FROM CASO", con);
                int idCaso = Convert.ToInt32(cmdMaxCaso.ExecuteScalar());

                SqlCommand cmdCaso = new SqlCommand("INSERT INTO CASO (ID_Caso, Numero_Caso, Fecha_Caso, ID_Estado) " +
                    "VALUES (@idcaso, @numero, @fecha, (SELECT MIN(ID_Estado) FROM ESTADO_CASO))", con);
                cmdCaso.Parameters.AddWithValue("@idcaso", idCaso);
                cmdCaso.Parameters.AddWithValue("@numero", txtNumeroCaso.Text.Trim());
                cmdCaso.Parameters.AddWithValue("@fecha", DateTime.Now.Date);
                cmdCaso.ExecuteNonQuery();
                SqlCommand cmdMaxMenor = new SqlCommand("SELECT ISNULL(MAX(ID_Menor), 0) + 1 FROM M_DESAPARECIDO", con);
                int idMenor = Convert.ToInt32(cmdMaxMenor.ExecuteScalar());

                string sql = "INSERT INTO M_DESAPARECIDO (ID_Menor, Nombres, ApellidoP, ApellidoM, CI, Fecha_Nacimiento, Genero, Nacionalidad, " +
                             "Estatura, Senas_Particulares, Fotografia, Fecha_Desaparicion, ID_Caso) " +
                             "VALUES (@idmenor, @nombres, @paterno, @materno, @ci, @nacimiento, @genero, @nacionalidad, " +
                             "@estatura, @senas, @foto, @desaparicion, @idcaso)";
                SqlCommand cmd = new SqlCommand(sql, con);
                LlenarParametros(cmd, idCaso);
                cmd.Parameters.AddWithValue("@idmenor", idMenor);
                cmd.ExecuteNonQuery();
                GuardarDiscapacidades(con, idMenor);
                con.Close();

                MessageBox.Show("Menor guardado correctamente");
                Limpiar();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        
            DateTime fechaNacimiento = dtime.Value.Date;

            int edad = DateTime.Today.Year - fechaNacimiento.Year;

            if (fechaNacimiento > DateTime.Today.AddYears(-edad))
            {
                edad--;
            }

            if (edad >= 18)
            {
                MessageBox.Show("El menor debe tener menos de 18 años.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        private void dtime_ValueChanged(object sender, EventArgs e)
        {
            if (dtime.Value.Date > dtpFechaDesaparicion.Value.Date)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser posterior a la fecha de desaparición");
                dtime.Value = DateTime.Today;
            }
            if (dtime.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser posterior a la fecha actual");
                dtime.Value = DateTime.Today;
            }
            

        }
        private void CalcularEdad()
        {
            DateTime fechaNacimiento = dtime.Value.Date;
            int edad = DateTime.Today.Year - fechaNacimiento.Year;
            if (fechaNacimiento > DateTime.Today.AddYears(-edad))
            {
                edad--;
            }
            textEdad.Text = edad.ToString();
        }
        private void 
            dtime_ValueChanged_1(object sender, EventArgs e)
        {
            CalcularEdad();
        }

        private void textEdad_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void lblID_Click(object sender, EventArgs e)
        {

        }

        private void lblApellidoP_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void BuscarGeneral()

        {
            SqlConnection con = ConexionBD.Conectar();
            try
            {
                con.Open();

                string sql = "SELECT m.ID_Menor AS ID, m.Nombres, m.ApellidoP + ' ' + ISNULL(m.ApellidoM, '') AS Apellidos, " +
                             "DATEDIFF(YEAR, m.Fecha_Nacimiento, GETDATE()) - " +
                              "CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, m.Fecha_Nacimiento, GETDATE()), m.Fecha_Nacimiento) > " +
                              "GETDATE() THEN 1 ELSE 0 END AS Edad, m.Genero, " +
                             "m.Fecha_Desaparicion AS FechaDesap, c.Numero_Caso AS Caso " +
                             "FROM M_DESAPARECIDO m " +
                             "LEFT JOIN CASO c ON c.ID_Caso = m.ID_Caso " +
                             "WHERE m.Nombres LIKE @buscar OR m.ApellidoP LIKE @buscar OR m.CI LIKE @buscar OR c.Numero_Caso LIKE @buscar";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@buscar", "%" + txtBuscarGeneral.Text.Trim() + "%");


                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

                dgvMenoresGeneral.DataSource = tabla;
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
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
            txtBuscarGeneral.Clear();
            BuscarGeneral();
        }

        private void dgvMenoresGeneral_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            AbrirMenor(dgvMenoresGeneral.CurrentRow.Cells["dataGridViewTextBoxColumn1"].Value.ToString());
        }

        private void picMenor_Click(object sender, EventArgs e)
        {

        }

        private void txtNumeroCaso_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmMenorDesaparecido_Load(object sender, EventArgs e)
        {
            GenerarNroCaso();
        }
    }

    
}
