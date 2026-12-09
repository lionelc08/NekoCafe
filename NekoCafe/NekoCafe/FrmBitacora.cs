using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using NekoCafe.DTOs;
using NekoCafe.Servicios;

namespace NekoCafe
{
    public partial class FrmBitacora : Form
    {
        private readonly BitacoraApi bitacoraApi = new BitacoraApi();

        private async Task AplicarFiltro()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que 'Hasta'.");
                return;
            }

            try
            {
                string accion = cboAccion.SelectedItem?.ToString() ?? "Todas";
                string busqueda = txtBuscar.Text.Trim();
                List<BitacoraDto> registros = await bitacoraApi.ListarAsync(dtpDesde.Value.Date, dtpHasta.Value.Date);

                if (!string.Equals(accion, "Todas", StringComparison.OrdinalIgnoreCase))
                    registros = registros.FindAll(r => string.Equals(r.Accion, accion, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    registros = registros.FindAll(r =>
                        (r.Usuario ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                        (r.Accion ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                        (r.Detalle ?? "").Contains(busqueda, StringComparison.OrdinalIgnoreCase));
                }

                dgvBitacora.DataSource = registros;
                lblTotal.Text = "Registros mostrados: " + registros.Count;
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

        private async void FrmBitacora_Load(object sender, EventArgs e)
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
            await AplicarFiltro();
        }

        private async void btnFiltrar_Click(object sender, EventArgs e)
        {
            await AplicarFiltro();
        }

        private async void btnLimpiar_Click(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            cboAccion.SelectedIndex = 0;
            txtBuscar.Clear();
            await AplicarFiltro();
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await AplicarFiltro();
        }
    }
}
