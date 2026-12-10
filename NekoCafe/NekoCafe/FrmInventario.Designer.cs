namespace NekoCafe
{
    partial class FrmInventario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            txtPrecio = new TextBox();
            lblPrecio = new Label();
            lblProductoID = new Label();
            txtIdProducto = new TextBox();
            btnEliminarProducto = new Button();
            txtNombreProducto = new TextBox();
            label4 = new Label();
            nudStock = new NumericUpDown();
            lblStock = new Label();
            Categoria = new Label();
            lblBuscarProducto = new Label();
            txtBuscarProducto = new TextBox();
            cboCategoria = new ComboBox();
            dgvProductos = new DataGridView();
            btnActualizarProducto = new Button();
            btnGuardarProducto = new Button();
            btnNuevoProducto = new Button();
            tabPage2 = new TabPage();
            lblFiltropedido = new Label();
            cboFiltroPedido = new ComboBox();
            lblTotal = new Label();
            dgvPedidos = new DataGridView();
            btnCancelarPedido = new Button();
            btnRecibirPedido = new Button();
            txtCosto = new TextBox();
            lblCosto = new Label();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            lablFechaPedido = new Label();
            lblProducto = new Label();
            label1 = new Label();
            txtProveedor = new TextBox();
            cboProducto = new ComboBox();
            dgvDetalle = new DataGridView();
            dtpFechaPedido = new DateTimePicker();
            lblEmpleado = new Label();
            txtEmpleado = new TextBox();
            btnGuardarPedido = new Button();
            btnAgregarItem = new Button();
            btnQuitarItem = new Button();
            tabContro1 = new TabControl();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(0, -1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1298, 653);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(txtPrecio);
            tabPage1.Controls.Add(lblPrecio);
            tabPage1.Controls.Add(lblProductoID);
            tabPage1.Controls.Add(txtIdProducto);
            tabPage1.Controls.Add(btnEliminarProducto);
            tabPage1.Controls.Add(txtNombreProducto);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(nudStock);
            tabPage1.Controls.Add(lblStock);
            tabPage1.Controls.Add(Categoria);
            tabPage1.Controls.Add(lblBuscarProducto);
            tabPage1.Controls.Add(txtBuscarProducto);
            tabPage1.Controls.Add(cboCategoria);
            tabPage1.Controls.Add(dgvProductos);
            tabPage1.Controls.Add(btnActualizarProducto);
            tabPage1.Controls.Add(btnGuardarProducto);
            tabPage1.Controls.Add(btnNuevoProducto);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1290, 620);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Productos";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(35, 298);
            txtPrecio.Margin = new Padding(3, 4, 3, 4);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(323, 27);
            txtPrecio.TabIndex = 62;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Arial", 12F);
            lblPrecio.Location = new Point(33, 260);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(72, 23);
            lblPrecio.TabIndex = 61;
            lblPrecio.Text = "Precio:";
            // 
            // lblProductoID
            // 
            lblProductoID.AutoSize = true;
            lblProductoID.Font = new Font("Arial", 12F);
            lblProductoID.Location = new Point(246, 26);
            lblProductoID.Name = "lblProductoID";
            lblProductoID.Size = new Size(33, 23);
            lblProductoID.TabIndex = 60;
            lblProductoID.Text = "Id:";
            // 
            // txtIdProducto
            // 
            txtIdProducto.Location = new Point(246, 53);
            txtIdProducto.Margin = new Padding(3, 4, 3, 4);
            txtIdProducto.Name = "txtIdProducto";
            txtIdProducto.ReadOnly = true;
            txtIdProducto.Size = new Size(121, 27);
            txtIdProducto.TabIndex = 59;
            // 
            // btnEliminarProducto
            // 
            btnEliminarProducto.BackColor = Color.FromArgb(20, 20, 20);
            btnEliminarProducto.Enabled = false;
            btnEliminarProducto.FlatStyle = FlatStyle.Flat;
            btnEliminarProducto.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnEliminarProducto.ForeColor = SystemColors.ButtonHighlight;
            btnEliminarProducto.Location = new Point(395, 542);
            btnEliminarProducto.Margin = new Padding(3, 4, 3, 4);
            btnEliminarProducto.Name = "btnEliminarProducto";
            btnEliminarProducto.Size = new Size(161, 53);
            btnEliminarProducto.TabIndex = 55;
            btnEliminarProducto.Text = "Eliminar";
            btnEliminarProducto.UseVisualStyleBackColor = false;
            btnEliminarProducto.Click += btnEliminarProducto_Click;
            // 
            // txtNombreProducto
            // 
            txtNombreProducto.Location = new Point(35, 142);
            txtNombreProducto.Margin = new Padding(3, 4, 3, 4);
            txtNombreProducto.Name = "txtNombreProducto";
            txtNombreProducto.Size = new Size(323, 27);
            txtNombreProducto.TabIndex = 54;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 12F);
            label4.Location = new Point(33, 104);
            label4.Name = "label4";
            label4.Size = new Size(85, 23);
            label4.TabIndex = 53;
            label4.Text = "Nombre:";
            // 
            // nudStock
            // 
            nudStock.Location = new Point(35, 365);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(323, 27);
            nudStock.TabIndex = 52;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Arial", 12F);
            lblStock.Location = new Point(35, 339);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(66, 23);
            lblStock.TabIndex = 51;
            lblStock.Text = "Stock:";
            // 
            // Categoria
            // 
            Categoria.AutoSize = true;
            Categoria.Font = new Font("Arial", 12F);
            Categoria.Location = new Point(33, 192);
            Categoria.Name = "Categoria";
            Categoria.Size = new Size(102, 23);
            Categoria.TabIndex = 49;
            Categoria.Text = "Categoria:";
            // 
            // lblBuscarProducto
            // 
            lblBuscarProducto.AutoSize = true;
            lblBuscarProducto.Font = new Font("Arial", 12F);
            lblBuscarProducto.Location = new Point(33, 26);
            lblBuscarProducto.Name = "lblBuscarProducto";
            lblBuscarProducto.Size = new Size(162, 23);
            lblBuscarProducto.TabIndex = 48;
            lblBuscarProducto.Text = "Buscar Prdocuto:";
            // 
            // txtBuscarProducto
            // 
            txtBuscarProducto.Location = new Point(33, 53);
            txtBuscarProducto.Margin = new Padding(3, 4, 3, 4);
            txtBuscarProducto.Name = "txtBuscarProducto";
            txtBuscarProducto.Size = new Size(188, 27);
            txtBuscarProducto.TabIndex = 47;
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Items.AddRange(new object[] { "Residente", "Disponible", "Adoptado" });
            cboCategoria.Location = new Point(33, 219);
            cboCategoria.Margin = new Padding(3, 4, 3, 4);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(325, 28);
            cboCategoria.TabIndex = 46;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.BackgroundColor = SystemColors.ButtonFace;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(395, 92);
            dgvProductos.Margin = new Padding(3, 4, 3, 4);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProductos.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(831, 425);
            dgvProductos.TabIndex = 45;
            // 
            // btnActualizarProducto
            // 
            btnActualizarProducto.BackColor = Color.FromArgb(235, 175, 175);
            btnActualizarProducto.Enabled = false;
            btnActualizarProducto.FlatAppearance.BorderSize = 0;
            btnActualizarProducto.FlatStyle = FlatStyle.Flat;
            btnActualizarProducto.Font = new Font("League Spartan", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizarProducto.Location = new Point(33, 542);
            btnActualizarProducto.Margin = new Padding(3, 4, 3, 4);
            btnActualizarProducto.Name = "btnActualizarProducto";
            btnActualizarProducto.Size = new Size(325, 53);
            btnActualizarProducto.TabIndex = 41;
            btnActualizarProducto.Text = "Actualizar";
            btnActualizarProducto.UseVisualStyleBackColor = false;
            btnActualizarProducto.Click += btnActualizarProducto_Click;
            // 
            // btnGuardarProducto
            // 
            btnGuardarProducto.FlatStyle = FlatStyle.Flat;
            btnGuardarProducto.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnGuardarProducto.Location = new Point(33, 464);
            btnGuardarProducto.Margin = new Padding(3, 4, 3, 4);
            btnGuardarProducto.Name = "btnGuardarProducto";
            btnGuardarProducto.Size = new Size(161, 53);
            btnGuardarProducto.TabIndex = 40;
            btnGuardarProducto.Text = "Guardar";
            btnGuardarProducto.UseVisualStyleBackColor = true;
            btnGuardarProducto.Click += btnGuardarProducto_Click;
            // 
            // btnNuevoProducto
            // 
            btnNuevoProducto.BackColor = Color.FromArgb(20, 20, 20);
            btnNuevoProducto.FlatStyle = FlatStyle.Flat;
            btnNuevoProducto.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnNuevoProducto.ForeColor = SystemColors.ButtonHighlight;
            btnNuevoProducto.Location = new Point(197, 464);
            btnNuevoProducto.Margin = new Padding(3, 4, 3, 4);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.RightToLeft = RightToLeft.Yes;
            btnNuevoProducto.Size = new Size(161, 53);
            btnNuevoProducto.TabIndex = 39;
            btnNuevoProducto.Text = "Nuevo";
            btnNuevoProducto.UseVisualStyleBackColor = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(lblFiltropedido);
            tabPage2.Controls.Add(cboFiltroPedido);
            tabPage2.Controls.Add(lblTotal);
            tabPage2.Controls.Add(dgvPedidos);
            tabPage2.Controls.Add(btnCancelarPedido);
            tabPage2.Controls.Add(btnRecibirPedido);
            tabPage2.Controls.Add(txtCosto);
            tabPage2.Controls.Add(lblCosto);
            tabPage2.Controls.Add(nudCantidad);
            tabPage2.Controls.Add(lblCantidad);
            tabPage2.Controls.Add(lablFechaPedido);
            tabPage2.Controls.Add(lblProducto);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(txtProveedor);
            tabPage2.Controls.Add(cboProducto);
            tabPage2.Controls.Add(dgvDetalle);
            tabPage2.Controls.Add(dtpFechaPedido);
            tabPage2.Controls.Add(lblEmpleado);
            tabPage2.Controls.Add(txtEmpleado);
            tabPage2.Controls.Add(btnGuardarPedido);
            tabPage2.Controls.Add(btnAgregarItem);
            tabPage2.Controls.Add(btnQuitarItem);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1290, 620);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Pedidos";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblFiltropedido
            // 
            lblFiltropedido.AutoSize = true;
            lblFiltropedido.Font = new Font("Arial", 12F);
            lblFiltropedido.Location = new Point(837, 32);
            lblFiltropedido.Name = "lblFiltropedido";
            lblFiltropedido.Size = new Size(157, 23);
            lblFiltropedido.TabIndex = 38;
            lblFiltropedido.Text = "Filtro del pedido:";
            // 
            // cboFiltroPedido
            // 
            cboFiltroPedido.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroPedido.FormattingEnabled = true;
            cboFiltroPedido.Items.AddRange(new object[] { "Residente", "Disponible", "Adoptado" });
            cboFiltroPedido.Location = new Point(837, 59);
            cboFiltroPedido.Margin = new Padding(3, 4, 3, 4);
            cboFiltroPedido.Name = "cboFiltroPedido";
            cboFiltroPedido.Size = new Size(325, 28);
            cboFiltroPedido.TabIndex = 37;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial", 12F);
            lblTotal.Location = new Point(393, 60);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(103, 23);
            lblTotal.TabIndex = 36;
            lblTotal.Text = "Total: 0.00";
            // 
            // dgvPedidos
            // 
            dgvPedidos.BackgroundColor = SystemColors.ButtonFace;
            dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidos.Location = new Point(837, 99);
            dgvPedidos.Margin = new Padding(3, 4, 3, 4);
            dgvPedidos.Name = "dgvPedidos";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPedidos.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPedidos.RowHeadersWidth = 51;
            dgvPedidos.Size = new Size(410, 425);
            dgvPedidos.TabIndex = 35;
            // 
            // btnCancelarPedido
            // 
            btnCancelarPedido.FlatStyle = FlatStyle.Flat;
            btnCancelarPedido.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnCancelarPedido.Location = new Point(909, 549);
            btnCancelarPedido.Margin = new Padding(3, 4, 3, 4);
            btnCancelarPedido.Name = "btnCancelarPedido";
            btnCancelarPedido.Size = new Size(161, 53);
            btnCancelarPedido.TabIndex = 34;
            btnCancelarPedido.Text = "Cancelar Pedido";
            btnCancelarPedido.UseVisualStyleBackColor = true;
            btnCancelarPedido.Click += btnCancelarPedido_Click;
            // 
            // btnRecibirPedido
            // 
            btnRecibirPedido.BackColor = Color.FromArgb(20, 20, 20);
            btnRecibirPedido.FlatStyle = FlatStyle.Flat;
            btnRecibirPedido.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnRecibirPedido.ForeColor = SystemColors.ButtonHighlight;
            btnRecibirPedido.Location = new Point(742, 549);
            btnRecibirPedido.Margin = new Padding(3, 4, 3, 4);
            btnRecibirPedido.Name = "btnRecibirPedido";
            btnRecibirPedido.Size = new Size(161, 53);
            btnRecibirPedido.TabIndex = 33;
            btnRecibirPedido.Text = "Recibir Pedido";
            btnRecibirPedido.UseVisualStyleBackColor = false;
            btnRecibirPedido.Click += btnRecibirPedido_Click;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(33, 363);
            txtCosto.Margin = new Padding(3, 4, 3, 4);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(323, 27);
            txtCosto.TabIndex = 32;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Font = new Font("Arial", 12F);
            lblCosto.Location = new Point(31, 325);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(68, 23);
            lblCosto.TabIndex = 31;
            lblCosto.Text = "Costo:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(33, 273);
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(323, 27);
            nudCantidad.TabIndex = 30;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Arial", 12F);
            lblCantidad.Location = new Point(31, 247);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(94, 23);
            lblCantidad.TabIndex = 29;
            lblCantidad.Text = "Cantidad:";
            // 
            // lablFechaPedido
            // 
            lablFechaPedido.AutoSize = true;
            lablFechaPedido.Font = new Font("Arial", 12F);
            lablFechaPedido.Location = new Point(31, 99);
            lablFechaPedido.Name = "lablFechaPedido";
            lablFechaPedido.Size = new Size(137, 23);
            lablFechaPedido.TabIndex = 28;
            lablFechaPedido.Text = "Fecha Pedido:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Arial", 12F);
            lblProducto.Location = new Point(31, 171);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(95, 23);
            lblProducto.TabIndex = 27;
            lblProducto.Text = "Producto:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 12F);
            label1.Location = new Point(204, 33);
            label1.Name = "label1";
            label1.Size = new Size(107, 23);
            label1.TabIndex = 26;
            label1.Text = "Proveedor:";
            // 
            // txtProveedor
            // 
            txtProveedor.Location = new Point(204, 60);
            txtProveedor.Margin = new Padding(3, 4, 3, 4);
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Size = new Size(152, 27);
            txtProveedor.TabIndex = 25;
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.FormattingEnabled = true;
            cboProducto.Items.AddRange(new object[] { "Residente", "Disponible", "Adoptado" });
            cboProducto.Location = new Point(31, 198);
            cboProducto.Margin = new Padding(3, 4, 3, 4);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(325, 28);
            cboProducto.TabIndex = 24;
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.BackgroundColor = SystemColors.ButtonFace;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(384, 99);
            dgvDetalle.Margin = new Padding(3, 4, 3, 4);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvDetalle.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvDetalle.RowHeadersWidth = 51;
            dgvDetalle.Size = new Size(410, 425);
            dgvDetalle.TabIndex = 23;
            dgvDetalle.CellContentClick += dgvDetalle_CellContentClick;
            // 
            // dtpFechaPedido
            // 
            dtpFechaPedido.Format = DateTimePickerFormat.Short;
            dtpFechaPedido.Location = new Point(31, 126);
            dtpFechaPedido.Margin = new Padding(3, 4, 3, 4);
            dtpFechaPedido.Name = "dtpFechaPedido";
            dtpFechaPedido.Size = new Size(325, 27);
            dtpFechaPedido.TabIndex = 22;
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Font = new Font("Arial", 12F);
            lblEmpleado.Location = new Point(31, 33);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(104, 23);
            lblEmpleado.TabIndex = 21;
            lblEmpleado.Text = "Empleado:";
            // 
            // txtEmpleado
            // 
            txtEmpleado.Location = new Point(31, 60);
            txtEmpleado.Margin = new Padding(3, 4, 3, 4);
            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.ReadOnly = true;
            txtEmpleado.Size = new Size(152, 27);
            txtEmpleado.TabIndex = 20;
            // 
            // btnGuardarPedido
            // 
            btnGuardarPedido.BackColor = Color.FromArgb(235, 175, 175);
            btnGuardarPedido.FlatAppearance.BorderSize = 0;
            btnGuardarPedido.FlatStyle = FlatStyle.Flat;
            btnGuardarPedido.Font = new Font("League Spartan", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardarPedido.Location = new Point(411, 549);
            btnGuardarPedido.Margin = new Padding(3, 4, 3, 4);
            btnGuardarPedido.Name = "btnGuardarPedido";
            btnGuardarPedido.Size = new Size(325, 53);
            btnGuardarPedido.TabIndex = 19;
            btnGuardarPedido.Text = "Guardar Pedido";
            btnGuardarPedido.UseVisualStyleBackColor = false;
            btnGuardarPedido.Click += btnGuardarPedido_Click;
            // 
            // btnAgregarItem
            // 
            btnAgregarItem.FlatStyle = FlatStyle.Flat;
            btnAgregarItem.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnAgregarItem.Location = new Point(22, 471);
            btnAgregarItem.Margin = new Padding(3, 4, 3, 4);
            btnAgregarItem.Name = "btnAgregarItem";
            btnAgregarItem.Size = new Size(161, 53);
            btnAgregarItem.TabIndex = 17;
            btnAgregarItem.Text = "Agregar";
            btnAgregarItem.UseVisualStyleBackColor = true;
            btnAgregarItem.Click += btnAgregarItem_Click;
            // 
            // btnQuitarItem
            // 
            btnQuitarItem.BackColor = Color.FromArgb(20, 20, 20);
            btnQuitarItem.FlatStyle = FlatStyle.Flat;
            btnQuitarItem.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnQuitarItem.ForeColor = SystemColors.ButtonHighlight;
            btnQuitarItem.Location = new Point(186, 471);
            btnQuitarItem.Margin = new Padding(3, 4, 3, 4);
            btnQuitarItem.Name = "btnQuitarItem";
            btnQuitarItem.Size = new Size(161, 53);
            btnQuitarItem.TabIndex = 16;
            btnQuitarItem.Text = "Quitar";
            btnQuitarItem.UseVisualStyleBackColor = false;
            btnQuitarItem.Click += btnQuitarItem_Click;
            // 
            // tabContro1
            // 
            tabContro1.Location = new Point(0, -1);
            tabContro1.Name = "tabContro1";
            tabContro1.SelectedIndex = 0;
            tabContro1.Size = new Size(1136, 587);
            tabContro1.TabIndex = 0;
            // 
            // FrmInventario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1310, 643);
            Controls.Add(tabControl1);
            Name = "FrmInventario";
            Text = "FrmInventario";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabControl tabContro1;
        private Button btnQuitarItem;
        private Button btnAgregarItem;
        private Button btnGuardarPedido;
        private TextBox txtEmpleado;
        private Label lblEmpleado;
        private DateTimePicker dtpFechaPedido;
        private DataGridView dgvDetalle;
        private ComboBox cboProducto;
        private Label lblCosto;
        private NumericUpDown nudCantidad;
        private Label lblCantidad;
        private Label lablFechaPedido;
        private Label lblProducto;
        private Label label1;
        private TextBox txtProveedor;
        private TextBox txtCosto;
        private Label lblTotal;
        private DataGridView dgvPedidos;
        private Button btnCancelarPedido;
        private Button btnRecibirPedido;
        private Label lblFiltropedido;
        private ComboBox cboFiltroPedido;
        private Button btnEliminarProducto;
        private TextBox txtNombreProducto;
        private Label label4;
        private NumericUpDown nudStock;
        private Label lblStock;
        private Label Categoria;
        private Label lblBuscarProducto;
        private TextBox txtBuscarProducto;
        private ComboBox cboCategoria;
        private DataGridView dgvProductos;
        private Button btnActualizarProducto;
        private Button btnGuardarProducto;
        private Button btnNuevoProducto;
        private Label lblProductoID;
        private TextBox txtIdProducto;
        private TextBox txtPrecio;
        private Label lblPrecio;
    }
}