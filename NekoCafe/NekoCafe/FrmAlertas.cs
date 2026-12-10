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
                    if (btnMarcarLeida != null);
                    
                },
                "Alertas");
        }

        private void ConfigurarColumnasAlertas()
        {
            if (dgvAlertas.Columns.Count == 0) return;

            if (dgvAlertas.Columns[nameof(AlertaDto.ReferenciaId)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.ReferenciaId)]!.Visible = false;

            if (dgvAlertas.Columns[nameof(AlertaDto.Tipo)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.Tipo)]!.HeaderText = "Tipo";

            if (dgvAlertas.Columns[nameof(AlertaDto.Severidad)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.Severidad)]!.HeaderText = "Severidad";

            if (dgvAlertas.Columns[nameof(AlertaDto.Mensaje)] != null)
                dgvAlertas.Columns[nameof(AlertaDto.Mensaje)]!.HeaderText = "Detalle / Alerta";
        }


        private async void btnRefrescar_Click(object sender, EventArgs e)
        {
            await CargarAlertasAsync();
        }
    }
}
