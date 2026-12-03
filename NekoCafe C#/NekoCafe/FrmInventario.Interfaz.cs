using System.Drawing;
using System.Windows.Forms;

namespace NekoCafe
{
    public partial class FrmInventario
    {
        private void ConstruirInterfaz()
        {
            this.Text = "Inventario del café";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            tabInventario = new TabControl { Dock = DockStyle.Fill };
            tabProductos = new TabPage("Productos");
            tabPedidos = new TabPage("Pedidos de restock");
            tabInventario.TabPages.Add(tabProductos);
            tabInventario.TabPages.Add(tabPedidos);
            this.Controls.Add(tabInventario);

            // --- PESTAÑA PRODUCTOS ---
            int y = 20;
            tabProductos.Controls.Add(new Label { Text = "Id:", Location = new Point(20, y), AutoSize = true });
            txtIdProducto = new TextBox { Location = new Point(100, y), ReadOnly = true, Width = 50 };
            tabProductos.Controls.Add(txtIdProducto);

            y += 30;
            tabProductos.Controls.Add(new Label { Text = "Nombre:", Location = new Point(20, y), AutoSize = true });
            txtNombreProducto = new TextBox { Location = new Point(100, y), MaxLength = 80, Width = 200 };
            tabProductos.Controls.Add(txtNombreProducto);

            y += 30;
            tabProductos.Controls.Add(new Label { Text = "Categoría:", Location = new Point(20, y), AutoSize = true });
            cboCategoria = new ComboBox { Location = new Point(100, y), DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            cboCategoria.Items.AddRange(new object[] { "Bebidas", "Postres", "Snacks" });
            tabProductos.Controls.Add(cboCategoria);

            y += 30;
            tabProductos.Controls.Add(new Label { Text = "Precio:", Location = new Point(20, y), AutoSize = true });
            txtPrecio = new TextBox { Location = new Point(100, y), Width = 100 };
            tabProductos.Controls.Add(txtPrecio);

            y += 30;
            tabProductos.Controls.Add(new Label { Text = "Stock:", Location = new Point(20, y), AutoSize = true });
            nudStock = new NumericUpDown { Location = new Point(100, y), Minimum = 0, Maximum = 9999, Width = 100 };
            tabProductos.Controls.Add(nudStock);

            int btnY = 200;
            btnNuevoProducto = new Button { Text = "Nuevo", Location = new Point(20, btnY), Width = 80 };
            btnGuardarProducto = new Button { Text = "Guardar", Location = new Point(110, btnY), Width = 80 };
            btnActualizarProducto = new Button { Text = "Actualizar", Location = new Point(200, btnY), Width = 80 };
            btnEliminarProducto = new Button { Text = "Eliminar", Location = new Point(290, btnY), Width = 80 };
            tabProductos.Controls.AddRange(new Control[] { btnNuevoProducto, btnGuardarProducto, btnActualizarProducto, btnEliminarProducto });

            tabProductos.Controls.Add(new Label { Text = "Buscar:", Location = new Point(400, 20), AutoSize = true });
            txtBuscarProducto = new TextBox { Location = new Point(460, 18), Width = 200 };
            tabProductos.Controls.Add(txtBuscarProducto);

            dgvProductos = new DataGridView
            {
                Location = new Point(400, 50),
                Size = new Size(560, 500),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabProductos.Controls.Add(dgvProductos);

            // --- PESTAÑA PEDIDOS ---
            int py = 20;
            tabPedidos.Controls.Add(new Label { Text = "Id Pedido:", Location = new Point(20, py), AutoSize = true });
            txtIdPedido = new TextBox { Location = new Point(100, py), ReadOnly = true, Width = 50 };
            tabPedidos.Controls.Add(txtIdPedido);

            py += 30;
            tabPedidos.Controls.Add(new Label { Text = "Proveedor:", Location = new Point(20, py), AutoSize = true });
            txtProveedor = new TextBox { Location = new Point(100, py), MaxLength = 100, Width = 200 };
            tabPedidos.Controls.Add(txtProveedor);

            py += 30;
            tabPedidos.Controls.Add(new Label { Text = "Empleado:", Location = new Point(20, py), AutoSize = true });
            txtEmpleado = new TextBox { Location = new Point(100, py), ReadOnly = true, Width = 200 };
            tabPedidos.Controls.Add(txtEmpleado);

            py += 30;
            tabPedidos.Controls.Add(new Label { Text = "Fecha:", Location = new Point(20, py), AutoSize = true });
            dtpFechaPedido = new DateTimePicker { Location = new Point(100, py), Format = DateTimePickerFormat.Short, Width = 100 };
            tabPedidos.Controls.Add(dtpFechaPedido);

            py += 30;
            tabPedidos.Controls.Add(new Label { Text = "Producto:", Location = new Point(20, py), AutoSize = true });
            cboProducto = new ComboBox { Location = new Point(100, py), DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            tabPedidos.Controls.Add(cboProducto);

            py += 30;
            tabPedidos.Controls.Add(new Label { Text = "Cantidad:", Location = new Point(20, py), AutoSize = true });
            nudCantidad = new NumericUpDown { Location = new Point(100, py), Minimum = 1, Maximum = 9999, Width = 100 };
            tabPedidos.Controls.Add(nudCantidad);

            py += 30;
            tabPedidos.Controls.Add(new Label { Text = "Costo:", Location = new Point(20, py), AutoSize = true });
            txtCosto = new TextBox { Location = new Point(100, py), Width = 100 };
            tabPedidos.Controls.Add(txtCosto);

            py += 40;
            btnAgregarItem = new Button { Text = "Agregar item", Location = new Point(20, py), Width = 100 };
            btnQuitarItem = new Button { Text = "Quitar item", Location = new Point(130, py), Width = 100 };
            tabPedidos.Controls.AddRange(new Control[] { btnAgregarItem, btnQuitarItem });

            py += 40;
            dgvDetalle = new DataGridView
            {
                Location = new Point(20, py),
                Size = new Size(400, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabPedidos.Controls.Add(dgvDetalle);

            lblTotal = new Label { Text = "Total: 0.00", Location = new Point(20, py + 210), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            tabPedidos.Controls.Add(lblTotal);

            btnGuardarPedido = new Button { Text = "Guardar pedido", Location = new Point(20, py + 240), Width = 120, Height = 30 };
            tabPedidos.Controls.Add(btnGuardarPedido);

            cboFiltroPedido = new ComboBox { Location = new Point(450, 20), DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            cboFiltroPedido.Items.AddRange(new object[] { "Todos", "Pendiente", "Recibido", "Cancelado" });
            cboFiltroPedido.SelectedIndex = 0;
            tabPedidos.Controls.Add(cboFiltroPedido);

            dgvPedidos = new DataGridView
            {
                Location = new Point(450, 50),
                Size = new Size(510, 450),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabPedidos.Controls.Add(dgvPedidos);

            btnRecibirPedido = new Button { Text = "Recibir pedido", Location = new Point(450, 510), Width = 120, Enabled = false };
            btnCancelarPedido = new Button { Text = "Cancelar pedido", Location = new Point(580, 510), Width = 120, Enabled = false };
            btnCerrar = new Button { Text = "Cerrar", Location = new Point(710, 510), Width = 100 };
            tabPedidos.Controls.AddRange(new Control[] { btnRecibirPedido, btnCancelarPedido, btnCerrar });
        }
    }
}
