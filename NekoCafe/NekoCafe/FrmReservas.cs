using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NekoCafe.DTOs;
using NekoCafe.Servicios;

namespace NekoCafe
{
    public partial class FrmReservas : Form
    {
        private readonly ReservaApi reservaApi = new ReservaApi();
        private readonly ClienteApi clienteApi = new ClienteApi();
        private readonly BitacoraApi bitacoraApi = new BitacoraApi();
        public FrmReservas()
        {
            InitializeComponent();
        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void cboEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void FrmReservas_Load(object sender, EventArgs e)
        {
            await CargarClientes();
            CargarEstados();
            await CargarListado();
            EstadoInicial();
        }

        private async Task CargarClientes()
        {
            try
            {
                cboCliente.DataSource = await clienteApi.ListarAsync();
                cboCliente.DisplayMember = "NombreCompleto";
                cboCliente.ValueMember = "IdCliente";
                cboCliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarEstados()
        {
            string[] estados = { "Pendiente", "Confirmada", "Cancelada", "Completada" };

            cboEstado.Items.Clear();
            cboEstado.Items.AddRange(estados);

            cboFiltroEstado.Items.Clear();
            cboFiltroEstado.Items.Add("Todos");
            cboFiltroEstado.Items.AddRange(estados);
            cboFiltroEstado.SelectedIndex = 0;
        }

        private async Task CargarListado(string filtro = "")
        {
            try
            {
                dgvReservas.DataSource = await reservaApi.ListarAsync(filtro);
                // Ocultar la columna auxiliar IdCliente para mantener limpia la vista
                if (dgvReservas.Columns["IdCliente"] != null)
                {
                    dgvReservas.Columns["IdCliente"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar reservas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EstadoInicial()
        {
            txtId.Clear();
            cboCliente.SelectedIndex = -1;

            // Al crear, la fecha mínima permitida es hoy
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Value = DateTime.Today;

            dtpHora.Value = DateTime.Now;
            nudPersonas.Value = 1;
            cboEstado.SelectedIndex = 0; // "Pendiente" por defecto

            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private bool ValidarCampos(bool esNuevo)
        {
            if (cboCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCliente.Focus();
                return false;
            }

            if (esNuevo && dtpFecha.Value.Date < DateTime.Today)
            {
                MessageBox.Show("La fecha de la reserva no puede ser anterior a hoy.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFecha.Focus();
                return false;
            }

            if (nudPersonas.Value < 1 || nudPersonas.Value > 20)
            {
                MessageBox.Show("La cantidad de personas debe estar entre 1 y 20.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPersonas.Focus();
                return false;
            }

            if (cboEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un estado para la reserva.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboEstado.Focus();
                return false;
            }

            return true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(true)) return;

            try
            {
                ReservaDto res = new ReservaDto
                {
                    IdCliente = Convert.ToInt32(cboCliente.SelectedValue),
                    FechaReserva = dtpFecha.Value.Date.Add(dtpHora.Value.TimeOfDay),
                    Personas = (int)nudPersonas.Value,
                    Estado = cboEstado.SelectedItem.ToString()
                };

                await reservaApi.CrearAsync(res);
                await bitacoraApi.RegistrarAsync("CREAR", "Reservas", $"Se creó reserva para {cboCliente.Text} ({res.FechaReserva:dd/MM/yyyy})");
                MessageBox.Show("Reserva registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EstadoInicial();
                await CargarListado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la reserva: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvReservas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow fila = dgvReservas.Rows[e.RowIndex];

                    // Permitir cargar fechas pasadas si se selecciona una reserva histórica para editarla
                    dtpFecha.MinDate = DateTimePicker.MinimumDateTime;

                    txtId.Text = fila.Cells["IdReserva"].Value.ToString();
                    cboCliente.SelectedValue = Convert.ToInt32(fila.Cells["IdCliente"].Value);
                    DateTime fechaReserva = Convert.ToDateTime(fila.Cells["FechaReserva"].Value);
                    dtpFecha.Value = fechaReserva.Date;
                    dtpHora.Value = DateTime.Today.Add(fechaReserva.TimeOfDay);

                    nudPersonas.Value = Convert.ToInt32(fila.Cells["Personas"].Value);
                    cboEstado.SelectedItem = fila.Cells["Estado"].Value.ToString();

                    btnGuardar.Enabled = false;
                    btnActualizar.Enabled = true;
                    btnEliminar.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al seleccionar el registro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione una reserva de la lista para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(false)) return;

            try
            {
                ReservaDto res = new ReservaDto
                {
                    IdReserva = Convert.ToInt32(txtId.Text),
                    IdCliente = Convert.ToInt32(cboCliente.SelectedValue),
                    FechaReserva = dtpFecha.Value.Date.Add(dtpHora.Value.TimeOfDay),
                    Personas = (int)nudPersonas.Value,
                    Estado = cboEstado.SelectedItem.ToString()
                };

                await reservaApi.ActualizarAsync(res.IdReserva, res);
                await bitacoraApi.RegistrarAsync("EDITAR", "Reservas", $"Se editó la reserva {res.IdReserva}");
                MessageBox.Show("Reserva actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EstadoInicial();
                await CargarListado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la reserva: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione una reserva de la lista para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Está seguro de eliminar esta reserva?", "Confirmar eliminación",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);
                    await reservaApi.EliminarAsync(id);
                    await bitacoraApi.RegistrarAsync("ELIMINAR", "Reservas", $"Se eliminó la reserva {id}");
                    MessageBox.Show("Reserva eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    EstadoInicial();
                    await CargarListado();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar la reserva: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            await Filtrar();
        }

        private async void cboFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            await Filtrar();
        }

        private async Task Filtrar()
        {
            try
            {
                string estado = cboFiltroEstado.SelectedItem != null ? cboFiltroEstado.SelectedItem.ToString() : "Todos";
                List<ReservaDto> reservas = await reservaApi.ListarAsync(txtBuscar.Text.Trim());
                if (estado != "Todos")
                    reservas = reservas.FindAll(r => r.Estado == estado);
                dgvReservas.DataSource = reservas;
                if (dgvReservas.Columns["IdCliente"] != null)
                {
                    dgvReservas.Columns["IdCliente"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
