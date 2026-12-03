using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NekoCafe
{
    public partial class FrmInventario : Form
    {
        private ProductoBD productoBD = new ProductoBD();
        private PedidoBD pedidoBD = new PedidoBD();
        private BitacoraBD bitacoraBD = new BitacoraBD();
        
        private int? idProductoSel = null;
        private List<DetallePedido> itemsPedido = new List<DetallePedido>();

        public FrmInventario()
        {
            InitializeComponent();
            ConstruirInterfaz();   // crea los controles en código
            ConfigurarEventos();   // Conecta los botones a la lógica
        }

        private void ConfigurarEventos()
        {
            // Eventos Productos
            btnNuevoProducto.Click += (s, e) => LimpiarProducto();
            btnGuardarProducto.Click += btnGuardarProducto_Click;
            btnActualizarProducto.Click += btnActualizarProducto_Click;
            btnEliminarProducto.Click += btnEliminarProducto_Click;
            txtBuscarProducto.TextChanged += (s, e) => CargarProductos(txtBuscarProducto.Text);
            dgvProductos.CellClick += dgvProductos_CellClick;

            // Eventos Pedidos
            btnAgregarItem.Click += btnAgregarItem_Click;
            btnQuitarItem.Click += btnQuitarItem_Click;
            btnGuardarPedido.Click += btnGuardarPedido_Click;
            cboFiltroPedido.SelectedIndexChanged += (s, e) => CargarPedidos();
            dgvPedidos.CellClick += dgvPedidos_CellClick;
            btnRecibirPedido.Click += btnRecibirPedido_Click;
            btnCancelarPedido.Click += btnCancelarPedido_Click;
            btnCerrar.Click += (s, e) => this.Close();

            // Evento Load
            this.Load += (s, e) => {
                CargarProductos();
                CargarCombos();
                txtEmpleado.Text = Sesion.UsuarioActual.NombreCompleto;
            };
        }

        private void CargarProductos(string busqueda = "")
        {
            try
            {
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = string.IsNullOrWhiteSpace(busqueda) ? productoBD.Listar() : productoBD.Buscar(busqueda);
                foreach (DataGridViewRow row in dgvProductos.Rows)
                {
                    if (row.DataBoundItem is Producto p && p.Stock < 10)
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void CargarCombos()
        {
            try
            {
                cboProducto.DataSource = null;
                cboProducto.DataSource = productoBD.Listar();
                cboProducto.DisplayMember = "Nombre";
                cboProducto.ValueMember = "IdProducto";
                cboProducto.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LimpiarProducto()
        {
            idProductoSel = null;
            txtIdProducto.Text = "";
            txtNombreProducto.Text = "";
            cboCategoria.SelectedIndex = -1;
            txtPrecio.Text = "";
            nudStock.Value = 0;
            btnGuardarProducto.Enabled = true;
            btnActualizarProducto.Enabled = false;
            btnEliminarProducto.Enabled = false;
            dgvProductos.ClearSelection();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProductos.Rows[e.RowIndex].DataBoundItem is Producto p)
            {
                idProductoSel = p.IdProducto;
                txtIdProducto.Text = p.IdProducto.ToString();
                txtNombreProducto.Text = p.Nombre;
                cboCategoria.SelectedItem = p.Categoria;
                txtPrecio.Text = p.Precio.ToString("0.00");
                nudStock.Value = p.Stock;
                btnGuardarProducto.Enabled = false;
                btnActualizarProducto.Enabled = true;
                btnEliminarProducto.Enabled = true;
            }
        }

        private void btnGuardarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text)) { MessageBox.Show("Falta el nombre."); return; }
            if (cboCategoria.SelectedIndex < 0) { MessageBox.Show("Falta la categoría."); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0) { MessageBox.Show("Precio inválido."); return; }

            var p = new Producto { Nombre = txtNombreProducto.Text.Trim(), Categoria = cboCategoria.SelectedItem.ToString(), Precio = precio, Stock = (int)nudStock.Value };
            try
            {
                productoBD.Insertar(p);
                bitacoraBD.Registrar("CREAR", "Inventario", "Se creó el producto " + p.Nombre);
                MessageBox.Show("Producto guardado.");
                CargarProductos();
                CargarCombos();
                LimpiarProducto();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnActualizarProducto_Click(object sender, EventArgs e)
        {
            if (idProductoSel == null) { MessageBox.Show("Seleccione un producto."); return; }
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text)) { MessageBox.Show("Falta el nombre."); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0) { MessageBox.Show("Precio inválido."); return; }

            var p = new Producto { IdProducto = idProductoSel.Value, Nombre = txtNombreProducto.Text.Trim(), Categoria = cboCategoria.SelectedItem.ToString(), Precio = precio, Stock = (int)nudStock.Value };
            try
            {
                productoBD.Actualizar(p);
                bitacoraBD.Registrar("EDITAR", "Inventario", "Se editó el producto " + p.Nombre);
                MessageBox.Show("Producto actualizado.");
                CargarProductos();
                CargarCombos();
                LimpiarProducto();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (idProductoSel == null) { MessageBox.Show("Seleccione un producto."); return; }
            if (MessageBox.Show("¿Eliminar el producto?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                productoBD.Eliminar(idProductoSel.Value);
                bitacoraBD.Registrar("ELIMINAR", "Inventario", "Se eliminó el producto Id " + idProductoSel);
                MessageBox.Show("Producto eliminado.");
                CargarProductos();
                CargarCombos();
                LimpiarProducto();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAgregarItem_Click(object sender, EventArgs e)
        {
            if (cboProducto.SelectedIndex < 0) { MessageBox.Show("Seleccione un producto."); return; }
            if (!decimal.TryParse(txtCosto.Text, out decimal costo) || costo <= 0) { MessageBox.Show("Costo inválido."); return; }

            var prod = (Producto)cboProducto.SelectedItem;
            int cant = (int)nudCantidad.Value;

            var existente = itemsPedido.FirstOrDefault(i => i.IdProducto == prod.IdProducto);
            if (existente != null)
            {
                existente.Cantidad += cant;
                existente.CostoUnitario = costo;
            }
            else
            {
                itemsPedido.Add(new DetallePedido { IdProducto = prod.IdProducto, NombreProducto = prod.Nombre, Cantidad = cant, CostoUnitario = costo });
            }
            RefrescarDetalle();
        }

        private void btnQuitarItem_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow?.DataBoundItem is DetallePedido d)
            {
                itemsPedido.Remove(d);
                RefrescarDetalle();
            }
        }

        private void RefrescarDetalle()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = itemsPedido;
            if (dgvDetalle.Columns["IdPedido"] != null) dgvDetalle.Columns["IdPedido"].Visible = false;
            if (dgvDetalle.Columns["IdProducto"] != null) dgvDetalle.Columns["IdProducto"].Visible = false;
            if (dgvDetalle.Columns["NombreProducto"] != null) dgvDetalle.Columns["NombreProducto"].HeaderText = "Producto";
            if (dgvDetalle.Columns["CostoUnitario"] != null) dgvDetalle.Columns["CostoUnitario"].HeaderText = "Costo";
            if (dgvDetalle.Columns["Subtotal"] != null) dgvDetalle.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
            lblTotal.Text = "Total: " + itemsPedido.Sum(i => i.Subtotal).ToString("N2");
        }

        private void btnGuardarPedido_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProveedor.Text)) { MessageBox.Show("Ingrese el proveedor."); return; }
            if (itemsPedido.Count == 0) { MessageBox.Show("Agregue items."); return; }

            var pedido = new Pedido { IdUsuario = Sesion.UsuarioActual.IdUsuario, Proveedor = txtProveedor.Text.Trim(), FechaPedido = dtpFechaPedido.Value.Date };
            try
            {
                int id = pedidoBD.Registrar(pedido, itemsPedido);
                bitacoraBD.Registrar("CREAR", "Inventario", $"Pedido {id} creado al proveedor {pedido.Proveedor}");
                MessageBox.Show("Pedido registrado con Id " + id);
                itemsPedido.Clear();
                RefrescarDetalle();
                txtProveedor.Text = "";
                CargarPedidos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void CargarPedidos()
        {
            try
            {
                var lista = pedidoBD.Listar();
                if (cboFiltroPedido.SelectedItem?.ToString() is string filtro && filtro != "Todos")
                    lista = lista.Where(p => p.Estado == filtro).ToList();

                dgvPedidos.DataSource = null;
                dgvPedidos.DataSource = lista;
                if (dgvPedidos.Columns["IdUsuario"] != null) dgvPedidos.Columns["IdUsuario"].Visible = false;
                if (dgvPedidos.Columns["Total"] != null) dgvPedidos.Columns["Total"].DefaultCellStyle.Format = "N2";
                btnRecibirPedido.Enabled = false;
                btnCancelarPedido.Enabled = false;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvPedidos.Rows[e.RowIndex].DataBoundItem is Pedido p)
            {
                bool pendiente = p.Estado == "Pendiente";
                btnRecibirPedido.Enabled = pendiente;
                btnCancelarPedido.Enabled = pendiente;
            }
        }

        private void btnRecibirPedido_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow?.DataBoundItem is not Pedido p) return;
            if (MessageBox.Show($"¿Recibir el pedido {p.IdPedido}?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                pedidoBD.Recibir(p.IdPedido);
                bitacoraBD.Registrar("RECEPCION_PEDIDO", "Inventario", $"Pedido {p.IdPedido} recibido, stock actualizado");
                MessageBox.Show("Pedido recibido y stock actualizado.");
                CargarPedidos();
                CargarProductos();
                CargarCombos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnCancelarPedido_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow?.DataBoundItem is not Pedido p) return;
            if (MessageBox.Show($"¿Cancelar el pedido {p.IdPedido}?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                pedidoBD.Cancelar(p.IdPedido);
                bitacoraBD.Registrar("CANCELAR_PEDIDO", "Inventario", $"Pedido {p.IdPedido} cancelado");
                MessageBox.Show("Pedido cancelado.");
                CargarPedidos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}