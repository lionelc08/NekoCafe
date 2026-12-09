using NekoCafe.DTOs;
using NekoCafe.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NekoCafe
{
    public partial class FrmLogin : Form
    {       
        public FrmLogin()
        {
            InitializeComponent();
            txtContraseña.UseSystemPasswordChar = true;
            this.AcceptButton = btnIngresar;
        }

        private async void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtContraseña.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Ingrese su usuario y contraseña.",
                    "Campos requeridos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await UiHelper.EjecutarConCargaAsync(this, btnIngresar, async () =>
            {
                var request = new LoginRequestDto
                {
                    Usuario = usuario,
                    Contrasena = password
                };

                // Como ApiClient tiene BaseAddress en .../api/, usar "auth/login" apunta a /api/auth/login
                LoginResponseDto respuesta = await ApiClient.PostAsync<LoginRequestDto, LoginResponseDto>(
                    "auth/login",
                    request);

                if (respuesta == null || string.IsNullOrWhiteSpace(respuesta.Token))
                {
                    MessageBox.Show(
                        "No se recibió un token válido del servidor.",
                        "Error de autenticación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                Sesion.Token = respuesta.Token;
                Sesion.IdUsuario = respuesta.IdUsuario;
                Sesion.NombreUsuario = string.IsNullOrWhiteSpace(respuesta.NombreUsuario) ? usuario : respuesta.NombreUsuario;
                Sesion.NombreCompleto = respuesta.NombreCompleto;
                Sesion.Rol = respuesta.Rol;

                txtContraseña.Clear();
                this.Hide();

                using (var frmPrincipal = new FrmPrincipal())
                {
                    frmPrincipal.ShowDialog();
                }

                // Al cerrar o cerrar sesión en FrmPrincipal, limpia la sesión y vuelve al login
                Sesion.Cerrar();
                this.Show();
                txtUsuario.Focus();
            }, "Inicio de sesión");
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

