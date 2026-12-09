using NekoCafe.DTOs;
using NekoCafe.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NekoCafe
{
    public partial class FrmAlertas : Form
    {
        private readonly AlertaApi _alertaApi = new AlertaApi();

        public FrmAlertas()
        {
            InitializeComponent();
            this.Load += FrmAlertas_Load;

            if (btnRefrescar != null)
                btnRefrescar.Click += btnRefrescar_Click;

            if (btnMarcarLeida != null)
                btnMarcarLeida.Click += btnMarcarLeida_Click;
        }

        private async void FrmAlertas_Load(object sender, EventArgs e)
        {
            await CargarAlertasAsync();
        }

        private async Task CargarAlertasAsync()
        {
            await UiHelper.EjecutarConCargaAsync(
                this,
                new Control[] { btnRefrescar, btnMarcarLeida },
                async () =>
                {
                    List<AlertaDto> alertas = await _alertaApi.ListarActivasAsync() ?? new List<AlertaDto>();

                    dgvAlertas.DataSource = null;
                    dgvAlertas.DataSource = alertas;

                    ConfigurarColumnasAlertas();
                    if (btnMarcarLeida != null)
                        btnMarcarLeida.Enabled = alertas.Count > 0;
                },
                "Alertas");
        }

        private void ConfigurarColumnasAlertas()
        {
            if (dgvAlertas.Columns.Count == 0) return;

            if (dgvAlertas.Columns[nameof(AlertaDto.IdAlerta)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.IdAlerta)].Visible = false;

            if (dgvAlertas.Columns[nameof(AlertaDto.Tipo)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.Tipo)].HeaderText = "Tipo";

            if (dgvAlertas.Columns[nameof(AlertaDto.Mensaje)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.Mensaje)].HeaderText = "Detalle / Alerta";

            if (dgvAlertas.Columns[nameof(AlertaDto.Fecha)] != null)
            {
                dgvAlertas.Columns[nameof(AlertaDto.Fecha)].HeaderText = "Fecha";
                dgvAlertas.Columns[nameof(AlertaDto.Fecha)].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dgvAlertas.Columns[nameof(AlertaDto.Leida)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.Leida)].HeaderText = "Leída";
        }

        private async void btnMarcarLeida_Click(object sender, EventArgs e)
        {
            if (dgvAlertas.CurrentRow?.DataBoundItem is not AlertaDto seleccionada)
            {
                MessageBox.Show(
                    "Seleccione una alerta de la lista.",
                    "Selección requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            await UiHelper.EjecutarConCargaAsync(
                this,
                new Control[] { btnRefrescar, btnMarcarLeida },
                async () =>
                {
                    await _alertaApi.MarcarLeidaAsync(seleccionada.IdAlerta);
                    await CargarAlertasAsync();
                },
                "Alertas");
        }

        private async void btnRefrescar_Click(object sender, EventArgs e)
        {
            await CargarAlertasAsync();
        }
    }
}
