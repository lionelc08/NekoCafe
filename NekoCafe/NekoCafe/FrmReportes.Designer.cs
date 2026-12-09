namespace NekoCafe
{
    partial class FrmReportes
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
            cboReporte = new ComboBox();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            lblDesde = new Label();
            lblHasta = new Label();
            btnGenerar = new Button();
            btnExportar = new Button();
            dgvReporte = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // cboReporte
            // 
            cboReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReporte.FormattingEnabled = true;
            cboReporte.Location = new Point(79, 41);
            cboReporte.Name = "cboReporte";
            cboReporte.Size = new Size(182, 33);
            cboReporte.TabIndex = 0;
            cboReporte.SelectedIndexChanged += cboReporte_SelectedIndexChanged;
            // 
            // dtpDesde
            // 
            dtpDesde.Location = new Point(79, 111);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(300, 31);
            dtpDesde.TabIndex = 1;
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(79, 179);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(300, 31);
            dtpHasta.TabIndex = 2;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(79, 83);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(66, 25);
            lblDesde.TabIndex = 3;
            lblDesde.Text = "Desde:";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(79, 151);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(57, 25);
            lblHasta.TabIndex = 4;
            lblHasta.Text = "Hasta";
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(267, 361);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(91, 37);
            btnGenerar.TabIndex = 5;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(424, 364);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(112, 34);
            btnExportar.TabIndex = 6;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(409, 83);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersWidth = 62;
            dgvReporte.Size = new Size(360, 225);
            dgvReporte.TabIndex = 7;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvReporte);
            Controls.Add(btnExportar);
            Controls.Add(btnGenerar);
            Controls.Add(lblHasta);
            Controls.Add(lblDesde);
            Controls.Add(dtpHasta);
            Controls.Add(dtpDesde);
            Controls.Add(cboReporte);
            Name = "FrmReportes";
            Text = "FrmReportes";
            Load += FrmReportes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboReporte;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Label lblDesde;
        private Label lblHasta;
        private Button btnGenerar;
        private Button btnExportar;
        private DataGridView dgvReporte;
    }
}