namespace NekoCafe
{
    partial class FrmReservas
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
            lblTitulo = new Label();
            grpDatos = new GroupBox();
            btnActualizar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            cboEstado = new ComboBox();
            lblEstado = new Label();
            nudPersonas = new NumericUpDown();
            lblPersonas = new Label();
            dtpHora = new DateTimePicker();
            lblHora = new Label();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            cboCliente = new ComboBox();
            lblCliente = new Label();
            txtId = new TextBox();
            lblId = new Label();
            btnEliminar = new Button();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblFiltro = new Label();
            cboFiltroEstado = new ComboBox();
            dgvReservas = new DataGridView();
            pictureBox2 = new PictureBox();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPersonas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(22, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(466, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTIÓN DE RESERVAS DE ESPACIO";
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(btnActualizar);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnNuevo);
            grpDatos.Controls.Add(cboEstado);
            grpDatos.Controls.Add(lblEstado);
            grpDatos.Controls.Add(nudPersonas);
            grpDatos.Controls.Add(lblPersonas);
            grpDatos.Controls.Add(dtpHora);
            grpDatos.Controls.Add(lblHora);
            grpDatos.Controls.Add(dtpFecha);
            grpDatos.Controls.Add(lblFecha);
            grpDatos.Controls.Add(cboCliente);
            grpDatos.Controls.Add(lblCliente);
            grpDatos.Controls.Add(txtId);
            grpDatos.Controls.Add(lblId);
            grpDatos.Font = new Font("Arial", 12F);
            grpDatos.Location = new Point(22, 65);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(424, 556);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos de la Reserva";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(20, 20, 20);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnActualizar.ForeColor = SystemColors.ButtonFace;
            btnActualizar.Location = new Point(222, 401);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(158, 55);
            btnActualizar.TabIndex = 14;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.ButtonFace;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnGuardar.Location = new Point(28, 401);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(158, 55);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(235, 175, 175);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnNuevo.Location = new Point(28, 476);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(352, 55);
            btnNuevo.TabIndex = 12;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(31, 338);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(343, 28);
            cboEstado.TabIndex = 11;
            cboEstado.SelectedIndexChanged += cboEstado_SelectedIndexChanged;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Arial", 12F);
            lblEstado.Location = new Point(31, 312);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(78, 23);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado:";
            lblEstado.Click += lblEstado_Click;
            // 
            // nudPersonas
            // 
            nudPersonas.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudPersonas.Location = new Point(308, 266);
            nudPersonas.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudPersonas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPersonas.Name = "nudPersonas";
            nudPersonas.Size = new Size(66, 27);
            nudPersonas.TabIndex = 9;
            nudPersonas.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblPersonas
            // 
            lblPersonas.AutoSize = true;
            lblPersonas.Font = new Font("Arial", 12F);
            lblPersonas.Location = new Point(31, 265);
            lblPersonas.Name = "lblPersonas";
            lblPersonas.Size = new Size(271, 23);
            lblPersonas.TabIndex = 8;
            lblPersonas.Text = "Cantidad de Personas (1-20):";
            // 
            // dtpHora
            // 
            dtpHora.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHora.Format = DateTimePickerFormat.Time;
            dtpHora.Location = new Point(31, 215);
            dtpHora.Name = "dtpHora";
            dtpHora.ShowUpDown = true;
            dtpHora.Size = new Size(343, 27);
            dtpHora.TabIndex = 7;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Arial", 12F);
            lblHora.Location = new Point(31, 189);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(58, 23);
            lblHora.TabIndex = 6;
            lblHora.Text = "Hora:";
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 178);
            dtpFecha.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(31, 155);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(343, 27);
            dtpFecha.TabIndex = 5;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Arial", 12F);
            lblFecha.Location = new Point(31, 132);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(70, 23);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(31, 101);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(343, 28);
            cboCliente.TabIndex = 3;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Arial", 12F);
            lblCliente.Location = new Point(31, 75);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(76, 23);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente:";
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.None;
            txtId.Location = new Point(129, 42);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(89, 23);
            txtId.TabIndex = 1;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Arial", 12F);
            lblId.Location = new Point(31, 42);
            lblId.Name = "lblId";
            lblId.Size = new Size(115, 23);
            lblId.TabIndex = 0;
            lblId.Text = "ID Reserva:";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ButtonFace;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnEliminar.Location = new Point(478, 551);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(158, 55);
            btnEliminar.TabIndex = 15;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Arial", 12F);
            lblBuscar.Location = new Point(478, 69);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(143, 23);
            lblBuscar.TabIndex = 2;
            lblBuscar.Text = "Buscar Cliente:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(627, 65);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(219, 27);
            txtBuscar.TabIndex = 3;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Font = new Font("Arial", 12F);
            lblFiltro.Location = new Point(852, 68);
            lblFiltro.Name = "lblFiltro";
            lblFiltro.Size = new Size(78, 23);
            lblFiltro.TabIndex = 4;
            lblFiltro.Text = "Estado:";
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstado.FormattingEnabled = true;
            cboFiltroEstado.Location = new Point(936, 65);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(284, 28);
            cboFiltroEstado.TabIndex = 5;
            cboFiltroEstado.SelectedIndexChanged += cboFiltroEstado_SelectedIndexChanged;
            // 
            // dgvReservas
            // 
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = SystemColors.ButtonFace;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvReservas.DefaultCellStyle = dataGridViewCellStyle1;
            dgvReservas.Location = new Point(478, 116);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.RowHeadersWidth = 62;
            dgvReservas.RowTemplate.Height = 28;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(774, 429);
            dgvReservas.TabIndex = 6;
            dgvReservas.CellContentClick += dgvReservas_CellContentClick;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.None;
            pictureBox2.Image = Properties.Resources.Cat;
            pictureBox2.InitialImage = Properties.Resources.Cat;
            pictureBox2.Location = new Point(244, 527);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1234, 478);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 15;
            pictureBox2.TabStop = false;
            // 
            // FrmReservas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1289, 662);
            Controls.Add(btnEliminar);
            Controls.Add(dgvReservas);
            Controls.Add(cboFiltroEstado);
            Controls.Add(lblFiltro);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(grpDatos);
            Controls.Add(lblTitulo);
            Controls.Add(pictureBox2);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FrmReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Reservas";
            Load += FrmReservas_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPersonas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.DateTimePicker dtpHora;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.NumericUpDown nudPersonas;
        private System.Windows.Forms.Label lblPersonas;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cboFiltroEstado;
        private System.Windows.Forms.DataGridView dgvReservas;
        private PictureBox pictureBox2;
    }
}