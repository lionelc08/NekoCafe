using System;
using System.Drawing;
using System.Windows.Forms;

namespace NekoCafe
{
    partial class FrmInventario
    {
        // Declaración de todos los controles
        private TabControl tabInventario;
        private TabPage tabProductos, tabPedidos;
        
        private TextBox txtIdProducto, txtNombreProducto, txtPrecio, txtBuscarProducto;
        private ComboBox cboCategoria;
        private NumericUpDown nudStock;
        private DataGridView dgvProductos;
        private Button btnNuevoProducto, btnGuardarProducto, btnActualizarProducto, btnEliminarProducto;

        private TextBox txtIdPedido, txtProveedor, txtEmpleado, txtCosto;
        private DateTimePicker dtpFechaPedido;
        private ComboBox cboProducto, cboFiltroPedido;
        private NumericUpDown nudCantidad;
        private Button btnAgregarItem, btnQuitarItem, btnGuardarPedido;
        private DataGridView dgvDetalle, dgvPedidos;
        private Label lblTotal;
        private Button btnRecibirPedido, btnCancelarPedido, btnCerrar;

        // Metodo minimo: la interfaz se construye en FrmInventario.Interfaz.cs
        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // FrmInventario
            // 
            ClientSize = new Size(278, 244);
            Name = "FrmInventario";
            Load += FrmInventario_Load;
            ResumeLayout(false);
        }
    }
}
