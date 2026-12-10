using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NekoCafe.Servicios;

namespace NekoCafe 
{

    public partial class FrmPrincipal : Form
    {
        private readonly AlertaApi _alertaApi = new AlertaApi();
        public FrmPrincipal()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private async void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenida.Text = "Bienvenido, " + Sesion.NombreCompleto + " (" + Sesion.Rol + ")";
            mnuAdministracion.Visible = Sesion.EsAdmin;
            await ActualizarAlertasAsync();
        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            // Si ya está abierto, solo se trae al frente
            foreach (Form f in this.MdiChildren)
            {
                if (f is T)
                {
                    f.BringToFront();
                    return;
                }
            }

            // Cierra los demás formularios abiertos
            foreach (Form f in this.MdiChildren)
            {
                f.Close();
            }

            var frm = new T();
            frm.MdiParent = this;
            frm.Show();
        }


        private void mnuInventario_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmInventario>();
        }

        private void mnuGatos_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmGatos>();
        }

        private void mnuClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmClientes>();
        }

        private void mnuAdopciones_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmAdopciones>();
        }

        private void mnuReservas_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmReservas>();
        }

        private void mnuUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmUsuarios>();
        }

        private void mnuBitacora_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmBitacora>();
        }
        private async void tmrAlertas_Tick(object sender, EventArgs e)
        {
            await ActualizarAlertasAsync();
        }

        private void lblAlertas_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmAlertas>();
        }

        private void mnuMatch_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmMatch>();
        }

        private async Task ActualizarAlertasAsync()
        {
            try
            {
                int n = await _alertaApi.ObtenerConteoAsync();
                lblAlertas.Text = $"Alertas ({n})";
                lblAlertas.ForeColor = n > 0 ? Color.Firebrick : SystemColors.ControlText;
            }
            catch
            {
                lblAlertas.Text = "Alertas (sin conexión)";
            }
        }


        private async void mnuCerrarSesion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Cerrar sesión?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await new BitacoraApi().RegistrarAsync("LOGOUT", "Principal",
                    "Cierre de sesión de " + Sesion.NombreUsuario);
                Sesion.Cerrar();
                Application.Restart();
            }
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Salir del sistema?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }


    }
}
