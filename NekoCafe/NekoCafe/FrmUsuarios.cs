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
    public partial class FrmUsuarios : Form
    {   
        private readonly UsuarioApi usuarioApi = new UsuarioApi();
        private readonly BitacoraApi bitacoraApi = new BitacoraApi();

        private async Task CargarGrid(string filtro = "")
        {
            try
            {
                List<UsuarioDto> usuarios = await usuarioApi.ListarAsync();
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    usuarios = usuarios.FindAll(u =>
                        u.NombreUsuario.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                        u.NombreCompleto.Contains(filtro, StringComparison.OrdinalIgnoreCase));
                }

                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = usuarios;

                if (dgvUsuarios.Columns["PasswordHash"] != null) dgvUsuarios.Columns["PasswordHash"].Visible = false;
                if (dgvUsuarios.Columns["Password"] != null) dgvUsuarios.Columns["Password"].Visible = false;
                if (dgvUsuarios.Columns["IdUsuario"] != null) dgvUsuarios.Columns["IdUsuario"].HeaderText = "Id";
                if (dgvUsuarios.Columns["NombreUsuario"] != null) dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Usuario";
                if (dgvUsuarios.Columns["NombreCompleto"] != null) dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtNombreUsuario.Clear();
            txtNombreCompleto.Clear();
            txtPassword.Clear();
            txtConfirmar.Clear();
            cboRol.SelectedIndex = -1;
            chkActivo.Checked = true;

            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            dgvUsuarios.ClearSelection();
            txtNombreUsuario.Focus();
        }

        private bool Validar(bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text)) { MessageBox.Show("El usuario es obligatorio."); txtNombreUsuario.Focus(); return false; }
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text)) { MessageBox.Show("El nombre completo es obligatorio."); txtNombreCompleto.Focus(); return false; }
            if (cboRol.SelectedIndex < 0) { MessageBox.Show("Seleccione un rol."); cboRol.Focus(); return false; }

            if (esNuevo || !string.IsNullOrEmpty(txtPassword.Text) || !string.IsNullOrEmpty(txtConfirmar.Text))
            {
                if (txtPassword.Text.Length < 6) { MessageBox.Show("La contraseña debe tener al menos 6 caracteres."); txtPassword.Focus(); return false; }
                if (txtPassword.Text != txtConfirmar.Text) { MessageBox.Show("Las contraseñas no coinciden."); txtConfirmar.Focus(); return false; }
            }
            return true;
        }
        public FrmUsuarios()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private async void FrmUsuarios_Load(object sender, EventArgs e)
        {
            if (!Sesion.EsAdmin)
            {
                MessageBox.Show("Acceso denegado. Solo administradores pueden gestionar usuarios.",
                    "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            await CargarGrid();
            Limpiar();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar(true)) return;

            var nuevo = new UsuarioDto
            {
                NombreUsuario = txtNombreUsuario.Text.Trim(),
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Rol = cboRol.SelectedItem.ToString(),
                Activo = chkActivo.Checked,
                Password = txtPassword.Text
            };

            try
            {
                await usuarioApi.CrearAsync(nuevo);
                await bitacoraApi.RegistrarAsync("CREAR", "Usuarios", "Se creó el usuario " + nuevo.NombreUsuario);
                MessageBox.Show("Usuario registrado correctamente.");
                await CargarGrid(txtBuscar.Text.Trim());
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Seleccione un usuario de la lista."); return; }
            int idSel = Convert.ToInt32(txtId.Text);

            if (idSel == Sesion.IdUsuario && !chkActivo.Checked)
            {
                MessageBox.Show("No puedes desactivar tu propio usuario activo.");
                chkActivo.Checked = true;
                return;
            }

            if (!Validar(false)) return;

            var editado = new UsuarioDto
            {
                IdUsuario = idSel,
                NombreUsuario = txtNombreUsuario.Text.Trim(),
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Rol = cboRol.SelectedItem.ToString(),
                Activo = chkActivo.Checked,
                Password = txtPassword.Text
            };

            try
            {
                await usuarioApi.ActualizarAsync(idSel, editado);
                await bitacoraApi.RegistrarAsync("EDITAR", "Usuarios", "Se editó el usuario " + editado.NombreUsuario);
                MessageBox.Show("Usuario actualizado correctamente.");
                await CargarGrid(txtBuscar.Text.Trim());
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Seleccione un usuario de la lista."); return; }
            int idSel = Convert.ToInt32(txtId.Text);

            if (idSel == Sesion.IdUsuario)
            {
                MessageBox.Show("No puedes eliminar tu propio usuario.");
                return;
            }

            if (MessageBox.Show("¿Seguro que desea eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                await usuarioApi.EliminarAsync(idSel);
                await bitacoraApi.RegistrarAsync("ELIMINAR", "Usuarios", "Se eliminó el usuario " + txtNombreUsuario.Text);
                MessageBox.Show("Usuario eliminado correctamente.");
                await CargarGrid(txtBuscar.Text.Trim());
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private async void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            await CargarGrid(txtBuscar.Text.Trim());
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is UsuarioDto u)
            {
                txtId.Text = u.IdUsuario.ToString();
                txtNombreUsuario.Text = u.NombreUsuario;
                txtNombreCompleto.Text = u.NombreCompleto;
                cboRol.SelectedItem = u.Rol;
                chkActivo.Checked = u.Activo;
                txtPassword.Clear();
                txtConfirmar.Clear();

                btnGuardar.Enabled = false;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void lblConfirmar_Click(object sender, EventArgs e)
        {

        }
    }
}
