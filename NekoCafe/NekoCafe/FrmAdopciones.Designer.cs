namespace NekoCafe
{
    partial class FrmAdopciones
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            lblTitulo = new Label();
            grpNueva = new GroupBox();
            btnLimpiar = new Button();
            btnRegistrar = new Button();
            txtObservaciones = new TextBox();
            lblObservaciones = new Label();
            lblEmpleado = new Label();
            txtEmpleado = new TextBox();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            cboCliente = new ComboBox();
            lblCliente = new Label();
            cboGato = new ComboBox();
            lblGato = new Label();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            dgvAdopciones = new DataGridView();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            grpNueva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdopciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("League Spartan", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(22, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(612, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REGISTRO Y GESTIÓN DE ADOPCIONES";
            // 
            // grpNueva
            // 
            grpNueva.BackColor = Color.Transparent;
            grpNueva.Controls.Add(btnLimpiar);
            grpNueva.Controls.Add(btnRegistrar);
            grpNueva.Controls.Add(txtObservaciones);
            grpNueva.Controls.Add(lblObservaciones);
            grpNueva.Controls.Add(lblEmpleado);
            grpNueva.Controls.Add(txtEmpleado);
            grpNueva.Controls.Add(dtpFecha);
            grpNueva.Controls.Add(lblFecha);
            grpNueva.Controls.Add(cboCliente);
            grpNueva.Controls.Add(lblCliente);
            grpNueva.Controls.Add(cboGato);
            grpNueva.Controls.Add(lblGato);
            grpNueva.FlatStyle = FlatStyle.Flat;
            grpNueva.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpNueva.Location = new Point(22, 65);
            grpNueva.Name = "grpNueva";
            grpNueva.Size = new Size(338, 712);
            grpNueva.TabIndex = 1;
            grpNueva.TabStop = false;
            grpNueva.Text = "Nueva Adopción";
            // 
            // btnLimpiar
            // 
            btnLimpiar.FlatAppearance.BorderSize = 2;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(18, 644);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(303, 53);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(235, 175, 175);
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(18, 570);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(303, 53);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "Registrar Adopción";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Font = new Font("Arial", 9F);
            txtObservaciones.Location = new Point(18, 328);
            txtObservaciones.MaxLength = 250;
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.ScrollBars = ScrollBars.Vertical;
            txtObservaciones.Size = new Size(303, 80);
            txtObservaciones.TabIndex = 9;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Arial", 12F);
            lblObservaciones.Location = new Point(18, 296);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(216, 23);
            lblObservaciones.TabIndex = 8;
            lblObservaciones.Text = "Observaciones / Notas:";
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Font = new Font("Arial", 12F);
            lblEmpleado.Location = new Point(22, 226);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(153, 23);
            lblEmpleado.TabIndex = 7;
            lblEmpleado.Text = "Registrado por: ";
            // 
            // txtEmpleado
            // 
            txtEmpleado.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpleado.Location = new Point(18, 252);
            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.ReadOnly = true;
            txtEmpleado.Size = new Size(303, 27);
            txtEmpleado.TabIndex = 6;
            // 
            // dtpFecha
            // 
            dtpFecha.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(22, 185);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(160, 27);
            dtpFecha.TabIndex = 5;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Arial", 12F);
            lblFecha.Location = new Point(18, 155);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(183, 23);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha de adopción:";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(18, 118);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(303, 28);
            cboCliente.TabIndex = 3;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Arial", 12F);
            lblCliente.Location = new Point(18, 95);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(170, 23);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente adoptante:";
            // 
            // cboGato
            // 
            cboGato.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGato.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboGato.FormattingEnabled = true;
            cboGato.Location = new Point(18, 58);
            cboGato.Name = "cboGato";
            cboGato.Size = new Size(303, 28);
            cboGato.TabIndex = 1;
            // 
            // lblGato
            // 
            lblGato.AutoSize = true;
            lblGato.Font = new Font("Arial", 12F);
            lblGato.Location = new Point(22, 35);
            lblGato.Name = "lblGato";
            lblGato.Size = new Size(151, 23);
            lblGato.TabIndex = 0;
            lblGato.Text = "Gato a adoptar:";
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuscar.Location = new Point(382, 72);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(131, 20);
            lblBuscar.TabIndex = 2;
            lblBuscar.Text = "Buscar Adopción:";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(523, 68);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(442, 27);
            txtBuscar.TabIndex = 3;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvAdopciones
            // 
            dgvAdopciones.AllowUserToAddRows = false;
            dgvAdopciones.AllowUserToDeleteRows = false;
            dgvAdopciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdopciones.BackgroundColor = SystemColors.ButtonFace;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle5.Font = new Font("Arial", 9.5F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvAdopciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvAdopciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAdopciones.Location = new Point(382, 105);
            dgvAdopciones.MultiSelect = false;
            dgvAdopciones.Name = "dgvAdopciones";
            dgvAdopciones.ReadOnly = true;
            dgvAdopciones.RowHeadersVisible = false;
            dgvAdopciones.RowHeadersWidth = 62;
            dgvAdopciones.RowTemplate.Height = 28;
            dgvAdopciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdopciones.Size = new Size(739, 530);
            dgvAdopciones.TabIndex = 4;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.p1;
            pictureBox3.InitialImage = Properties.Resources.Cat;
            pictureBox3.Location = new Point(971, -54);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(256, 265);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 15;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.p3;
            pictureBox1.InitialImage = Properties.Resources.Cat;
            pictureBox1.Location = new Point(257, 506);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(256, 265);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.None;
            pictureBox2.Image = Properties.Resources.Cat;
            pictureBox2.InitialImage = Properties.Resources.Cat;
            pictureBox2.Location = new Point(772, 695);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(361, 179);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            // 
            // FrmAdopciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1155, 789);
            Controls.Add(dgvAdopciones);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(grpNueva);
            Controls.Add(lblTitulo);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FrmAdopciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Adopciones";
            Load += FrmAdopciones_Load;
            grpNueva.ResumeLayout(false);
            grpNueva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdopciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpNueva;
        private System.Windows.Forms.Label lblGato;
        private System.Windows.Forms.ComboBox cboGato;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.TextBox txtEmpleado;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvAdopciones;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}