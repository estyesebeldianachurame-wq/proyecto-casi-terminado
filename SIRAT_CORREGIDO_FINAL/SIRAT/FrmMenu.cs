using System;
using System.Windows.Forms;

namespace SIRAT
{
    public partial class FrmMenu : Form
    {
        private Form formularioActivo;

        public FrmMenu()
        {
            InitializeComponent();

            
            if (Sesion.Rol == "ADMINISTRADOR")
            {
                btnPersonal.Visible = true;
                btnUsuario.Visible = true;
            }
            else
            {
                btnPersonal.Visible = false;
                btnUsuario.Visible = false;
            }
        }
        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            FrmReportes ventana = new FrmReportes();
            ventana.MdiParent = this;
            ventana.Show(); 
        }

        private void AbrirFormulario(Form formulario)
        {
       
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            pnlBienvenida.Visible = false;
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            formulario.FormClosed += new FormClosedEventHandler(FormularioCerrado);
            pnlAreaTrabajo.Controls.Add(formulario);
            formulario.Show();
            formularioActivo = formulario;
        }


        private void FormularioCerrado(object sender, FormClosedEventArgs e)
        {
            formularioActivo = null;
            pnlBienvenida.Visible = true;
        }


        public void AbrirConsulta()
        {
            AbrirFormulario(new FrmConsulta());
        }

        public void AbrirMenor(string idMenor)
        {
            FrmMenorDesaparecido frm = new FrmMenorDesaparecido();
            AbrirFormulario(frm);
            frm.CargarMenor(idMenor);
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }
        }

        private void btnDenunciante_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmDenunciante());
        }

        private void btnMenorDesaparecido_Click(object sender, EventArgs e)
        {
            pnlSubMenuMenor.Visible = !pnlSubMenuMenor.Visible;

            if (pnlSubMenuMenor.Visible)
            {
                btnMenorDesaparecido.Text = "MENOR DESAPARECIDO   ▾";
            }
            else
            {
                btnMenorDesaparecido.Text = "MENOR DESAPARECIDO   ›";
            }
        }

        private void btnRegistrarMenor_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMenorDesaparecido());
        }

        private void btnBuscarMenoresDiscapacidad_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConsulta());
        }

        private void btnCaso_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmCaso());
        }

        private void btnPersonal_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPersonal());
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmUsuario());
        }

        private void btnReporteEstadistico_Click(object sender, EventArgs e)
        {
            
        }

     
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea cerrar sesión?", "Confirmación", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void pnlBienvenida_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReportes());
        }
    }
}
