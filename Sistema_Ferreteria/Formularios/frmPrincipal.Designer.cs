namespace Sistema_Ferreteria.Formularios
{
    partial class frmPrincipal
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
            menuStrip2 = new MenuStrip();
            empleadosToolStripMenuItem = new ToolStripMenuItem();
            menuEmpleadosToolStripMenuItem = new ToolStripMenuItem();
            menuClientesToolStripMenuItem = new ToolStripMenuItem();
            menuProductosToolStripMenuItem = new ToolStripMenuItem();
            menuCategoriasToolStripMenuItem = new ToolStripMenuItem();
            menuMarcasToolStripMenuItem = new ToolStripMenuItem();
            menuProveedoresToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            menuVentasToolStripMenuItem = new ToolStripMenuItem();
            reportesToolStripMenuItem = new ToolStripMenuItem();
            menuReporteVentasToolStripMenuItem = new ToolStripMenuItem();
            sesiónToolStripMenuItem = new ToolStripMenuItem();
            menuCerrarSesionToolStripMenuItem = new ToolStripMenuItem();
            menuSalirToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblUsuarioActivo = new ToolStripStatusLabel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            menuStrip2.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip2
            // 
            menuStrip2.BackColor = Color.Orange;
            menuStrip2.Dock = DockStyle.Left;
            menuStrip2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            menuStrip2.ImageScalingSize = new Size(20, 20);
            menuStrip2.Items.AddRange(new ToolStripItem[] { empleadosToolStripMenuItem, clientesToolStripMenuItem, reportesToolStripMenuItem, sesiónToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(176, 593);
            menuStrip2.TabIndex = 1;
            menuStrip2.Text = "menuStrip2";
            // 
            // empleadosToolStripMenuItem
            // 
            empleadosToolStripMenuItem.BackColor = Color.Yellow;
            empleadosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuEmpleadosToolStripMenuItem, menuClientesToolStripMenuItem, menuProductosToolStripMenuItem, menuCategoriasToolStripMenuItem, menuMarcasToolStripMenuItem, menuProveedoresToolStripMenuItem });
            empleadosToolStripMenuItem.ForeColor = Color.Black;
            empleadosToolStripMenuItem.Margin = new Padding(0, 4, 0, 4);
            empleadosToolStripMenuItem.Name = "empleadosToolStripMenuItem";
            empleadosToolStripMenuItem.Size = new Size(163, 36);
            empleadosToolStripMenuItem.Text = "Catálogos";
            empleadosToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // menuEmpleadosToolStripMenuItem
            // 
            menuEmpleadosToolStripMenuItem.Name = "menuEmpleadosToolStripMenuItem";
            menuEmpleadosToolStripMenuItem.Size = new Size(245, 36);
            menuEmpleadosToolStripMenuItem.Text = "Empleados";
            menuEmpleadosToolStripMenuItem.Click += menuEmpleadosToolStripMenuItem_Click;
            // 
            // menuClientesToolStripMenuItem
            // 
            menuClientesToolStripMenuItem.Name = "menuClientesToolStripMenuItem";
            menuClientesToolStripMenuItem.Size = new Size(245, 36);
            menuClientesToolStripMenuItem.Text = "Clientes";
            menuClientesToolStripMenuItem.Click += menuClientesToolStripMenuItem_Click;
            // 
            // menuProductosToolStripMenuItem
            // 
            menuProductosToolStripMenuItem.Name = "menuProductosToolStripMenuItem";
            menuProductosToolStripMenuItem.Size = new Size(245, 36);
            menuProductosToolStripMenuItem.Text = "Productos";
            menuProductosToolStripMenuItem.Click += menuProductosToolStripMenuItem_Click;
            // 
            // menuCategoriasToolStripMenuItem
            // 
            menuCategoriasToolStripMenuItem.Name = "menuCategoriasToolStripMenuItem";
            menuCategoriasToolStripMenuItem.Size = new Size(245, 36);
            menuCategoriasToolStripMenuItem.Text = "Categorias";
            menuCategoriasToolStripMenuItem.Click += menuCategoriasToolStripMenuItem_Click_1;
            // 
            // menuMarcasToolStripMenuItem
            // 
            menuMarcasToolStripMenuItem.Name = "menuMarcasToolStripMenuItem";
            menuMarcasToolStripMenuItem.Size = new Size(245, 36);
            menuMarcasToolStripMenuItem.Text = "Marcas";
            menuMarcasToolStripMenuItem.Click += menuMarcasToolStripMenuItem_Click_1;
            // 
            // menuProveedoresToolStripMenuItem
            // 
            menuProveedoresToolStripMenuItem.Name = "menuProveedoresToolStripMenuItem";
            menuProveedoresToolStripMenuItem.Size = new Size(245, 36);
            menuProveedoresToolStripMenuItem.Text = "Proveedores";
            menuProveedoresToolStripMenuItem.Click += menuProveedoresToolStripMenuItem_Click_1;
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.BackColor = Color.Yellow;
            clientesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuVentasToolStripMenuItem });
            clientesToolStripMenuItem.ForeColor = Color.Black;
            clientesToolStripMenuItem.Margin = new Padding(0, 4, 0, 4);
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(163, 36);
            clientesToolStripMenuItem.Text = "Operaciones";
            // 
            // menuVentasToolStripMenuItem
            // 
            menuVentasToolStripMenuItem.Name = "menuVentasToolStripMenuItem";
            menuVentasToolStripMenuItem.Size = new Size(287, 36);
            menuVentasToolStripMenuItem.Text = "Registrar Ventas";
            menuVentasToolStripMenuItem.Click += menuVentasToolStripMenuItem_Click;
            // 
            // reportesToolStripMenuItem
            // 
            reportesToolStripMenuItem.BackColor = Color.Yellow;
            reportesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuReporteVentasToolStripMenuItem });
            reportesToolStripMenuItem.ForeColor = Color.Black;
            reportesToolStripMenuItem.Margin = new Padding(0, 4, 0, 4);
            reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            reportesToolStripMenuItem.Size = new Size(163, 36);
            reportesToolStripMenuItem.Text = "Reportes";
            reportesToolStripMenuItem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // menuReporteVentasToolStripMenuItem
            // 
            menuReporteVentasToolStripMenuItem.Name = "menuReporteVentasToolStripMenuItem";
            menuReporteVentasToolStripMenuItem.Size = new Size(316, 36);
            menuReporteVentasToolStripMenuItem.Text = "Historial de Ventas";
            menuReporteVentasToolStripMenuItem.Click += menuReporteVentasToolStripMenuItem_Click;
            // 
            // sesiónToolStripMenuItem
            // 
            sesiónToolStripMenuItem.BackColor = Color.Yellow;
            sesiónToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuCerrarSesionToolStripMenuItem, menuSalirToolStripMenuItem });
            sesiónToolStripMenuItem.ForeColor = Color.Black;
            sesiónToolStripMenuItem.Margin = new Padding(0, 4, 0, 4);
            sesiónToolStripMenuItem.Name = "sesiónToolStripMenuItem";
            sesiónToolStripMenuItem.Size = new Size(163, 36);
            sesiónToolStripMenuItem.Text = "Sesión";
            // 
            // menuCerrarSesionToolStripMenuItem
            // 
            menuCerrarSesionToolStripMenuItem.Name = "menuCerrarSesionToolStripMenuItem";
            menuCerrarSesionToolStripMenuItem.Size = new Size(254, 36);
            menuCerrarSesionToolStripMenuItem.Text = "Cerrar Sesión";
            menuCerrarSesionToolStripMenuItem.Click += menuCerrarSesionToolStripMenuItem_Click;
            // 
            // menuSalirToolStripMenuItem
            // 
            menuSalirToolStripMenuItem.Name = "menuSalirToolStripMenuItem";
            menuSalirToolStripMenuItem.Size = new Size(254, 36);
            menuSalirToolStripMenuItem.Text = "Salir";
            menuSalirToolStripMenuItem.Click += menuSalirToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.MidnightBlue;
            statusStrip1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblUsuarioActivo });
            statusStrip1.Location = new Point(176, 559);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(776, 34);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblUsuarioActivo
            // 
            lblUsuarioActivo.ForeColor = SystemColors.ButtonHighlight;
            lblUsuarioActivo.Name = "lblUsuarioActivo";
            lblUsuarioActivo.Size = new Size(193, 28);
            lblUsuarioActivo.Text = "Usuario conectado:";
            lblUsuarioActivo.Click += lblUsuarioActivo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(484, 124);
            label1.Name = "label1";
            label1.Size = new Size(149, 32);
            label1.TabIndex = 4;
            label1.Text = "Bienvenido ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo_ferre_trans;
            pictureBox1.Location = new Point(434, 186);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(246, 185);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(434, 384);
            label2.Name = "label2";
            label2.Size = new Size(246, 32);
            label2.TabIndex = 6;
            label2.Text = "Ferreteria - San José";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(717, 539);
            label3.Name = "label3";
            label3.Size = new Size(223, 20);
            label3.TabIndex = 7;
            label3.Text = "Todos los derechos reservados";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(952, 593);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip2);
            ForeColor = SystemColors.ActiveCaptionText;
            MainMenuStrip = menuStrip2;
            MinimizeBox = false;
            Name = "frmPrincipal";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ferretería - San José";
            Load += frmPrincipal_Load;
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip2;
        private ToolStripMenuItem empleadosToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem menuEmpleadosToolStripMenuItem;
        private ToolStripMenuItem menuClientesToolStripMenuItem;
        private ToolStripMenuItem menuProductosToolStripMenuItem;
        private ToolStripMenuItem menuVentasToolStripMenuItem;
        private ToolStripMenuItem reportesToolStripMenuItem;
        private ToolStripMenuItem menuReporteVentasToolStripMenuItem;
        private ToolStripMenuItem sesiónToolStripMenuItem;
        private ToolStripMenuItem menuCerrarSesionToolStripMenuItem;
        private ToolStripMenuItem menuSalirToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblUsuarioActivo;
        private ToolStripMenuItem menuCategoriasToolStripMenuItem;
        private ToolStripMenuItem menuMarcasToolStripMenuItem;
        private ToolStripMenuItem menuProveedoresToolStripMenuItem;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
    }
}