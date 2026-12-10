using System;
using System.Text.RegularExpressions;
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
    public partial class FrmClientes : Form
    {
        private readonly ClienteApi clienteApi = new ClienteApi();

        public FrmClientes()
        {
            InitializeComponent();



        }

        private async void FrmClientes_Load(object sender, EventArgs e)
        {
            await CargarGrid();
        }

        private async Task CargarGrid(string filtro = "")
        {
            dgvClientes.DataSource = await clienteApi.ListarAsync(filtro);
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

        private ClienteDto LeerFormulario()
        {
            ClienteDto c = new ClienteDto();
            c.NombreCompleto = txtNombre.Text.Trim();
            c.Cedula = txtCedula.Text.Trim();
            c.Telefono = txtTelefono.Text.Trim();
            c.Correo = txtCorreo.Text.Trim();
            return c;
        }

        // BOTONES CRUD Y MANEJO DE ERRORES SQL
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario()) return;

                ClienteDto nuevo = LeerFormulario();
                await clienteApi.CrearAsync(nuevo);
                MessageBox.Show("Cliente registrado con éxito.");
                await CargarGrid();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Seleccione un cliente de la lista para actualizar.");
                    return;
                }

                if (!ValidarFormulario()) return;

                ClienteDto editado = LeerFormulario();
                editado.IdCliente = Convert.ToInt32(txtId.Text);

                await clienteApi.ActualizarAsync(editado.IdCliente, editado);
                MessageBox.Show("Cliente actualizado con éxito.");
                await CargarGrid();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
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
                    await clienteApi.EliminarAsync(id);
                    MessageBox.Show("Cliente eliminado correctamente.");
                    await CargarGrid();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error del sistema: " + ex.Message);
                }
            }
        }

        // BÚSQUEDA Y SELECCIÓN
        private async void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Busca automáticamente mientras el usuario escribe (por Nombre o Cédula)
            await CargarGrid(txtBuscar.Text.Trim());
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
                txtId.Text = fila.Cells["IdCliente"].Value.ToString();
                txtNombre.Text = fila.Cells["NombreCompleto"].Value.ToString();
                txtCedula.Text = fila.Cells["Cedula"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtCorreo.Text = dgvClientes.Rows[e.RowIndex].Cells["Correo"].Value?.ToString() ?? "";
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