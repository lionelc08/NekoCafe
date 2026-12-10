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
            dgvAlertas.Location = new Point(162, 32);
            dgvAlertas.Margin = new Padding(2);
            dgvAlertas.MultiSelect = false;
            dgvAlertas.Name = "dgvAlertas";
            dgvAlertas.ReadOnly = true;
            dgvAlertas.RowHeadersWidth = 62;
            dgvAlertas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlertas.Size = new Size(288, 180);
            dgvAlertas.TabIndex = 0;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Location = new Point(185, 285);
            btnRefrescar.Margin = new Padding(2);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(90, 27);
            btnRefrescar.TabIndex = 1;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnMarcarLeida
            // 
            btnMarcarLeida.Location = new Point(313, 285);
            btnMarcarLeida.Margin = new Padding(2);
            btnMarcarLeida.Name = "btnMarcarLeida";
            btnMarcarLeida.Size = new Size(124, 27);
            btnMarcarLeida.TabIndex = 2;
            btnMarcarLeida.Text = "Marcar Leída";
            btnMarcarLeida.UseVisualStyleBackColor = true;
            btnMarcarLeida.Visible = false;
            // 
            // FrmAlertas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 360);
            Controls.Add(btnMarcarLeida);
            Controls.Add(btnRefrescar);
            Controls.Add(dgvAlertas);
            Margin = new Padding(2);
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