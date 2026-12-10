namespace NekoCafe
{
    partial class FrmPrincipal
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
            components = new System.ComponentModel.Container();
            menuStrip2 = new MenuStrip();
            mnuGatos = new ToolStripMenuItem();
            mnuClientes = new ToolStripMenuItem();
            mnuAdopciones = new ToolStripMenuItem();
            mnuReservas = new ToolStripMenuItem();
            mnuInventario = new ToolStripMenuItem();
            mnuAdministracion = new ToolStripMenuItem();
            mnuUsuarios = new ToolStripMenuItem();
            mnuBitacora = new ToolStripMenuItem();
            mnuSesion = new ToolStripMenuItem();
            mnuCerrarSesion = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            mnuMatch = new ToolStripMenuItem();
            lblBienvenida = new Label();
            lblAlertas = new ToolStripMenuItem();
            tmrAlertas = new System.Windows.Forms.Timer(components);
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip2
            // 
            menuStrip2.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip2.ImageScalingSize = new Size(20, 20);
            menuStrip2.Items.AddRange(new ToolStripItem[] { mnuGatos, mnuClientes, mnuAdopciones, mnuReservas, mnuInventario, mnuAdministracion, mnuSesion, mnuMatch, lblAlertas });
            menuStrip2.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Padding = new Padding(320, 2, 0, 2);
            menuStrip2.Size = new Size(1544, 31);
            menuStrip2.TabIndex = 1;
            menuStrip2.Text = "menuStrip2";
            menuStrip2.ItemClicked += menuStrip2_ItemClicked;
            // 
            // mnuGatos
            // 
            mnuGatos.Name = "mnuGatos";
            mnuGatos.Size = new Size(78, 27);
            mnuGatos.Text = "Gatos";
            mnuGatos.Click += mnuGatos_Click;
            // 
            // mnuClientes
            // 
            mnuClientes.Name = "mnuClientes";
            mnuClientes.Size = new Size(94, 27);
            mnuClientes.Text = "Clientes";
            mnuClientes.Click += mnuClientes_Click;
            // 
            // mnuAdopciones
            // 
            mnuAdopciones.Name = "mnuAdopciones";
            mnuAdopciones.Size = new Size(126, 27);
            mnuAdopciones.Text = "Adopciones";
            mnuAdopciones.Click += mnuAdopciones_Click;
            // 
            // mnuReservas
            // 
            mnuReservas.Name = "mnuReservas";
            mnuReservas.Size = new Size(107, 27);
            mnuReservas.Text = "Reservas";
            mnuReservas.Click += mnuReservas_Click;
            // 
            // mnuInventario
            // 
            mnuInventario.Name = "mnuInventario";
            mnuInventario.Size = new Size(109, 27);
            mnuInventario.Text = "Inventario";
            mnuInventario.Click += mnuInventario_Click;
            // 
            // mnuAdministracion
            // 
            mnuAdministracion.DropDownItems.AddRange(new ToolStripItem[] { mnuUsuarios, mnuBitacora });
            mnuAdministracion.Name = "mnuAdministracion";
            mnuAdministracion.Size = new Size(151, 27);
            mnuAdministracion.Text = "Administración";
            // 
            // mnuUsuarios
            // 
            mnuUsuarios.Name = "mnuUsuarios";
            mnuUsuarios.Size = new Size(170, 28);
            mnuUsuarios.Text = "Usuarios";
            mnuUsuarios.Click += mnuUsuarios_Click;
            // 
            // mnuBitacora
            // 
            mnuBitacora.Name = "mnuBitacora";
            mnuBitacora.Size = new Size(170, 28);
            mnuBitacora.Text = "Bitacora";
            mnuBitacora.Click += mnuBitacora_Click;
            // 
            // mnuSesion
            // 
            mnuSesion.DropDownItems.AddRange(new ToolStripItem[] { mnuCerrarSesion, mnuSalir });
            mnuSesion.Name = "mnuSesion";
            mnuSesion.Size = new Size(83, 27);
            mnuSesion.Text = "Sesión";
            // 
            // mnuCerrarSesion
            // 
            mnuCerrarSesion.Name = "mnuCerrarSesion";
            mnuCerrarSesion.Size = new Size(213, 28);
            mnuCerrarSesion.Text = "Cerrar sesión";
            mnuCerrarSesion.Click += mnuCerrarSesion_Click;
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(213, 28);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            // 
            // mnuMatch
            // 
            mnuMatch.Name = "mnuMatch";
            mnuMatch.Size = new Size(191, 27);
            mnuMatch.Text = "Match de adopción";
            mnuMatch.Click += mnuMatch_Click;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.BackColor = Color.Transparent;
            lblBienvenida.Font = new Font("League Spartan", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienvenida.Location = new Point(21, 57);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(95, 18);
            lblBienvenida.TabIndex = 2;
            lblBienvenida.Text = "Bienvenido";
            // 
            // lblAlertas
            // 
            lblAlertas.Alignment = ToolStripItemAlignment.Right;
            lblAlertas.Name = "lblAlertas";
            lblAlertas.Size = new Size(117, 27);
            lblAlertas.Text = "Alertas (0)";
            lblAlertas.Click += lblAlertas_Click;
            // 
            // tmrAlertas
            // 
            tmrAlertas.Enabled = true;
            tmrAlertas.Interval = 10000;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1544, 946);
            Controls.Add(lblBienvenida);
            Controls.Add(menuStrip2);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPrincipal";
            Load += FrmPrincipal_Load;
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip2;
        private ToolStripMenuItem mnuGatos;
        private ToolStripMenuItem mnuClientes;
        private ToolStripMenuItem mnuAdopciones;
        private ToolStripMenuItem mnuReservas;
        private ToolStripMenuItem mnuInventario;
        private ToolStripMenuItem mnuAdministracion;
        private ToolStripMenuItem mnuSesion;
        private ToolStripMenuItem mnuCerrarSesion;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem mnuUsuarios;
        private ToolStripMenuItem mnuBitacora;
        private Label lblBienvenida;
        private ToolStripMenuItem mnuMatch;
        private ToolStripMenuItem lblAlertas;
        private System.Windows.Forms.Timer tmrAlertas;
    }
}