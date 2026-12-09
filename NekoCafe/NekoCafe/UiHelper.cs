using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using NekoCafe.Servicios;

namespace NekoCafe
{
    public static class UiHelper
    {
        public static async Task EjecutarConCargaAsync(
            Form form,
            Control boton,
            Func<Task> accion,
            string tituloError = "Aviso")
        {
            Control[] controles = boton != null ? new[] { boton } : Array.Empty<Control>();
            await EjecutarConCargaAsync(form, controles, accion, tituloError);
        }

        public static async Task EjecutarConCargaAsync(
            Form form,
            IEnumerable<Control> controlesBloqueables,
            Func<Task> accion,
            string tituloError = "Aviso")
        {
            if (accion == null) return;

            List<Control> controles = controlesBloqueables?
                .Where(c => c != null && !c.IsDisposed)
                .Distinct()
                .ToList() ?? new List<Control>();

            Dictionary<Control, bool> estadoPrevio = controles.ToDictionary(c => c, c => c.Enabled);
            Cursor cursorPrevio = form != null && !form.IsDisposed ? form.Cursor : Cursors.Default;

            try
            {
                if (form != null && !form.IsDisposed)
                    form.Cursor = Cursors.WaitCursor;

                foreach (Control c in controles)
                    c.Enabled = false;

                await accion();
            }
            catch (ApiException ex)
            {
                MostrarError(form, ex.Message, tituloError);
            }
            catch (Exception ex)
            {
                MostrarError(form, ex.Message, tituloError);
            }
            finally
            {
                foreach (KeyValuePair<Control, bool> kvp in estadoPrevio)
                {
                    if (!kvp.Key.IsDisposed)
                        kvp.Key.Enabled = kvp.Value;
                }

                if (form != null && !form.IsDisposed)
                    form.Cursor = cursorPrevio;
            }
        }

        private static void MostrarError(Form form, string mensaje, string titulo)
        {
            string texto = string.IsNullOrWhiteSpace(mensaje)
                ? "Ocurrió un error inesperado al comunicarse con el servidor."
                : mensaje;

            if (form != null && !form.IsDisposed && form.InvokeRequired)
            {
                form.Invoke(new Action(() =>
                    MessageBox.Show(form, texto, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)));
            }
            else if (form != null && !form.IsDisposed)
            {
                MessageBox.Show(form, texto, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(texto, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}