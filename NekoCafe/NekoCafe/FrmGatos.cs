using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using NekoCafe.DTOs;
using NekoCafe.Servicios;

namespace NekoCafe
{
    public partial class FrmGatos : Form
    {
        private readonly GatoApi gatoApi = new GatoApi();
        private readonly RazaApi razaApi = new RazaApi();
        private string rutaImagenSeleccionada = "";

        public FrmGatos()
        {
            InitializeComponent();
        }

        // ==========================================
        // 1. EVENTO LOAD (Al abrir el formulario)
        // ==========================================
        private async void FrmGatos_Load(object sender, EventArgs e)
        {
            dtpNacimiento.MaxDate = DateTime.Now;
            await CargarCombos();
            await CargarGrid();
        }

        private async Task CargarCombos()
        {
            cboRaza.DataSource = await razaApi.ListarAsync();
            cboRaza.DisplayMember = "Nombre";
            cboRaza.ValueMember = "IdRaza";
            cboRaza.SelectedIndex = -1;
        }

        private async Task CargarGrid()
        {
            dgvGatos.DataSource = await gatoApi.ListarAsync();
            OcultarColumnaImagen();
        }

        private void OcultarColumnaImagen()
        {
            if (dgvGatos.Columns["ImagenRuta"] != null)
                dgvGatos.Columns["ImagenRuta"].Visible = false;
        }

        /// <summary>
        /// Ubica la carpeta raíz del proyecto (donde está el .csproj) y crea ImagenesRazas ahí.
        /// </summary>
        private string ObtenerCarpetaProyectoImagenes()
        {
            DirectoryInfo dir = new DirectoryInfo(Application.StartupPath);
            while (dir != null && dir.GetFiles("*.csproj").Length == 0)
            {
                dir = dir.Parent;
            }

            string raizProyecto = dir != null ? dir.FullName : Application.StartupPath;
            string carpeta = Path.Combine(raizProyecto, "Resources", "Razas");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            return carpeta;
        }

        // ==========================================
        // 2. MÉTODOS DE APOYO
        // ==========================================
        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtNuevaRaza.Clear();
            cboRaza.SelectedIndex = -1;
            cboEstado.SelectedIndex = -1;
            rdoMacho.Checked = false;
            rdoHembra.Checked = false;

            DateTime fechaActual = DateTime.Now;
            dtpNacimiento.MaxDate = fechaActual;
            dtpNacimiento.Value = fechaActual;
            dtpIngreso.Value = fechaActual;

            rutaImagenSeleccionada = "";
            picRaza.Image = null;
            btnGuardar.Enabled = true;

            txtNombre.Focus();
        }

        private GatoDto LeerFormulario()
        {
            GatoDto g = new GatoDto();
            g.Nombre = txtNombre.Text.Trim();
            g.IdRaza = Convert.ToInt32(cboRaza.SelectedValue);
            g.FechaNacimiento = dtpNacimiento.Value;
            g.FechaIngreso = dtpIngreso.Value;
            g.Sexo = rdoMacho.Checked ? "M" : "H";
            g.Estado = cboEstado.SelectedItem.ToString();

            return g;
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.");
                txtNombre.Focus();
                return false;
            }
            if (cboRaza.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una raza.");
                cboRaza.Focus();
                return false;
            }
            if (!rdoMacho.Checked && !rdoHembra.Checked)
            {
                MessageBox.Show("Debe elegir el sexo del gato.");
                return false;
            }
            if (dtpIngreso.Value.Date < dtpNacimiento.Value.Date)
            {
                MessageBox.Show("La fecha de ingreso no puede ser anterior al nacimiento.");
                return false;
            }
            if (cboEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un estado.");
                cboEstado.Focus();
                return false;
            }
            if (cboEstado.SelectedItem.ToString() == "Adoptado")
            {
                MessageBox.Show("El estado 'Adoptado' no se asigna manualmente. Use el módulo de Adopciones.");
                return false;
            }

