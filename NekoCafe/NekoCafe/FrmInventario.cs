using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using NekoCafe.DTOs;
using NekoCafe.Servicios;

namespace NekoCafe
{
    public partial class FrmInventario : Form
    {
        private readonly ProductoApi productoApi = new ProductoApi();
        private readonly PedidoApi pedidoApi = new PedidoApi();
        private readonly BitacoraApi bitacoraApi = new BitacoraApi();
        private int? idProductoSel = null;
        private readonly List<DetallePedido> itemsPedido = new List<DetallePedido>();

        public FrmInventario()
        {
            InitializeComponent();
            InicializarCombosFijos();
            ConfigurarEventos();
        }

        private void InicializarCombosFijos()
        {
            cboCategoria.Items.Clear();
            cboCategoria.Items.AddRange(new object[]
            {
                "Bebidas", "Postres", "Comida", "Alimento Gatos", "Accesorios", "Juguetes", "Otros"
            });

            cboFiltroPedido.Items.Clear();
            cboFiltroPedido.Items.AddRange(new object[]
            {
                "Todos", "Pendiente", "Recibido", "Cancelado"
            });
            cboFiltroPedido.SelectedIndex = 0;
        }

        private void ConfigurarEventos()
        {
            // Eventos Productos
            btnNuevoProducto.Click += (s, e) => LimpiarProducto();
            btnGuardarProducto.Click += btnGuardarProducto_Click;
            btnActualizarProducto.Click += btnActualizarProducto_Click;
            btnEliminarProducto.Click += btnEliminarProducto_Click;
            txtBuscarProducto.TextChanged += async (s, e) => await CargarProductos(txtBuscarProducto.Text);
            dgvProductos.CellClick += dgvProductos_CellClick;

            // Eventos Pedidos
            btnAgregarItem.Click += btnAgregarItem_Click;
            btnQuitarItem.Click += btnQuitarItem_Click;
            btnGuardarPedido.Click += btnGuardarPedido_Click;
            cboFiltroPedido.SelectedIndexChanged += async (s, e) => await CargarPedidos();
            dgvPedidos.CellClick += dgvPedidos_CellClick;
            btnRecibirPedido.Click += btnRecibirPedido_Click;
            btnCancelarPedido.Click += btnCancelarPedido_Click;

            // Evento Load
            this.Load += async (s, e) =>
            {
                await CargarProductos();
                await CargarCombos();
                await CargarPedidos();
                txtEmpleado.Text = Sesion.NombreCompleto;
            };
        }

