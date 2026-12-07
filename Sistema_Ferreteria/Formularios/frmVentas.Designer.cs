namespace Sistema_Ferreteria.Formularios
{
    partial class frmVentas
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
            cmbCliente = new ComboBox();
            label1 = new Label();
            lblEmpleado = new Label();
            dtpFechaVenta = new DateTimePicker();
            panel1 = new Panel();
            panel2 = new Panel();
            label3 = new Label();
            label2 = new Label();
            numCantidad = new NumericUpDown();
            lblPrecioUnitario = new Label();
            lblStockDisponible = new Label();
            cmbProducto = new ComboBox();
            btnAgregarProducto = new Button();
            btnQuitarProducto = new Button();
            dgvDetalleVenta = new DataGridView();
            lblTotalVenta = new Label();
            btnRegistrarVenta = new Button();
            btnLimpiar = new Button();
            label4 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).BeginInit();
            SuspendLayout();
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(115, 65);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(187, 28);
            cmbCliente.TabIndex = 0;
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Orange;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(30, 70);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 1;
            label1.Text = "Cliente";
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.BackColor = Color.Orange;
            lblEmpleado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpleado.Location = new Point(30, 128);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(86, 20);
            lblEmpleado.TabIndex = 2;
            lblEmpleado.Text = "Empleado: ";
            lblEmpleado.Click += lblEmpleado_Click;
            // 
            // dtpFechaVenta
            // 
            dtpFechaVenta.Location = new Point(13, 123);
            dtpFechaVenta.Name = "dtpFechaVenta";
            dtpFechaVenta.Size = new Size(250, 27);
            dtpFechaVenta.TabIndex = 3;
            dtpFechaVenta.ValueChanged += dtpFechaVenta_ValueChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Orange;
            panel1.Controls.Add(dtpFechaVenta);
            panel1.Location = new Point(17, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(350, 198);
            panel1.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Orange;
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(numCantidad);
            panel2.Controls.Add(lblPrecioUnitario);
            panel2.Controls.Add(lblStockDisponible);
            panel2.Controls.Add(cmbProducto);
            panel2.Location = new Point(408, 51);
            panel2.Name = "panel2";
            panel2.Size = new Size(370, 198);
            panel2.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(22, 170);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 5;
            label3.Text = "Cantidad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(22, 22);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 4;
            label2.Text = "Producto:";
            // 
            // numCantidad
            // 
            numCantidad.Location = new Point(116, 163);
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(150, 27);
            numCantidad.TabIndex = 3;
            numCantidad.ValueChanged += numCantidad_ValueChanged;
            // 
            // lblPrecioUnitario
            // 
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecioUnitario.Location = new Point(22, 115);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(56, 20);
            lblPrecioUnitario.TabIndex = 2;
            lblPrecioUnitario.Text = "Precio:";
            lblPrecioUnitario.Click += lblPrecioUnitario_Click;
            // 
            // lblStockDisponible
            // 
            lblStockDisponible.AutoSize = true;
            lblStockDisponible.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockDisponible.Location = new Point(22, 68);
            lblStockDisponible.Name = "lblStockDisponible";
            lblStockDisponible.Size = new Size(52, 20);
            lblStockDisponible.TabIndex = 1;
            lblStockDisponible.Text = "Stock:";
            lblStockDisponible.Click += lblStockDisponible_Click;
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(116, 14);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(186, 28);
            cmbProducto.TabIndex = 0;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged_1;
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.BackColor = Color.LimeGreen;
            btnAgregarProducto.Location = new Point(176, 258);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(158, 29);
            btnAgregarProducto.TabIndex = 6;
            btnAgregarProducto.Text = "Agregar al Carrito";
            btnAgregarProducto.UseVisualStyleBackColor = false;
            btnAgregarProducto.Click += btnAgregarProducto_Click_1;
            // 
            // btnQuitarProducto
            // 
            btnQuitarProducto.BackColor = Color.Red;
            btnQuitarProducto.ForeColor = SystemColors.ButtonHighlight;
            btnQuitarProducto.Location = new Point(501, 258);
            btnQuitarProducto.Name = "btnQuitarProducto";
            btnQuitarProducto.Size = new Size(94, 29);
            btnQuitarProducto.TabIndex = 7;
            btnQuitarProducto.Text = "Quitar Seleccionado";
            btnQuitarProducto.UseVisualStyleBackColor = false;
            btnQuitarProducto.Click += btnQuitarProducto_Click_1;
            // 
            // dgvDetalleVenta
            // 
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleVenta.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDetalleVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVenta.Location = new Point(2, 301);
            dgvDetalleVenta.MultiSelect = false;
            dgvDetalleVenta.Name = "dgvDetalleVenta";
            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.RowHeadersWidth = 51;
            dgvDetalleVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVenta.Size = new Size(793, 188);
            dgvDetalleVenta.TabIndex = 8;
            dgvDetalleVenta.CellContentClick += dgvDetalleVenta_CellContentClick;
            // 
            // lblTotalVenta
            // 
            lblTotalVenta.AutoSize = true;
            lblTotalVenta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalVenta.ForeColor = SystemColors.ButtonHighlight;
            lblTotalVenta.Location = new Point(30, 513);
            lblTotalVenta.Name = "lblTotalVenta";
            lblTotalVenta.Size = new Size(70, 28);
            lblTotalVenta.TabIndex = 9;
            lblTotalVenta.Text = "Total: ";
            lblTotalVenta.Click += lblTotalVenta_Click;
            // 
            // btnRegistrarVenta
            // 
            btnRegistrarVenta.BackColor = Color.LimeGreen;
            btnRegistrarVenta.Location = new Point(246, 513);
            btnRegistrarVenta.Name = "btnRegistrarVenta";
            btnRegistrarVenta.Size = new Size(133, 29);
            btnRegistrarVenta.TabIndex = 10;
            btnRegistrarVenta.Text = "Registrar Venta";
            btnRegistrarVenta.UseVisualStyleBackColor = false;
            btnRegistrarVenta.Click += btnRegistrarVenta_Click_1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.DeepSkyBlue;
            btnLimpiar.Location = new Point(501, 513);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(289, 14);
            label4.Name = "label4";
            label4.Size = new Size(208, 28);
            label4.TabIndex = 12;
            label4.Text = "Realización de venta";
            // 
            // frmVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(800, 566);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrarVenta);
            Controls.Add(lblTotalVenta);
            Controls.Add(dgvDetalleVenta);
            Controls.Add(btnQuitarProducto);
            Controls.Add(btnAgregarProducto);
            Controls.Add(panel2);
            Controls.Add(lblEmpleado);
            Controls.Add(cmbCliente);
            Controls.Add(panel1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmVentas";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmVentas_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCliente;
        private Label label1;
        private Label lblEmpleado;
        private DateTimePicker dtpFechaVenta;
        private Panel panel1;
        private Panel panel2;
        private NumericUpDown numCantidad;
        private Label lblPrecioUnitario;
        private Label lblStockDisponible;
        private ComboBox cmbProducto;
        private Label label3;
        private Label label2;
        private Button btnAgregarProducto;
        private Button btnQuitarProducto;
        private DataGridView dgvDetalleVenta;
        private Label lblTotalVenta;
        private Button btnRegistrarVenta;
        private Button btnLimpiar;
        private Label label4;
    }
}