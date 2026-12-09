namespace NekoCafe
{
    partial class FrmAlertas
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
            dgvAlertas = new DataGridView();
            btnRefrescar = new Button();
            btnMarcarLeida = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAlertas).BeginInit();
            SuspendLayout();
            // 
            // dgvAlertas
            // 
            dgvAlertas.AllowUserToAddRows = false;
            dgvAlertas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlertas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlertas.Location = new Point(202, 40);
            dgvAlertas.MultiSelect = false;
            dgvAlertas.Name = "dgvAlertas";
            dgvAlertas.ReadOnly = true;
            dgvAlertas.RowHeadersWidth = 62;
            dgvAlertas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlertas.Size = new Size(360, 225);
            dgvAlertas.TabIndex = 0;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Location = new Point(231, 356);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(112, 34);
            btnRefrescar.TabIndex = 1;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnMarcarLeida
            // 
            btnMarcarLeida.Location = new Point(391, 356);
            btnMarcarLeida.Name = "btnMarcarLeida";
            btnMarcarLeida.Size = new Size(155, 34);
            btnMarcarLeida.TabIndex = 2;
            btnMarcarLeida.Text = "Marcar Leída";
            btnMarcarLeida.UseVisualStyleBackColor = true;
            btnMarcarLeida.Click += btnMarcarLeida_Click;
            // 
            // FrmAlertas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMarcarLeida);
            Controls.Add(btnRefrescar);
            Controls.Add(dgvAlertas);
            Name = "FrmAlertas";
            Text = "FrmAlertas";
            Load += FrmAlertas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAlertas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAlertas;
        private Button btnRefrescar;
        private Button btnMarcarLeida;
    }
}