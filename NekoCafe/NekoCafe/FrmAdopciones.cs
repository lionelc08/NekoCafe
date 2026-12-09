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
    public partial class FrmAdopciones : Form
    {
        private readonly AdopcionApi adopcionApi = new AdopcionApi();
        private readonly GatoApi gatoApi = new GatoApi();
        private readonly ClienteApi clienteApi = new ClienteApi();
        private readonly BitacoraApi bitacoraApi = new BitacoraApi();
        public FrmAdopciones()
        {
            InitializeComponent();
        }

        private async void FrmAdopciones_Load(object sender, EventArgs e)
        {
            //Carga el nombre del usuario logueado en la aplicación si existe Sesion
            txtEmpleado.Text = string.IsNullOrWhiteSpace(Sesion.NombreCompleto) ? "Empleado en Turno" : Sesion.NombreCompleto;

            await CargarCombosTemporal();
            await CargarListado();
        }

        private async Task CargarCombosTemporal()
        {
            try
            {
                List<GatoDto> gatos = await gatoApi.ListarAsync("Disponible");
                cboGato.DataSource = gatos;
                cboGato.DisplayMember = "Nombre";
                cboGato.ValueMember = "IdGato";
                cboGato.SelectedIndex = -1;

                List<ClienteDto> clientes = await clienteApi.ListarAsync();
                cboCliente.DataSource = clientes;
                cboCliente.DisplayMember = "Nombre";
                cboCliente.ValueMember = "IdCliente";
                cboCliente.SelectedIndex = -1;

                if (gatos.Count == 0)
                {
                    btnRegistrar.Enabled = false;
                    MessageBox.Show("No hay gatos disponibles para adopción en este momento.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    btnRegistrar.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los desplegables: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarListado(string filtro = "")
        {
            try
            {
                dgvAdopciones.DataSource = await adopcionApi.ListarAsync(filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de adopciones: " + ex.Message,
                                "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas de la GUI
            if (cboGato.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione un gato de la lista.", "Campo Requerido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGato.Focus();
                return;
            }

            if (cboCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione el cliente que realizará la adopción.", "Campo Requerido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCliente.Focus();
                return;
            }

            try
            {
                CrearAdopcionDto adopcion = new CrearAdopcionDto
                {
                    IdGato = Convert.ToInt32(cboGato.SelectedValue),
                    IdCliente = Convert.ToInt32(cboCliente.SelectedValue),
                    FechaAdopcion = dtpFecha.Value.Date
                };

                await adopcionApi.RegistrarAsync(adopcion);
                await bitacoraApi.RegistrarAsync("ADOPCION", "Adopciones",
                    $"Adopción registrada para el Gato ID {adopcion.IdGato} por el Cliente ID {adopcion.IdCliente}");

                MessageBox.Show("¡La adopción ha sido registrada exitosamente!", "Proceso Completado",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                await CargarListado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al procesar la transacción: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                await CargarListado(txtBuscar.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            cboGato.SelectedIndex = -1;
            cboCliente.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
            txtObservaciones.Clear();
            cboGato.Focus();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
