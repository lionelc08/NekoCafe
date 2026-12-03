namespace NekoCafe
{
    partial class FrmBitacora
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
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            cboAccion = new ComboBox();
            lblAccion = new Label();
            lblHasta = new Label();
            lblDesde = new Label();
            btnLimpiar = new Button();
            btnFiltrar = new Button();
            dgvBitacora = new DataGridView();
            lblTotal = new Label();
            txtBuscar = new TextBox();
            label1 = new Label();
            btnActualizar = new Button();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("League Spartan", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(21, 13);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(330, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Bitácora del sistema";
            // 
            // dtpDesde
            // 
            dtpDesde.Location = new Point(21, 93);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(293, 27);
            dtpDesde.TabIndex = 1;
            // 
            // dtpHasta
            // 
            dtpHasta.CalendarFont = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHasta.Location = new Point(21, 162);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(293, 27);
            dtpHasta.TabIndex = 2;
            // 
            // cboAccion
            // 
            cboAccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAccion.FormattingEnabled = true;
            cboAccion.Items.AddRange(new object[] { "Todas", "LOGIN", "LOGIN_FALLIDO", "LOGOUT", "CREAR", "EDITAR", "ELIMINAR", "ADOPCION", "RECEPCION_PEDIDO", "CANCELAR_PEDIDO" });
            cboAccion.Location = new Point(371, 92);
            cboAccion.Name = "cboAccion";
            cboAccion.Size = new Size(330, 28);
            cboAccion.TabIndex = 3;
            // 
            // lblAccion
            // 
            lblAccion.AutoSize = true;
            lblAccion.BackColor = Color.Transparent;
            lblAccion.Font = new Font("Arial", 12F);
            lblAccion.Location = new Point(371, 66);
            lblAccion.Name = "lblAccion";
            lblAccion.Size = new Size(68, 23);
            lblAccion.TabIndex = 4;
            lblAccion.Text = "Accion";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.BackColor = Color.Transparent;
            lblHasta.Font = new Font("Arial", 12F);
            lblHasta.Location = new Point(21, 136);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(61, 23);
            lblHasta.TabIndex = 5;
            lblHasta.Text = "Hasta";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.BackColor = Color.Transparent;
            lblDesde.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDesde.Location = new Point(21, 66);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(67, 23);
            lblDesde.TabIndex = 6;
            lblDesde.Text = "Desde";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(235, 175, 175);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(768, 84);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(335, 51);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnFiltrar
            // 
            btnFiltrar.FlatAppearance.BorderColor = Color.DarkGray;
            btnFiltrar.FlatAppearance.BorderSize = 2;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Font = new Font("Arial Rounded MT Bold", 12F);
            btnFiltrar.Location = new Point(768, 141);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(335, 50);
            btnFiltrar.TabIndex = 8;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = true;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // dgvBitacora
            // 
            dgvBitacora.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBitacora.BackgroundColor = SystemColors.ButtonFace;
            dgvBitacora.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(235, 175, 175);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvBitacora.DefaultCellStyle = dataGridViewCellStyle1;
            dgvBitacora.Location = new Point(21, 214);
            dgvBitacora.Name = "dgvBitacora";
            dgvBitacora.RowHeadersWidth = 51;
            dgvBitacora.Size = new Size(1082, 382);
            dgvBitacora.TabIndex = 9;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Arial", 12F);
            lblTotal.Location = new Point(21, 626);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(216, 23);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Registros mostrados: 0";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(371, 164);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(330, 27);
            txtBuscar.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial", 12F);
            label1.Location = new Point(371, 138);
            label1.Name = "label1";
            label1.Size = new Size(77, 23);
            label1.TabIndex = 12;
            label1.Text = "Buscar:";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(20, 20, 20);
            btnActualizar.FlatStyle = FlatStyle.Popup;
            btnActualizar.Font = new Font("Arial Rounded MT Bold", 12F);
            btnActualizar.ForeColor = SystemColors.ButtonHighlight;
            btnActualizar.Location = new Point(826, 617);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(250, 40);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.p1;
            pictureBox3.InitialImage = Properties.Resources.Cat;
            pictureBox3.Location = new Point(991, -36);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(209, 213);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 14;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.p2;
            pictureBox1.InitialImage = Properties.Resources.Cat;
            pictureBox1.Location = new Point(187, 474);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(514, 355);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // FrmBitacora
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1126, 670);
            Controls.Add(btnActualizar);
            Controls.Add(label1);
            Controls.Add(txtBuscar);
            Controls.Add(lblTotal);
            Controls.Add(dgvBitacora);
            Controls.Add(btnFiltrar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblDesde);
            Controls.Add(lblHasta);
            Controls.Add(lblAccion);
            Controls.Add(cboAccion);
            Controls.Add(dtpHasta);
            Controls.Add(dtpDesde);
            Controls.Add(lblTitulo);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmBitacora";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmBitacora";
            Load += FrmBitacora_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBitacora).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private ComboBox cboAccion;
        private Label lblAccion;
        private Label lblHasta;
        private Label lblDesde;
        private Button btnLimpiar;
        private Button btnFiltrar;
        private DataGridView dgvBitacora;
        private Label lblTotal;
        private TextBox txtBuscar;
        private Label label1;
        private Button btnActualizar;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
    }
}