            return true;
        }

        // ==========================================
        // 3. EVENTOS DE LOS BOTONES (CRUD)
        // ==========================================
        private async void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            await CargarGrid();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario()) return;

                GatoDto nuevo = LeerFormulario();
                await gatoApi.CrearAsync(nuevo);
                MessageBox.Show("Gato registrado con éxito.");
                await CargarGrid();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private async void Actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Seleccione un gato de la lista para actualizar.");
                    return;
                }

                if (!ValidarFormulario()) return;

                GatoDto editado = LeerFormulario();
                editado.IdGato = Convert.ToInt32(txtId.Text);

                await gatoApi.ActualizarAsync(editado.IdGato, editado);
                MessageBox.Show("Gato actualizado con éxito.");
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
                MessageBox.Show("Seleccione un gato de la lista para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que desea eliminar este gato?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtId.Text);
                    await gatoApi.EliminarAsync(id);
                    MessageBox.Show("Gato eliminado correctamente.");
                    await CargarGrid();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error del sistema: " + ex.Message);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ==========================================
        // 4. SELECCIONAR DESDE LA TABLA (CellClick)
        // ==========================================
        private void dgvGatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow fila = dgvGatos.Rows[e.RowIndex];

                txtId.Text = fila.Cells["IdGato"].Value?.ToString() ?? "";
                txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
                cboRaza.Text = fila.Cells["Raza"].Value?.ToString() ?? "";

                if (fila.Cells["FechaNacimiento"].Value != null && fila.Cells["FechaNacimiento"].Value != DBNull.Value)
                    dtpNacimiento.Value = Convert.ToDateTime(fila.Cells["FechaNacimiento"].Value);

                if (fila.Cells["FechaIngreso"].Value != null && fila.Cells["FechaIngreso"].Value != DBNull.Value)
                    dtpIngreso.Value = Convert.ToDateTime(fila.Cells["FechaIngreso"].Value);

                string sexo = fila.Cells["Sexo"].Value?.ToString() ?? "";
                rdoMacho.Checked = (sexo == "M");
                rdoHembra.Checked = (sexo == "H");

                cboEstado.Text = fila.Cells["Estado"].Value?.ToString() ?? "";

                string rutaRelativa = "";
                if (dgvGatos.Columns["ImagenRuta"] != null)
                    rutaRelativa = fila.Cells["ImagenRuta"].Value?.ToString() ?? "";

                MostrarImagenRaza(rutaRelativa);

                btnGuardar.Enabled = false;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar el gato: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarImagenRaza(string rutaRelativa)
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa))
            {
                picRaza.Image = null;
                return;
            }

            string nombreArchivo = Path.GetFileName(rutaRelativa);
            string rutaEnProyecto = Path.Combine(ObtenerCarpetaProyectoImagenes(), nombreArchivo);
            string rutaEnBin = Path.Combine(Application.StartupPath, rutaRelativa);

            string rutaFinal = File.Exists(rutaEnProyecto) ? rutaEnProyecto : rutaEnBin;

            if (File.Exists(rutaFinal))
            {
                using (var fs = new FileStream(rutaFinal, FileMode.Open, FileAccess.Read))
                {
                    picRaza.Image = Image.FromStream(fs);
                }
            }
            else
            {
                picRaza.Image = null;
            }
        }

        private void dgvGatos_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        // ==========================================
        // 5. SELECCIONAR IMAGEN Y AGREGAR RAZA
        // ==========================================
        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar imagen de la raza";
                ofd.Filter = "Imágenes (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    rutaImagenSeleccionada = ofd.FileName;
                    using (var fs = new FileStream(rutaImagenSeleccionada, FileMode.Open, FileAccess.Read))
                    {
                        picRaza.Image = Image.FromStream(fs);
                    }
                }
            }
        }

        private async void btnAgregarRaza_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNuevaRaza.Text))
                {
                    MessageBox.Show("Por favor, escriba el nombre de la nueva raza.");
                    txtNuevaRaza.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(rutaImagenSeleccionada) || !File.Exists(rutaImagenSeleccionada))
                {
                    MessageBox.Show("Debe seleccionar una imagen obligatoriamente para la nueva raza.",
                        "Imagen requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSeleccionarImagen.Focus();
                    return;
                }


                // 1. Guardar dentro de NekoCafe\Resources\Razas\
                string carpetaProyecto = ObtenerCarpetaProyectoImagenes();
                string nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(rutaImagenSeleccionada);
                string destinoProyecto = Path.Combine(carpetaProyecto, nombreArchivo);
                File.Copy(rutaImagenSeleccionada, destinoProyecto, true);

                // 2. Copiar también a bin\Debug\...\Resources\Razas\ para disponibilidad inmediata
                string carpetaBin = Path.Combine(Application.StartupPath, "Resources", "Razas");
                if (!Directory.Exists(carpetaBin))
                    Directory.CreateDirectory(carpetaBin);
                File.Copy(rutaImagenSeleccionada, Path.Combine(carpetaBin, nombreArchivo), true);

                // 3. Guardar en SQL Server la ruta relativa
                RazaDto nuevaRaza = new RazaDto
                {
                    Nombre = txtNuevaRaza.Text.Trim(),
                    ImagenRuta = Path.Combine("Resources", "Razas", nombreArchivo)
                };

                await razaApi.CrearAsync(nuevaRaza);
                MessageBox.Show("Raza e imagen guardadas exitosamente.");
                txtNuevaRaza.Clear();
                rutaImagenSeleccionada = "";
                picRaza.Image = null;
                await CargarCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la raza: " + ex.Message);
            }
        }

        private void dtpNacimiento_ValueChanged(object sender, EventArgs e) { }
        private void dtpIngreso_ValueChanged(object sender, EventArgs e) { }

        private async void btnFiltrarRaza_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboRaza.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor, seleccione una raza de la lista para filtrar.");
                    return;
                }

                int idRaza = Convert.ToInt32(cboRaza.SelectedValue);
                List<GatoDto> gatos = await gatoApi.ListarAsync();
                dgvGatos.DataSource = gatos.FindAll(g => g.IdRaza == idRaza);
                OcultarColumnaImagen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar por raza: " + ex.Message);
            }
        }

        private async void btnFiltrarNombre_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Escriba un nombre para buscar.");
                    txtNombre.Focus();
                    return;
                }

                string nombre = txtNombre.Text.Trim();
                dgvGatos.DataSource = await gatoApi.ListarAsync(nombre);
                OcultarColumnaImagen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar por nombre: " + ex.Message);
            }
        }
    }
}