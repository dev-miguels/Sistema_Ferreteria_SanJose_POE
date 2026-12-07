namespace Sistema_Ferreteria.Formularios
{
    partial class frmClienteModal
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
            txtDui = new MaskedTextBox();
            txtTelefono = new MaskedTextBox();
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
            label7 = new Label();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(159, 92);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(237, 27);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(159, 129);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(237, 27);
            txtApellido.TabIndex = 1;
            txtApellido.TextChanged += txtApellido_TextChanged;
            // 
            // txtDui
            // 
            txtDui.Location = new Point(159, 165);
            txtDui.Mask = "00000000-0";
            txtDui.Name = "txtDui";
            txtDui.Size = new Size(83, 27);
            txtDui.TabIndex = 2;
            txtDui.TextChanged += txtDui_TextChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(159, 207);
            txtTelefono.Mask = "0000-0000";
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(83, 27);
            txtTelefono.TabIndex = 3;
            txtTelefono.TextChanged += txtTelefono_TextChanged;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(159, 245);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(237, 27);
            txtCorreo.TabIndex = 4;
            txtCorreo.TextChanged += txtCorreo_TextChanged;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(159, 281);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(237, 27);
            txtDireccion.TabIndex = 5;
            txtDireccion.TextChanged += txtDireccion_TextChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.DeepSkyBlue;
            btnGuardar.Location = new Point(93, 365);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.ForeColor = SystemColors.ButtonHighlight;
            btnCancelar.Location = new Point(263, 365);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(214, 40);
            label1.Name = "label1";
            label1.Size = new Size(87, 28);
            label1.TabIndex = 8;
            label1.Text = "Clientes";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(47, 88);
            label2.Name = "label2";
            label2.Size = new Size(89, 28);
            label2.TabIndex = 9;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(49, 125);
            label3.Name = "label3";
            label3.Size = new Size(91, 28);
            label3.TabIndex = 10;
            label3.Text = "Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(49, 161);
            label4.Name = "label4";
            label4.Size = new Size(45, 28);
            label4.TabIndex = 11;
            label4.Text = "Dui";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(46, 203);
            label5.Name = "label5";
            label5.Size = new Size(94, 28);
            label5.TabIndex = 12;
            label5.Text = "Telefono";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(49, 241);
            label6.Name = "label6";
            label6.Size = new Size(75, 28);
            label6.TabIndex = 13;
            label6.Text = "Correo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(49, 277);
            label7.Name = "label7";
            label7.Size = new Size(102, 28);
            label7.TabIndex = 14;
            label7.Text = "Dirección";
            // 
            // frmClienteModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(464, 453);
            Controls.Add(label7);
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
            Controls.Add(txtTelefono);
            Controls.Add(txtDui);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmClienteModal";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmClienteModal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtApellido;
        private MaskedTextBox txtDui;
        private MaskedTextBox txtTelefono;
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
        private Label label7;
    }
}