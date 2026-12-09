using NekoCafe.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace NekoCafe
{
    public partial class FrmReportes : Form
    {
        private readonly ReporteApi _reporteApi = new ReporteApi();

        public FrmReportes()
        {
            InitializeComponent();
        }

        private void cboReporte_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private sealed class OpcionReporte
        {
            public string Titulo { get; set; }
            public string ClaveApi { get; set; }
            public override string ToString() => Titulo;
        }

        private void CargarCatalogoReportes()
        {
            DateTime hoy = DateTime.Today;
            dtpHasta.Value = hoy;
            dtpDesde.Value = hoy.AddDays(-30);

            cboReporte.DisplayMember = nameof(OpcionReporte.Titulo);
            cboReporte.ValueMember = nameof(OpcionReporte.ClaveApi);

            cboReporte.DataSource = new List<OpcionReporte>
    {
        new OpcionReporte { Titulo = "Adopciones por periodo", ClaveApi = "adopciones-periodo" },
        new OpcionReporte { Titulo = "Reservas por estado", ClaveApi = "reservas-estado" },
        new OpcionReporte { Titulo = "Inventario bajo stock", ClaveApi = "inventario-bajo-stock" },
        new OpcionReporte { Titulo = "Pedidos de restock", ClaveApi = "pedidos-restock" },
        new OpcionReporte { Titulo = "Actividad de usuarios", ClaveApi = "actividad-usuarios" }
    };
        }

        private async void btnGenerar_Click(object sender, EventArgs e)
        {
            if (cboReporte.SelectedItem is not OpcionReporte seleccionado)
            {
                MessageBox.Show("Seleccione un reporte.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            if (desde > hasta)
            {
                MessageBox.Show(
                    "La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.",
                    "Rango de fechas inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await UiHelper.EjecutarConCargaAsync(this, new Control[] { btnGenerar, btnExportar }, async () =>
            {
                List<Dictionary<string, JsonElement>> filas =
                    await _reporteApi.ObtenerReporteDinamicoAsync(seleccionado.ClaveApi, desde, hasta);

                dgvReporte.DataSource = null;
                dgvReporte.Columns.Clear();

                if (filas == null || filas.Count == 0)
                {
                    btnExportar.Enabled = false;
                    MessageBox.Show(
                        "No se encontraron registros para el reporte y rango seleccionados.",
                        "Sin resultados",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Recolecta todas las claves presentes en los resultados
                List<string> columnas = new List<string>();
                foreach (var fila in filas)
                {
                    foreach (string clave in fila.Keys)
                    {
                        if (!columnas.Contains(clave))
                            columnas.Add(clave);
                    }
                }

                foreach (string col in columnas)
                    dgvReporte.Columns.Add(col, FormatearEncabezado(col));

                foreach (var fila in filas)
                {
                    object[] valores = new object[columnas.Count];
                    for (int i = 0; i < columnas.Count; i++)
                    {
                        string col = columnas[i];
                        valores[i] = fila.TryGetValue(col, out JsonElement elem)
                            ? ExtraerValorLegible(elem)
                            : string.Empty;
                    }
                    dgvReporte.Rows.Add(valores);
                }

                btnExportar.Enabled = dgvReporte.Rows.Count > 0;
            }, "Generar reporte");
        }

        private static object ExtraerValorLegible(JsonElement elem)
        {
            switch (elem.ValueKind)
            {
                case JsonValueKind.String:
                    return elem.GetString();
                case JsonValueKind.Number:
                    if (elem.TryGetInt64(out long l)) return l;
                    if (elem.TryGetDecimal(out decimal dec)) return dec;
                    return elem.GetDouble();
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    return string.Empty;
                default:
                    return elem.GetRawText();
            }
        }

        private static string FormatearEncabezado(string camelOrPascal)
        {
            if (string.IsNullOrWhiteSpace(camelOrPascal)) return string.Empty;
            string conEspacios = System.Text.RegularExpressions.Regex.Replace(
                camelOrPascal,
                "([a-z])([A-Z])",
                "$1 $2");
            return char.ToUpper(conEspacios[0]) + conEspacios.Substring(1);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0 || dgvReporte.Columns.Count == 0)
            {
                MessageBox.Show("Primero genere un reporte con datos para exportar.", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombreBase = cboReporte.SelectedItem is OpcionReporte op
                ? op.ClaveApi
                : "reporte";

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Exportar reporte a CSV";
                dialog.Filter = "Archivo CSV (*.csv)|*.csv";
                dialog.DefaultExt = "csv";
                dialog.FileName = $"{nombreBase}_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                const char separador = ','; // Cambia a ';' si tu configuración regional de Excel lo prefiere
                var sb = new System.Text.StringBuilder();

                // Encabezados visibles
                var encabezados = new List<string>();
                foreach (DataGridViewColumn col in dgvReporte.Columns)
                {
                    if (col.Visible)
                        encabezados.Add(EscaparCsv(col.HeaderText, separador));
                }
                sb.AppendLine(string.Join(separador.ToString(), encabezados));

                // Filas
                foreach (DataGridViewRow row in dgvReporte.Rows)
                {
                    if (row.IsNewRow) continue;

                    var celdas = new List<string>();
                    foreach (DataGridViewColumn col in dgvReporte.Columns)
                    {
                        if (!col.Visible) continue;
                        object val = row.Cells[col.Index].Value;
                        celdas.Add(EscaparCsv(val?.ToString() ?? string.Empty, separador));
                    }
                    sb.AppendLine(string.Join(separador.ToString(), celdas));
                }

                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));

                MessageBox.Show(
                    "Reporte exportado correctamente.",
                    "Exportación completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private static string EscaparCsv(string campo, char separador)
        {
            if (string.IsNullOrEmpty(campo)) return string.Empty;

            bool requiereComillas = campo.Contains(separador)
                                    || campo.Contains('"')
                                    || campo.Contains('\n')
                                    || campo.Contains('\r');

            string limpio = campo.Replace("\"", "\"\"");
            return requiereComillas ? $"\"{limpio}\"" : limpio;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {

        }
    }
}
