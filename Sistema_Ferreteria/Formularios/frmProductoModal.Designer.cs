namespace Sistema_Ferreteria.Formularios
{
    partial class frmProductoModal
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
            lblTituloModal = new Label();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            numPrecio = new NumericUpDown();
            numStock = new NumericUpDown();
            btnGuardar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbCategoria = new ComboBox();
            cmbMarca = new ComboBox();
            cmbProveedor = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            SuspendLayout();
            // 
            // lblTituloModal
            // 
            lblTituloModal.AutoSize = true;
            lblTituloModal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTituloModal.ForeColor = SystemColors.ButtonHighlight;
            lblTituloModal.Location = new Point(147, 37);
            lblTituloModal.Name = "lblTituloModal";
            lblTituloModal.Size = new Size(98, 28);
            lblTituloModal.TabIndex = 0;
            lblTituloModal.Text = "Producto";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(199, 94);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(219, 27);
            txtNombre.TabIndex = 1;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(199, 135);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(219, 27);
            txtDescripcion.TabIndex = 2;
            txtDescripcion.TextChanged += txtDescripcion_TextChanged;
            // 
            // numPrecio
            // 
            numPrecio.Location = new Point(199, 300);
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(219, 27);
            numPrecio.TabIndex = 3;
            numPrecio.ValueChanged += numPrecio_ValueChanged;
            // 
            // numStock
            // 
            numStock.Location = new Point(199, 342);
            numStock.Name = "numStock";
            numStock.Size = new Size(219, 27);
            numStock.TabIndex = 4;
            numStock.ValueChanged += numStock_ValueChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.DeepSkyBlue;
            btnGuardar.Location = new Point(100, 406);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.ForeColor = SystemColors.ButtonHighlight;
            btnCancelar.Location = new Point(300, 406);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(47, 93);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 7;
            label1.Text = "Nombre: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(47, 134);
            label2.Name = "label2";
            label2.Size = new Size(134, 28);
            label2.TabIndex = 8;
            label2.Text = "Descripción: ";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(50, 299);
            label3.Name = "label3";
            label3.Size = new Size(82, 28);
            label3.TabIndex = 9;
            label3.Text = "Precio: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(50, 341);
            label4.Name = "label4";
            label4.Size = new Size(76, 28);
            label4.TabIndex = 10;
            label4.Text = "Stock: ";
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(199, 177);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(219, 28);
            cmbCategoria.TabIndex = 11;
            // 
            // cmbMarca
            // 
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(199, 218);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(219, 28);
            cmbMarca.TabIndex = 12;
            // 
            // cmbProveedor
            // 
            cmbProveedor.FormattingEnabled = true;
            cmbProveedor.Location = new Point(198, 258);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(220, 28);
            cmbProveedor.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(47, 177);
            label5.Name = "label5";
            label5.Size = new Size(108, 28);
            label5.TabIndex = 14;
            label5.Text = "Categoria:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(50, 218);
            label6.Name = "label6";
            label6.Size = new Size(76, 28);
            label6.TabIndex = 15;
            label6.Text = "Marca:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(50, 258);
            label7.Name = "label7";
            label7.Size = new Size(115, 28);
            label7.TabIndex = 16;
            label7.Text = "Proveedor:";
            // 
            // frmProductoModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(487, 474);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(cmbProveedor);
            Controls.Add(cmbMarca);
            Controls.Add(cmbCategoria);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(numStock);
            Controls.Add(numPrecio);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(lblTituloModal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmProductoModal";
            StartPosition = FormStartPosition.CenterParent;
            Load += frmProductoModal_Load;
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloModal;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private NumericUpDown numPrecio;
        private NumericUpDown numStock;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbCategoria;
        private ComboBox cmbMarca;
        private ComboBox cmbProveedor;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}