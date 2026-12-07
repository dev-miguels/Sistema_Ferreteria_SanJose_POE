namespace Sistema_Ferreteria.Formularios
{
    partial class frmEmpleadoModal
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
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtTelefono = new MaskedTextBox();
            txtCorreo = new TextBox();
            txtUsuario = new TextBox();
            txtClave = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cmbCargo = new ComboBox();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(149, 110);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(257, 27);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(149, 148);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(257, 27);
            txtApellido.TabIndex = 1;
            txtApellido.TextChanged += txtApellido_TextChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(149, 186);
            txtTelefono.Mask = "0000-0000";
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(81, 27);
            txtTelefono.TabIndex = 3;
            txtTelefono.TextChanged += txtTelefono_TextChanged;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(150, 264);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(256, 27);
            txtCorreo.TabIndex = 4;
            txtCorreo.TextChanged += txtCorreo_TextChanged;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(149, 303);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(257, 27);
            txtUsuario.TabIndex = 5;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(149, 342);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(257, 27);
            txtClave.TabIndex = 6;
            txtClave.UseSystemPasswordChar = true;
            txtClave.TextChanged += txtClave_TextChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.SpringGreen;
            btnGuardar.Location = new Point(109, 399);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.ForeColor = SystemColors.ButtonHighlight;
            btnCancelar.Location = new Point(277, 399);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(109, 36);
            label1.Name = "label1";
            label1.Size = new Size(223, 28);
            label1.TabIndex = 9;
            label1.Text = "Formulario Empleados";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(26, 110);
            label2.Name = "label2";
            label2.Size = new Size(89, 28);
            label2.TabIndex = 10;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(26, 148);
            label3.Name = "label3";
            label3.Size = new Size(91, 28);
            label3.TabIndex = 11;
            label3.Text = "Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(26, 224);
            label4.Name = "label4";
            label4.Size = new Size(67, 28);
            label4.TabIndex = 12;
            label4.Text = "Cargo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(26, 186);
            label5.Name = "label5";
            label5.Size = new Size(94, 28);
            label5.TabIndex = 13;
            label5.Text = "Telefono";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(25, 264);
            label6.Name = "label6";
            label6.Size = new Size(75, 28);
            label6.TabIndex = 14;
            label6.Text = "Correo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(31, 303);
            label7.Name = "label7";
            label7.Size = new Size(84, 28);
            label7.TabIndex = 15;
            label7.Text = "Usuario";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(34, 342);
            label8.Name = "label8";
            label8.Size = new Size(63, 28);
            label8.TabIndex = 16;
            label8.Text = "Clave";
            // 
            // cmbCargo
            // 
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Location = new Point(149, 227);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(257, 28);
            cmbCargo.TabIndex = 17;
            cmbCargo.SelectedIndexChanged += cmbCargo_SelectedIndexChanged_1;
            // 
            // frmEmpleadoModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(479, 468);
            Controls.Add(cmbCargo);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtClave);
            Controls.Add(txtUsuario);
            Controls.Add(txtCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmEmpleadoModal";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmEmpleadoModal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtApellido;
        private MaskedTextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cmbCargo;
    }
}