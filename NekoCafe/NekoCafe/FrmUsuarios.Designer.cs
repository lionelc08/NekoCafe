namespace NekoCafe
{
    partial class FrmUsuarios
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
            lblTitulo = new Label();
            grpDatos = new GroupBox();
            chkActivo = new CheckBox();
            cboRol = new ComboBox();
            lblRol = new Label();
            txtConfirmar = new TextBox();
            lblConfirmar = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtNombreCompleto = new TextBox();
            lblNombreCompleto = new Label();
            txtNombreUsuario = new TextBox();
            lblNombreUsuario = new Label();
            txtId = new TextBox();
            lblId = new Label();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            dgvUsuarios = new DataGridView();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            pictureBox2 = new PictureBox();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("League Spartan", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(25, 19);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(324, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de usuarios";
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(chkActivo);
            grpDatos.Controls.Add(cboRol);
            grpDatos.Controls.Add(lblRol);
            grpDatos.Controls.Add(txtConfirmar);
            grpDatos.Controls.Add(lblConfirmar);
            grpDatos.Controls.Add(txtPassword);
            grpDatos.Controls.Add(lblPassword);
            grpDatos.Controls.Add(txtNombreCompleto);
            grpDatos.Controls.Add(lblNombreCompleto);
            grpDatos.Controls.Add(txtNombreUsuario);
            grpDatos.Controls.Add(lblNombreUsuario);
            grpDatos.Controls.Add(txtId);
            grpDatos.Controls.Add(lblId);
            grpDatos.Font = new Font("Arial", 12F);
            grpDatos.Location = new Point(25, 84);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(453, 338);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del usuario";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Location = new Point(27, 305);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(85, 27);
            chkActivo.TabIndex = 14;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // cboRol
            // 
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRol.FormattingEnabled = true;
            cboRol.Items.AddRange(new object[] { "Admin", "Empleado" });
            cboRol.Location = new Point(17, 255);
            cboRol.Name = "cboRol";
            cboRol.Size = new Size(280, 31);
            cboRol.TabIndex = 13;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(17, 232);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(45, 23);
            lblRol.TabIndex = 12;
            lblRol.Text = "Rol:";
            // 
            // txtConfirmar
            // 
            txtConfirmar.Location = new Point(225, 185);
            txtConfirmar.MaxLength = 50;
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(222, 30);
            txtConfirmar.TabIndex = 11;
            txtConfirmar.UseSystemPasswordChar = true;
            // 
            // lblConfirmar
            // 
            lblConfirmar.AutoSize = true;
            lblConfirmar.Location = new Point(225, 162);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(96, 23);
            lblConfirmar.TabIndex = 10;
            lblConfirmar.Text = "Confirmar";
            lblConfirmar.Click += lblConfirmar_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(17, 185);
            txtPassword.MaxLength = 50;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(197, 30);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(17, 162);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(104, 23);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Password:";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(17, 121);
            txtNombreCompleto.MaxLength = 100;
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(430, 30);
            txtNombreCompleto.TabIndex = 7;
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Location = new Point(17, 98);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(175, 23);
            lblNombreCompleto.TabIndex = 6;
            lblNombreCompleto.Text = "Nombre Completo:";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(225, 53);
            txtNombreUsuario.MaxLength = 30;
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(222, 30);
            txtNombreUsuario.TabIndex = 5;
            txtNombreUsuario.TextChanged += textBox2_TextChanged;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(225, 30);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(182, 23);
            lblNombreUsuario.TabIndex = 4;
            lblNombreUsuario.Text = "Nombre de usuario:";
            // 
            // txtId
            // 
            txtId.Location = new Point(17, 53);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(197, 30);
            txtId.TabIndex = 3;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(17, 30);
            lblId.Name = "lblId";
            lblId.Size = new Size(36, 23);
            lblId.TabIndex = 2;
            lblId.Text = "ID:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(565, 85);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(607, 27);
            txtBuscar.TabIndex = 16;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(565, 62);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(55, 20);
            lblBuscar.TabIndex = 15;
            lblBuscar.Text = "Buscar:";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.BackgroundColor = SystemColors.ButtonFace;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvUsuarios.DefaultCellStyle = dataGridViewCellStyle1;
            dgvUsuarios.Location = new Point(565, 137);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvUsuarios.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(607, 352);
            dgvUsuarios.TabIndex = 2;
            dgvUsuarios.CellContentClick += dgvUsuarios_CellContentClick;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(20, 20, 20);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnNuevo.ForeColor = SystemColors.ButtonHighlight;
            btnNuevo.Location = new Point(268, 439);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(212, 50);
            btnNuevo.TabIndex = 3;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.ButtonFace;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnGuardar.Location = new Point(25, 439);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(221, 50);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guarda";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(235, 175, 175);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnActualizar.Location = new Point(25, 507);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(460, 50);
            btnActualizar.TabIndex = 5;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ButtonFace;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("League Spartan", 10.2F, FontStyle.Bold);
            btnEliminar.Location = new Point(565, 507);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(202, 50);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.None;
            pictureBox2.Image = Properties.Resources.Cat;
            pictureBox2.InitialImage = Properties.Resources.Cat;
            pictureBox2.Location = new Point(12, 457);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1234, 478);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1208, 591);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvUsuarios);
            Controls.Add(grpDatos);
            Controls.Add(lblTitulo);
            Controls.Add(pictureBox2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmUsuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmUsuarios";
            Load += FrmUsuarios_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private GroupBox grpDatos;
        private TextBox txtId;
        private Label lblId;
        private TextBox txtNombreUsuario;
        private Label lblNombreUsuario;
        private ComboBox cboRol;
        private Label lblRol;
        private TextBox txtConfirmar;
        private Label lblConfirmar;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtNombreCompleto;
        private Label lblNombreCompleto;
        private DataGridView dgvUsuarios;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private CheckBox chkActivo;
        private PictureBox pictureBox2;
    }
}