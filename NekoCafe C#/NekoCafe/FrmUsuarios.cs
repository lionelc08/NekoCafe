using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace NekoCafe
{
    public partial class FrmUsuarios : Form
    {
        private UsuarioBD usuarioBD = new UsuarioBD();
        private BitacoraBD bitacoraBD = new BitacoraBD();

        private void CargarGrid(string filtro = "")
        {
            try
            {
                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = string.IsNullOrWhiteSpace(filtro)
                    ? usuarioBD.Listar()
                    : usuarioBD.Buscar(filtro);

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

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            if (!Sesion.EsAdmin)
            {
                MessageBox.Show("Acceso denegado. Solo administradores pueden gestionar usuarios.",
                    "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            CargarGrid();
            Limpiar();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar(true)) return;

            var nuevo = new Usuario
            {
                NombreUsuario = txtNombreUsuario.Text.Trim(),
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Rol = cboRol.SelectedItem.ToString(),
                Activo = chkActivo.Checked
            };

            try
            {
                if (usuarioBD.Insertar(nuevo, txtPassword.Text))
                {
                    bitacoraBD.Registrar("CREAR", "Usuarios", "Se creó el usuario " + nuevo.NombreUsuario);
                    MessageBox.Show("Usuario registrado correctamente.");
                    CargarGrid(txtBuscar.Text.Trim());
                    Limpiar();
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    MessageBox.Show("Ese nombre de usuario ya existe. Elija otro.");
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
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Seleccione un usuario de la lista."); return; }
            int idSel = Convert.ToInt32(txtId.Text);

            if (idSel == Sesion.UsuarioActual.IdUsuario && !chkActivo.Checked)
            {
                MessageBox.Show("No puedes desactivar tu propio usuario activo.");
                chkActivo.Checked = true;
                return;
            }

            if (!Validar(false)) return;

            var editado = new Usuario
            {
                IdUsuario = idSel,
                NombreUsuario = txtNombreUsuario.Text.Trim(),
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Rol = cboRol.SelectedItem.ToString(),
                Activo = chkActivo.Checked
            };

            try
            {
                if (usuarioBD.Actualizar(editado, txtPassword.Text))
                {
                    bitacoraBD.Registrar("EDITAR", "Usuarios", "Se editó el usuario " + editado.NombreUsuario);
                    MessageBox.Show("Usuario actualizado correctamente.");
                    CargarGrid(txtBuscar.Text.Trim());
                    Limpiar();
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    MessageBox.Show("Ese nombre de usuario ya pertenece a otra cuenta.");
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
            if (string.IsNullOrEmpty(txtId.Text)) { MessageBox.Show("Seleccione un usuario de la lista."); return; }
            int idSel = Convert.ToInt32(txtId.Text);

            if (idSel == Sesion.UsuarioActual.IdUsuario)
            {
                MessageBox.Show("No puedes eliminar tu propio usuario.");
                return;
            }

            if (MessageBox.Show("¿Seguro que desea eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                if (usuarioBD.Eliminar(idSel))
                {
                    bitacoraBD.Registrar("ELIMINAR", "Usuarios", "Se eliminó el usuario " + txtNombreUsuario.Text);
                    MessageBox.Show("Usuario eliminado correctamente.");
                    CargarGrid(txtBuscar.Text.Trim());
                    Limpiar();
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547)
                {
                    if (MessageBox.Show("Este usuario tiene registros asociados y no puede eliminarse.\n¿Desea desactivarlo (Activo = 0) en su lugar?",
                        "Restricción", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        usuarioBD.Desactivar(idSel);
                        bitacoraBD.Registrar("EDITAR", "Usuarios", "Se desactivó el usuario " + txtNombreUsuario.Text);
                        MessageBox.Show("Usuario desactivado.");
                        CargarGrid(txtBuscar.Text.Trim());
                        Limpiar();
                    }
                }
                else
                    MessageBox.Show("Error de base de datos: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarGrid(txtBuscar.Text.Trim());
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario u)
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
