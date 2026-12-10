using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using NekoCafe.DTOs;
using NekoCafe.Servicios;

namespace NekoCafe
{
    [DesignerCategory("Code")]
    public class FrmMatch : Form
    {
        private readonly ComboBox cboSexo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        private readonly ComboBox cboEtapa = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
        private readonly CheckBox chkOtrosGatos = new() { Text = "Tengo otros gatos", AutoSize = true };
        private readonly CheckBox chkNinos = new() { Text = "Hay niños en casa", AutoSize = true };
        private readonly CheckBox chkCalma = new() { Text = "Busco un gato tranquilo", AutoSize = true };
        private readonly Button btnBuscar = new() { Text = "Buscar compatibles", AutoSize = true };
        private readonly DataGridView dgv = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        public FrmMatch()
        {
            Text = "Match de Adopción";
            Width = 900;
            Height = 500;

            cboSexo.Items.AddRange(new object[] { "Cualquiera", "Hembra", "Macho" });
            cboEtapa.Items.AddRange(new object[] { "Cualquiera", "Cachorro", "Joven", "Adulto" });
            cboSexo.SelectedIndex = 0;
            cboEtapa.SelectedIndex = 0;

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(8) };
            panel.Controls.Add(new Label { Text = "Sexo:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            panel.Controls.Add(cboSexo);
            panel.Controls.Add(new Label { Text = "Edad:", AutoSize = true, Padding = new Padding(10, 6, 0, 0) });
            panel.Controls.Add(cboEtapa);
            panel.Controls.Add(chkOtrosGatos);
            panel.Controls.Add(chkNinos);
            panel.Controls.Add(chkCalma);
            panel.Controls.Add(btnBuscar);

            Controls.Add(dgv);
            Controls.Add(panel);

            btnBuscar.Click += btnBuscar_Click;
        }

        private async void btnBuscar_Click(object? sender, EventArgs e)
        {
            var req = new MatchRequestDto
            {
                SexoPreferido = cboSexo.SelectedIndex == 1 ? "H" : cboSexo.SelectedIndex == 2 ? "M" : null,
                EtapaEdad = cboEtapa.SelectedItem?.ToString() == "Cualquiera" ? null : cboEtapa.SelectedItem?.ToString(),
                TieneOtrosGatos = chkOtrosGatos.Checked,
                HayNinosEnCasa = chkNinos.Checked,
                BuscaCalma = chkCalma.Checked
            };

            await UiHelper.EjecutarConCargaAsync(this, new Control[] { btnBuscar }, async () =>
            {
                var lista = await ApiClient.PostAsync<MatchRequestDto, List<MatchAdopcionDto>>("publico/match", req);
                dgv.DataSource = lista ?? new List<MatchAdopcionDto>();

                if (dgv.Columns["IdGato"] != null)
                    dgv.Columns["IdGato"]!.Visible = false;
                if (dgv.Columns["RazaNombre"] != null)
                    dgv.Columns["RazaNombre"]!.HeaderText = "Raza";
                if (dgv.Columns["Compatibilidad"] != null)
                    dgv.Columns["Compatibilidad"]!.HeaderText = "Compatibilidad %";
            }, "Match");
        }
    }
}