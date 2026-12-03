namespace NekoCafe
{
    partial class FrmClientes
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
            txtNombre = new TextBox();
            txtId = new TextBox();
            txtCedula = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            txtBuscar = new TextBox();
            grpDatos = new GroupBox();
            lblTelefono = new Label();
            lblCedula = new Label();
            lblNombre = new Label();
            lblId = new Label();
            lblCorreo = new Label();
            dgvClientes = new DataGridView();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            lblBuscar = new Label();
            lblTitulo = new Label();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(123, 123);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(228, 30);
            txtNombre.TabIndex = 0;
            // 
            // txtId
            // 
            txtId.Location = new Point(123, 68);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(228, 30);
            txtId.TabIndex = 1;
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(123, 172);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(228, 30);
            txtCedula.TabIndex = 2;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(123, 223);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(228, 30);
            txtTelefono.TabIndex = 3;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(123, 269);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(228, 30);
            txtCorreo.TabIndex = 4;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(559, 93);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(538, 27);
            txtBuscar.TabIndex = 5;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblTelefono);
            grpDatos.Controls.Add(lblCedula);
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(lblId);
            grpDatos.Controls.Add(lblCorreo);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(txtId);
            grpDatos.Controls.Add(txtCorreo);
            grpDatos.Controls.Add(txtCedula);
            grpDatos.Controls.Add(txtTelefono);
            grpDatos.Controls.Add(pictureBox1);
            grpDatos.Font = new Font("Arial", 12F);
            grpDatos.Location = new Point(23, 93);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(375, 333);
            grpDatos.TabIndex = 6;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del Cliente";
            grpDatos.Enter += grpDatos_Enter;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(17, 230);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(84, 23);
            lblTelefono.TabIndex = 10;
            lblTelefono.Text = "Telefono";
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(17, 179);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(71, 23);
            lblCedula.TabIndex = 9;
            lblCedula.Text = "Cedula";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(17, 130);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(79, 23);
            lblNombre.TabIndex = 8;
            lblNombre.Text = "Nombre";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(17, 75);
            lblId.Name = "lblId";
            lblId.Size = new Size(27, 23);
            lblId.TabIndex = 7;
            lblId.Text = "Id";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(17, 272);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(71, 23);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo";
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.BackgroundColor = SystemColors.ButtonFace;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvClientes.DefaultCellStyle = dataGridViewCellStyle1;
            dgvClientes.Location = new Point(471, 139);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(626, 358);
            dgvClientes.TabIndex = 7;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(235, 175, 175);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnNuevo.Location = new Point(23, 533);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(375, 52);
            btnNuevo.TabIndex = 8;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnGuardar.Location = new Point(23, 450);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(175, 61);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(20, 20, 20);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(223, 450);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(175, 61);
            btnActualizar.TabIndex = 10;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnEliminar.Location = new Point(471, 533);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(142, 52);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Arial", 12F);
            lblBuscar.Location = new Point(471, 96);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(71, 23);
            lblBuscar.TabIndex = 11;
            lblBuscar.Text = "Buscar";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("League Spartan", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(23, 21);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(141, 37);
            lblTitulo.TabIndex = 24;
            lblTitulo.Text = "Clientes";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.p3;
            pictureBox3.InitialImage = Properties.Resources.Cat;
            pictureBox3.Location = new Point(942, 414);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(256, 265);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 25;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.p2;
            pictureBox1.InitialImage = Properties.Resources.Cat;
            pictureBox1.Location = new Point(200, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(256, 265);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.p1;
            pictureBox2.InitialImage = Properties.Resources.Cat;
            pictureBox2.Location = new Point(762, -54);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(146, 141);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 27;
            pictureBox2.TabStop = false;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1151, 659);
            Controls.Add(pictureBox2);
            Controls.Add(lblTitulo);
            Controls.Add(lblBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvClientes);
            Controls.Add(grpDatos);
            Controls.Add(txtBuscar);
            Controls.Add(pictureBox3);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Clientes";
            Load += FrmClientes_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtId;
        private TextBox txtCedula;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtBuscar;
        private GroupBox grpDatos;
        private DataGridView dgvClientes;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Label lblCorreo;
        private Label lblTelefono;
        private Label lblCedula;
        private Label lblNombre;
        private Label lblId;
        private Label lblBuscar;
        private Label lblTitulo;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}