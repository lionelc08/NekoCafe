using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NekoCafe
{
    public partial class FrmBitacora : Form
    {
        private BitacoraBD bitacoraBD = new BitacoraBD();

        private void AplicarFiltro()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que 'Hasta'.");
                return;
            }

            try
            {
                string accion = cboAccion.SelectedItem?.ToString() ?? "Todas";
                DataTable dt = bitacoraBD.Filtrar(dtpDesde.Value, dtpHasta.Value, accion, txtBuscar.Text.Trim());
                dgvBitacora.DataSource = dt;
                lblTotal.Text = "Registros mostrados: " + dt.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar bitácora: " + ex.Message);
            }
        }
        public FrmBitacora()
        {
            InitializeComponent();
        }

        private void FrmBitacora_Load(object sender, EventArgs e)
        {
            if (!Sesion.EsAdmin)
            {
                MessageBox.Show("Acceso denegado. Solo administradores pueden ver la bitácora.",
                    "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            cboAccion.SelectedIndex = 0;
            AplicarFiltro();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            cboAccion.SelectedIndex = 0;
            txtBuscar.Clear();
            AplicarFiltro();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            AplicarFiltro();
        }
    }
}
