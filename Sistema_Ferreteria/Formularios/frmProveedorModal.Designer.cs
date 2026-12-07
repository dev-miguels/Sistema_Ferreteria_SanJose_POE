namespace Sistema_Ferreteria.Formularios
{
    partial class frmProveedorModal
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
            txtNombreEmpresa = new TextBox();
            txtContacto = new TextBox();
            txtCorreo = new TextBox();
            txtDireccion = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtTelefono = new MaskedTextBox();
            SuspendLayout();
            // 
            // txtNombreEmpresa
            // 
            txtNombreEmpresa.Location = new Point(270, 101);
            txtNombreEmpresa.Name = "txtNombreEmpresa";
            txtNombreEmpresa.Size = new Size(256, 27);
            txtNombreEmpresa.TabIndex = 0;
            // 
            // txtContacto
            // 
            txtContacto.Location = new Point(270, 152);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(256, 27);
            txtContacto.TabIndex = 1;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(270, 252);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(256, 27);
            txtCorreo.TabIndex = 3;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(270, 304);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(256, 27);
            txtDireccion.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.DeepSkyBlue;
            btnGuardar.Location = new Point(139, 380);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click_2;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.ForeColor = SystemColors.ButtonHighlight;
            btnCancelar.Location = new Point(376, 380);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click_2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(286, 40);
            label1.Name = "label1";
            label1.Size = new Size(129, 28);
            label1.TabIndex = 7;
            label1.Text = "Proveedores";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(26, 101);
            label2.Name = "label2";
            label2.Size = new Size(238, 28);
            label2.TabIndex = 8;
            label2.Text = "Nombre de la empresa: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(123, 152);
            label3.Name = "label3";
            label3.Size = new Size(102, 28);
            label3.TabIndex = 9;
            label3.Text = "Contacto:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(119, 203);
            label4.Name = "label4";
            label4.Size = new Size(99, 28);
            label4.TabIndex = 10;
            label4.Text = "Telefono:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(123, 252);
            label5.Name = "label5";
            label5.Size = new Size(80, 28);
            label5.TabIndex = 11;
            label5.Text = "Correo:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(119, 304);
            label6.Name = "label6";
            label6.Size = new Size(107, 28);
            label6.TabIndex = 12;
            label6.Text = "Dirección:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(270, 210);
            txtTelefono.Mask = "0000-0000";
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(75, 27);
            txtTelefono.TabIndex = 13;
            // 
            // frmProveedorModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(609, 447);
            Controls.Add(txtTelefono);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtDireccion);
            Controls.Add(txtCorreo);
            Controls.Add(txtContacto);
            Controls.Add(txtNombreEmpresa);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmProveedorModal";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmProveedorModal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombreEmpresa;
        private TextBox txtContacto;
        private TextBox txtCorreo;
        private TextBox txtDireccion;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private MaskedTextBox txtTelefono;
    }
}