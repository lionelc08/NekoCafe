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
        UsuarioBD usuarioBD = new UsuarioBD();
        BitacoraBD bitacoraBD = new BitacoraBD();
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtContraseña.Text;

            if (usuario == "" || password == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Usuario u = usuarioBD.Login(usuario, password);

                if (u != null)
                {
                    Sesion.Iniciar(u);
                    bitacoraBD.Registrar("LOGIN", "Login", "Inicio de sesión de " + u.NombreUsuario);
                    DialogResult = DialogResult.OK;   // Program.cs abre el formulario principal
                    Close();
                }
                else
                {
                    bitacoraBD.Registrar("LOGIN_FALLIDO", "Login", "Intento fallido con el usuario: " + usuario);
                    MessageBox.Show("Usuario o contraseña incorrectos, o el usuario está inactivo.",
                        "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContraseña.Clear();
                    txtContraseña.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar con la base de datos:\n" + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