        private async Task CargarProductos(string busqueda = "")
        {
            try
            {
                dgvProductos.DataSource = null;
                List<ProductoDto> productos = await productoApi.ListarAsync(busqueda);
                dgvProductos.DataSource = productos;
                foreach (DataGridViewRow row in dgvProductos.Rows)
                {
                    if (row.DataBoundItem is ProductoDto p && p.Stock < 10)
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async Task CargarCombos()
        {
            try
            {
                cboProducto.DataSource = null;
                cboProducto.DataSource = await productoApi.ListarAsync();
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

        private void dgvProductos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProductos.Rows[e.RowIndex].DataBoundItem is ProductoDto p)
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

        private async void btnGuardarProducto_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text)) { MessageBox.Show("Falta el nombre."); return; }
            if (cboCategoria.SelectedIndex < 0) { MessageBox.Show("Falta la categoría."); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0) { MessageBox.Show("Precio inválido."); return; }

            var p = new ProductoDto
            {
                Nombre = txtNombreProducto.Text.Trim(),
                Categoria = cboCategoria.SelectedItem?.ToString() ?? "",
                Precio = precio,
                Stock = (int)nudStock.Value
            };
            try
            {
                await productoApi.CrearAsync(p);
                await bitacoraApi.RegistrarAsync("CREAR", "Inventario", "Se creó el producto " + p.Nombre);
                MessageBox.Show("Producto guardado.");
                await CargarProductos();
                await CargarCombos();
                LimpiarProducto();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void btnActualizarProducto_Click(object? sender, EventArgs e)
        {
            if (idProductoSel == null) { MessageBox.Show("Seleccione un producto."); return; }
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text)) { MessageBox.Show("Falta el nombre."); return; }
            if (cboCategoria.SelectedIndex < 0) { MessageBox.Show("Falta la categoría."); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0) { MessageBox.Show("Precio inválido."); return; }

            var p = new ProductoDto
            {
                IdProducto = idProductoSel.Value,
                Nombre = txtNombreProducto.Text.Trim(),
                Categoria = cboCategoria.SelectedItem?.ToString() ?? "",
                Precio = precio,
                Stock = (int)nudStock.Value
            };
            try
            {
                await productoApi.ActualizarAsync(p.IdProducto, p);
                await bitacoraApi.RegistrarAsync("EDITAR", "Inventario", "Se editó el producto " + p.Nombre);
                MessageBox.Show("Producto actualizado.");
                await CargarProductos();
                await CargarCombos();
                LimpiarProducto();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void btnEliminarProducto_Click(object? sender, EventArgs e)
        {
            if (idProductoSel == null) { MessageBox.Show("Seleccione un producto."); return; }
            if (MessageBox.Show("¿Eliminar el producto?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                await productoApi.EliminarAsync(idProductoSel.Value);
                await bitacoraApi.RegistrarAsync("ELIMINAR", "Inventario", "Se eliminó el producto Id " + idProductoSel);
                MessageBox.Show("Producto eliminado.");
                await CargarProductos();
                await CargarCombos();
                LimpiarProducto();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnAgregarItem_Click(object? sender, EventArgs e)
        {
            if (cboProducto.SelectedIndex < 0) { MessageBox.Show("Seleccione un producto."); return; }
            if (!decimal.TryParse(txtCosto.Text, out decimal costo) || costo <= 0) { MessageBox.Show("Costo inválido."); return; }

            var prod = (ProductoDto)cboProducto.SelectedItem!;
            int cant = (int)nudCantidad.Value;

            var existente = itemsPedido.FirstOrDefault(i => i.IdProducto == prod.IdProducto);
            if (existente != null)
            {
                existente.Cantidad += cant;
                existente.CostoUnitario = costo;
            }
            else
            {
                itemsPedido.Add(new DetallePedido
                {
                    IdProducto = prod.IdProducto,
                    NombreProducto = prod.Nombre,
                    Cantidad = cant,
                    CostoUnitario = costo
                });
            }
            RefrescarDetalle();
        }

        private void btnQuitarItem_Click(object? sender, EventArgs e)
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

        private async void btnGuardarPedido_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProveedor.Text)) { MessageBox.Show("Ingrese el proveedor."); return; }
            if (itemsPedido.Count == 0) { MessageBox.Show("Agregue items."); return; }

            var pedido = new PedidoDto
            {
                IdUsuario = Sesion.IdUsuario,
                Proveedor = txtProveedor.Text.Trim(),
                FechaPedido = dtpFechaPedido.Value.Date,
                Detalles = itemsPedido
            };
            try
            {
                PedidoDto creado = await pedidoApi.CrearAsync(pedido);
                await bitacoraApi.RegistrarAsync("CREAR", "Inventario", $"Pedido {creado.IdPedido} creado al proveedor {pedido.Proveedor}");
                MessageBox.Show("Pedido registrado con Id " + creado.IdPedido);
                itemsPedido.Clear();
                RefrescarDetalle();
                txtProveedor.Text = "";
                await CargarPedidos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async Task CargarPedidos()
        {
            try
            {
                List<PedidoDto> lista = await pedidoApi.ListarAsync();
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

        private void dgvPedidos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvPedidos.Rows[e.RowIndex].DataBoundItem is PedidoDto p)
            {
                bool pendiente = p.Estado == "Pendiente";
                btnRecibirPedido.Enabled = pendiente;
                btnCancelarPedido.Enabled = pendiente;

                dgvDetalle.DataSource = null;
                if (p.Detalles != null && p.Detalles.Count > 0)
                {
                    dgvDetalle.DataSource = p.Detalles.ToList();
                    if (dgvDetalle.Columns["IdPedido"] != null) dgvDetalle.Columns["IdPedido"]!.Visible = false;
                    if (dgvDetalle.Columns["IdProducto"] != null) dgvDetalle.Columns["IdProducto"]!.Visible = false;
                    if (dgvDetalle.Columns["NombreProducto"] != null) dgvDetalle.Columns["NombreProducto"]!.HeaderText = "Producto";
                    if (dgvDetalle.Columns["CostoUnitario"] != null) dgvDetalle.Columns["CostoUnitario"]!.HeaderText = "Costo";
                    if (dgvDetalle.Columns["Subtotal"] != null) dgvDetalle.Columns["Subtotal"]!.DefaultCellStyle.Format = "N2";
                }

                lblTotal.Text = "Total: " + p.Total.ToString("N2");
            }
        }

        private async void btnRecibirPedido_Click(object? sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow?.DataBoundItem is not PedidoDto p) return;
            if (MessageBox.Show($"¿Recibir el pedido {p.IdPedido}?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                await pedidoApi.RecibirAsync(p.IdPedido);
                await bitacoraApi.RegistrarAsync("RECEPCION_PEDIDO", "Inventario", $"Pedido {p.IdPedido} recibido, stock actualizado");
                MessageBox.Show("Pedido recibido y stock actualizado.");
                await CargarPedidos();
                await CargarProductos();
                await CargarCombos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void btnCancelarPedido_Click(object? sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow?.DataBoundItem is not PedidoDto p) return;
            if (MessageBox.Show($"¿Cancelar el pedido {p.IdPedido}?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                await pedidoApi.CancelarAsync(p.IdPedido);
                await bitacoraApi.RegistrarAsync("CANCELAR_PEDIDO", "Inventario", $"Pedido {p.IdPedido} cancelado");
                MessageBox.Show("Pedido cancelado.");
                await CargarPedidos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}