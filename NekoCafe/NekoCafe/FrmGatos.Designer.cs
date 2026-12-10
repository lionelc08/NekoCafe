namespace NekoCafe
{
    partial class FrmGatos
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
            lblId = new Label();
            txtId = new TextBox();
            lblNombre = new Label();
            lblEstado = new Label();
            lblNacimiento = new Label();
            lblRaza = new Label();
            lblIngreso = new Label();
            txtNombre = new TextBox();
            cboRaza = new ComboBox();
            dtpNacimiento = new DateTimePicker();
            dtpIngreso = new DateTimePicker();
            cboEstado = new ComboBox();
            grpSexo = new GroupBox();
            rdoHembra = new RadioButton();
            rdoMacho = new RadioButton();
            dgvGatos = new DataGridView();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnAgregarRaza = new Button();
            txtNuevaRaza = new TextBox();
            btnFiltrarNombre = new Button();
            btnFiltrarRaza = new Button();
            lblTitulo = new Label();
            lblNRaza = new Label();
            picRaza = new PictureBox();
            btnSeleccionarImagen = new Button();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            grpSexo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGatos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picRaza).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Arial", 12F);
            lblId.Location = new Point(35, 79);
            lblId.Name = "lblId";
            lblId.Size = new Size(33, 23);
            lblId.TabIndex = 0;
            lblId.Text = "Id:";
            // 
            // txtId
            // 
            txtId.Location = new Point(35, 105);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(217, 27);
            txtId.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Arial", 12F);
            lblNombre.Location = new Point(35, 144);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(85, 23);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Arial", 12F);
            lblEstado.Location = new Point(610, 149);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(72, 23);
            lblEstado.TabIndex = 3;
            lblEstado.Text = "Estado";
            // 
            // lblNacimiento
            // 
            lblNacimiento.AutoSize = true;
            lblNacimiento.Font = new Font("Arial", 12F);
            lblNacimiento.Location = new Point(314, 151);
            lblNacimiento.Name = "lblNacimiento";
            lblNacimiento.Size = new Size(112, 23);
            lblNacimiento.TabIndex = 4;
            lblNacimiento.Text = "Nacimiento:";
            // 
            // lblRaza
            // 
            lblRaza.AutoSize = true;
            lblRaza.Font = new Font("Arial", 12F);
            lblRaza.Location = new Point(610, 83);
            lblRaza.Name = "lblRaza";
            lblRaza.Size = new Size(61, 23);
            lblRaza.TabIndex = 5;
            lblRaza.Text = "Raza:";
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.Font = new Font("Arial", 12F);
            lblIngreso.Location = new Point(314, 76);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(76, 23);
            lblIngreso.TabIndex = 6;
            lblIngreso.Text = "Ingreso";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(35, 169);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(217, 27);
            txtNombre.TabIndex = 7;
            // 
            // cboRaza
            // 
            cboRaza.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRaza.FormattingEnabled = true;
            cboRaza.Location = new Point(610, 109);
            cboRaza.Margin = new Padding(3, 4, 3, 4);
            cboRaza.Name = "cboRaza";
            cboRaza.Size = new Size(225, 28);
            cboRaza.TabIndex = 8;
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.Location = new Point(314, 105);
            dtpNacimiento.Margin = new Padding(3, 4, 3, 4);
            dtpNacimiento.MaxDate = new DateTime(2026, 11, 11, 0, 0, 0, 0);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(208, 27);
            dtpNacimiento.TabIndex = 9;
            dtpNacimiento.Value = new DateTime(2026, 11, 11, 0, 0, 0, 0);
            // 
            // dtpIngreso
            // 
            dtpIngreso.Format = DateTimePickerFormat.Short;
            dtpIngreso.Location = new Point(314, 176);
            dtpIngreso.Margin = new Padding(3, 4, 3, 4);
            dtpIngreso.Name = "dtpIngreso";
            dtpIngreso.Size = new Size(208, 27);
            dtpIngreso.TabIndex = 10;
            dtpIngreso.ValueChanged += dtpIngreso_ValueChanged;
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Residente", "Disponible", "Adoptado" });
            cboEstado.Location = new Point(610, 175);
            cboEstado.Margin = new Padding(3, 4, 3, 4);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(225, 28);
            cboEstado.TabIndex = 11;
            // 
            // grpSexo
            // 
            grpSexo.Controls.Add(rdoHembra);
            grpSexo.Controls.Add(rdoMacho);
            grpSexo.Font = new Font("Arial", 12F);
            grpSexo.Location = new Point(917, 91);
            grpSexo.Margin = new Padding(3, 4, 3, 4);
            grpSexo.Name = "grpSexo";
            grpSexo.Padding = new Padding(3, 4, 3, 4);
            grpSexo.Size = new Size(250, 125);
            grpSexo.TabIndex = 12;
            grpSexo.TabStop = false;
            grpSexo.Text = "Sexo";
            // 
            // rdoHembra
            // 
            rdoHembra.AutoSize = true;
            rdoHembra.Location = new Point(35, 78);
            rdoHembra.Margin = new Padding(3, 4, 3, 4);
            rdoHembra.Name = "rdoHembra";
            rdoHembra.Size = new Size(100, 27);
            rdoHembra.TabIndex = 1;
            rdoHembra.TabStop = true;
            rdoHembra.Text = "Hembra";
            rdoHembra.UseVisualStyleBackColor = true;
            // 
            // rdoMacho
            // 
            rdoMacho.AutoSize = true;
            rdoMacho.Location = new Point(35, 32);
            rdoMacho.Margin = new Padding(3, 4, 3, 4);
            rdoMacho.Name = "rdoMacho";
            rdoMacho.Size = new Size(90, 27);
            rdoMacho.TabIndex = 0;
            rdoMacho.TabStop = true;
            rdoMacho.Text = "Macho";
            rdoMacho.UseVisualStyleBackColor = true;
            // 
            // dgvGatos
            // 
            dgvGatos.BackgroundColor = SystemColors.ButtonFace;
            dgvGatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGatos.Location = new Point(431, 222);
            dgvGatos.Margin = new Padding(3, 4, 3, 4);
            dgvGatos.Name = "dgvGatos";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvGatos.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGatos.RowHeadersWidth = 51;
            dgvGatos.Size = new Size(847, 396);
            dgvGatos.TabIndex = 13;
            dgvGatos.CellClick += dgvGatos_CellClick;
            dgvGatos.CellContentClick += dgvGatos_CellContentClick;
            // 
            // btnGuardar
            // 
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnGuardar.Location = new Point(234, 482);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(161, 53);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(20, 20, 20);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.Location = new Point(35, 482);
            btnActualizar.Margin = new Padding(3, 4, 3, 4);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(161, 53);
            btnActualizar.TabIndex = 15;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += Actualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(20, 20, 20);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(1307, 222);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(161, 53);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(235, 175, 175);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(35, 556);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(360, 53);
            btnLimpiar.TabIndex = 18;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnAgregarRaza
            // 
            btnAgregarRaza.BackColor = Color.FromArgb(235, 175, 175);
            btnAgregarRaza.FlatStyle = FlatStyle.Flat;
            btnAgregarRaza.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnAgregarRaza.Location = new Point(35, 429);
            btnAgregarRaza.Margin = new Padding(3, 4, 3, 4);
            btnAgregarRaza.Name = "btnAgregarRaza";
            btnAgregarRaza.Size = new Size(360, 45);
            btnAgregarRaza.TabIndex = 19;
            btnAgregarRaza.Text = "Agregar Raza";
            btnAgregarRaza.UseVisualStyleBackColor = false;
            btnAgregarRaza.Click += btnAgregarRaza_Click;
            // 
            // txtNuevaRaza
            // 
            txtNuevaRaza.Location = new Point(35, 394);
            txtNuevaRaza.Margin = new Padding(3, 4, 3, 4);
            txtNuevaRaza.Name = "txtNuevaRaza";
            txtNuevaRaza.Size = new Size(360, 27);
            txtNuevaRaza.TabIndex = 20;
            // 
            // btnFiltrarNombre
            // 
            btnFiltrarNombre.BackColor = SystemColors.ButtonFace;
            btnFiltrarNombre.FlatStyle = FlatStyle.Flat;
            btnFiltrarNombre.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnFiltrarNombre.Location = new Point(1270, 88);
            btnFiltrarNombre.Margin = new Padding(3, 4, 3, 4);
            btnFiltrarNombre.Name = "btnFiltrarNombre";
            btnFiltrarNombre.Size = new Size(198, 49);
            btnFiltrarNombre.TabIndex = 21;
            btnFiltrarNombre.Text = "Filtrar Nombre";
            btnFiltrarNombre.UseVisualStyleBackColor = false;
            btnFiltrarNombre.Click += btnFiltrarNombre_Click;
            // 
            // btnFiltrarRaza
            // 
            btnFiltrarRaza.BackColor = SystemColors.ButtonFace;
            btnFiltrarRaza.FlatStyle = FlatStyle.Flat;
            btnFiltrarRaza.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnFiltrarRaza.Location = new Point(1270, 159);
            btnFiltrarRaza.Margin = new Padding(3, 4, 3, 4);
            btnFiltrarRaza.Name = "btnFiltrarRaza";
            btnFiltrarRaza.Size = new Size(198, 49);
            btnFiltrarRaza.TabIndex = 22;
            btnFiltrarRaza.Text = "Filtrar Raza";
            btnFiltrarRaza.UseVisualStyleBackColor = false;
            btnFiltrarRaza.Click += btnFiltrarRaza_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("League Spartan", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(28, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(168, 37);
            lblTitulo.TabIndex = 23;
            lblTitulo.Text = "Gatitos :3";
            // 
            // lblNRaza
            // 
            lblNRaza.AutoSize = true;
            lblNRaza.Font = new Font("Arial", 12F);
            lblNRaza.Location = new Point(35, 367);
            lblNRaza.Name = "lblNRaza";
            lblNRaza.Size = new Size(114, 23);
            lblNRaza.TabIndex = 24;
            lblNRaza.Text = "Nueva raza:";
            // 
            // picRaza
            // 
            picRaza.Location = new Point(203, 222);
            picRaza.Name = "picRaza";
            picRaza.Size = new Size(187, 165);
            picRaza.SizeMode = PictureBoxSizeMode.Zoom;
            picRaza.TabIndex = 25;
            picRaza.TabStop = false;
            // 
            // btnSeleccionarImagen
            // 
            btnSeleccionarImagen.FlatStyle = FlatStyle.Flat;
            btnSeleccionarImagen.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnSeleccionarImagen.Location = new Point(28, 333);
            btnSeleccionarImagen.Margin = new Padding(3, 4, 3, 4);
            btnSeleccionarImagen.Name = "btnSeleccionarImagen";
            btnSeleccionarImagen.Size = new Size(161, 30);
            btnSeleccionarImagen.TabIndex = 26;
            btnSeleccionarImagen.Text = "Elegir imagen";
            btnSeleccionarImagen.UseVisualStyleBackColor = true;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.p1;
            pictureBox3.InitialImage = Properties.Resources.Cat;
            pictureBox3.Location = new Point(1106, -50);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(256, 265);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 27;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.p1;
            pictureBox1.InitialImage = Properties.Resources.Cat;
            pictureBox1.Location = new Point(297, 125);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(256, 265);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.None;
            pictureBox2.Image = Properties.Resources.Cat;
            pictureBox2.InitialImage = Properties.Resources.Cat;
            pictureBox2.Location = new Point(28, 222);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(154, 171);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 29;
            pictureBox2.TabStop = false;
            // 
            // FrmGatos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1519, 631);
            Controls.Add(btnSeleccionarImagen);
            Controls.Add(picRaza);
            Controls.Add(lblNRaza);
            Controls.Add(lblTitulo);
            Controls.Add(btnFiltrarRaza);
            Controls.Add(btnFiltrarNombre);
            Controls.Add(txtNuevaRaza);
            Controls.Add(btnAgregarRaza);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvGatos);
            Controls.Add(grpSexo);
            Controls.Add(cboEstado);
            Controls.Add(dtpIngreso);
            Controls.Add(dtpNacimiento);
            Controls.Add(cboRaza);
            Controls.Add(txtNombre);
            Controls.Add(lblIngreso);
            Controls.Add(lblRaza);
            Controls.Add(lblNacimiento);
            Controls.Add(lblEstado);
            Controls.Add(lblNombre);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmGatos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmGatos";
            Load += FrmGatos_Load;
            grpSexo.ResumeLayout(false);
            grpSexo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGatos).EndInit();
            ((System.ComponentModel.ISupportInitialize)picRaza).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private TextBox txtId;
        private Label lblNombre;
        private Label lblEstado;
        private Label lblNacimiento;
        private Label lblRaza;
        private Label lblIngreso;
        private TextBox txtNombre;
        private ComboBox cboRaza;
        private DateTimePicker dtpNacimiento;
        private DateTimePicker dtpIngreso;
        private ComboBox cboEstado;
        private GroupBox grpSexo;
        private RadioButton rdoHembra;
        private RadioButton rdoMacho;
        private DataGridView dgvGatos;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnAgregarRaza;
        private TextBox txtNuevaRaza;
        private Button btnFiltrarNombre;
        private Button btnFiltrarRaza;
        private Label lblTitulo;
        private Label lblNRaza;
        private PictureBox picRaza;
        private Button btnSeleccionarImagen;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}