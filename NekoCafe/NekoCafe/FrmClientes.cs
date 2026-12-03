using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace NekoCafe
{
    public partial class FrmClientes : Form
    {
        ClienteBD clienteBD = new ClienteBD();
        // Asumiendo que ya tienes tu clase BitacoraBD:
        // BitacoraBD bitacoraBD = new BitacoraBD(); 

        public FrmClientes()
        {
            InitializeComponent();



        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarGrid();
        }

        private void CargarGrid()
        {
            dgvClientes.DataSource = clienteBD.Listar();
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtBuscar.Clear();
            txtNombre.Focus();
        }

        // ==========================================
        // VALIDACIONES DEL MANUAL
        // ==========================================
        private bool ValidarFormulario()
        {
            // 1. Nombre y cédula obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("La cédula es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }
            // 2. Teléfono OBLIGATORIO y solo números/guiones
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }
            else if (!Regex.IsMatch(txtTelefono.Text, @"^[0-9\-]+$"))
            {
                MessageBox.Show("El teléfono solo puede contener números y guiones.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            // 3. Correo: si se llena, debe tener @ y .
            if (!string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                if (!txtCorreo.Text.Contains("@") || !txtCorreo.Text.Contains("."))
                {
                    MessageBox.Show("El formato del correo es inválido. Debe contener '@' y un punto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCorreo.Focus();
                    return false;
                }
            }

            return true;
        }

        private Cliente LeerFormulario()
        {
            Cliente c = new Cliente();
            c.Nombre = txtNombre.Text.Trim();
            c.Cedula = txtCedula.Text.Trim();
            c.Telefono = txtTelefono.Text.Trim();
            c.Correo = txtCorreo.Text.Trim();
            return c;
        }

        // BOTONES CRUD Y MANEJO DE ERRORES SQL
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario()) return;

                Cliente nuevo = LeerFormulario();
                if (clienteBD.Insertar(nuevo))
                {
                    MessageBox.Show("Cliente registrado con éxito.");
                    // bitacoraBD.Registrar("CREAR", "Clientes", "Se registró el cliente: " + nuevo.Nombre);
                    CargarGrid();
                    Limpiar();
                }
            }
            catch (SqlException sqlEx)
            {
                // Error 2627: Violación de restricción UNIQUE (Cédula duplicada)
                if (sqlEx.Number == 2627)
                    MessageBox.Show("Ya existe un cliente registrado con esa misma cédula.", "Error de duplicidad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Error de base de datos: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Seleccione un cliente de la lista para actualizar.");
                    return;
                }

                if (!ValidarFormulario()) return;

                Cliente editado = LeerFormulario();
                editado.IdCliente = Convert.ToInt32(txtId.Text);

                if (clienteBD.Actualizar(editado))
                {
                    MessageBox.Show("Cliente actualizado con éxito.");
                    // bitacoraBD.Registrar("EDITAR", "Clientes", "Se actualizó el cliente con ID: " + editado.IdCliente);
                    CargarGrid();
                    Limpiar();
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627)
                    MessageBox.Show("La cédula ingresada ya pertenece a otro cliente.", "Error de duplicidad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Error de base de datos: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Seleccione un cliente de la lista para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que desea eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);
                    if (clienteBD.Eliminar(id))
                    {
                        MessageBox.Show("Cliente eliminado correctamente.");
                        // bitacoraBD.Registrar("ELIMINAR", "Clientes", "Se eliminó el cliente con ID: " + id);
                        CargarGrid();
                        Limpiar();
                    }
                }
                catch (SqlException sqlEx)
                {
                    // Error 547: Violación de Foreign Key (Adopciones o reservas)
                    if (sqlEx.Number == 547)
                        MessageBox.Show("No se puede eliminar: Este cliente ya tiene adopciones o reservas registradas en el sistema.", "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    else
                        MessageBox.Show("Error de BD: " + sqlEx.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error del sistema: " + ex.Message);
                }
            }
        }

        // BÚSQUEDA Y SELECCIÓN
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Busca automáticamente mientras el usuario escribe (por Nombre o Cédula)
            dgvClientes.DataSource = clienteBD.Buscar(txtBuscar.Text.Trim());
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
                txtId.Text = fila.Cells["IdCliente"].Value.ToString();
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtCedula.Text = fila.Cells["Cedula"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grpDatos_Enter(object sender, EventArgs e)
        {

        }
    }
}