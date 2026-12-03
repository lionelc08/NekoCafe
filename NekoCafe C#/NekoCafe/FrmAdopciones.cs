using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NekoCafe
{
    public partial class FrmAdopciones : Form
    {
        private AdopcionBD adopcionBD = new AdopcionBD();
        private GatoBD gatoBD = new GatoBD();       // Clase de Persona 2
        private ClienteBD clienteBD = new ClienteBD(); // Clase de Persona 2
        public FrmAdopciones()
        {
            InitializeComponent();
        }

        private void FrmAdopciones_Load(object sender, EventArgs e)
        {
            //Carga el nombre del usuario logueado en la aplicación si existe Sesion
            txtEmpleado.Text = Sesion.UsuarioActual != null ? Sesion.UsuarioActual.NombreCompleto : "Empleado en Turno";

            CargarCombosTemporal();
            CargarListado();
        }

        private void CargarCombosTemporal()
        {
            try
            {
                // Usa Buscar("", "Disponible") de GatoBD para obtener solo gatos disponibles
                DataTable dtGatos = gatoBD.Buscar("", "Disponible");
                cboGato.DataSource = dtGatos;
                cboGato.DisplayMember = "Nombre";
                cboGato.ValueMember = "IdGato";
                cboGato.SelectedIndex = -1;

                // Usa Listar() de ClienteBD
                DataTable dtClientes = clienteBD.Listar();
                cboCliente.DataSource = dtClientes;
                cboCliente.DisplayMember = "Nombre";
                cboCliente.ValueMember = "IdCliente";
                cboCliente.SelectedIndex = -1;

                if (dtGatos.Rows.Count == 0)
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

        private void CargarListado()
        {
            try
            {
                dgvAdopciones.DataSource = adopcionBD.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de adopciones: " + ex.Message,
                                "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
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
                Adopcion adopcion = new Adopcion
                {
                    IdGato = Convert.ToInt32(cboGato.SelectedValue),
                    IdCliente = Convert.ToInt32(cboCliente.SelectedValue),
                    IdUsuario = Sesion.UsuarioActual != null ? Sesion.UsuarioActual.IdUsuario : 1,
                    Fecha = dtpFecha.Value.Date,
                    Observaciones = txtObservaciones.Text.Trim()
                };

                if (adopcionBD.Registrar(adopcion))
                {
                    // Registrar acción en Bitácora del Sistema
                    new BitacoraBD().Registrar("ADOPCION", "Adopciones",
                        $"Adopción registrada para el Gato ID {adopcion.IdGato} por el Cliente ID {adopcion.IdCliente}");

                    MessageBox.Show("¡La adopción ha sido registrada exitosamente!", "Proceso Completado",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarFormulario();
                    CargarListado();
                }
                else
                {
                    MessageBox.Show("No se pudo completar el registro de la adopción.", "Atención",
                                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al procesar la transacción: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dgvAdopciones.DataSource = adopcionBD.Buscar(txtBuscar.Text.Trim());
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
