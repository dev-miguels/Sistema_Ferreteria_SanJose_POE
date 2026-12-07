namespace Sistema_Ferreteria.Formularios
{
    partial class frmLogin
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
            txtClave = new TextBox();
            chkMostrarClave = new CheckBox();
            txtUsuario = new TextBox();
            btnIngresar = new Button();
            label2 = new Label();
            btnSalir = new Button();
            label3 = new Label();
            panel1 = new Panel();
            label6 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtClave
            // 
            txtClave.Location = new Point(141, 293);
            txtClave.Name = "txtClave";
            txtClave.PasswordChar = '*';
            txtClave.Size = new Size(206, 27);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            txtClave.TextChanged += txtClave_TextChanged;
            // 
            // chkMostrarClave
            // 
            chkMostrarClave.AutoSize = true;
            chkMostrarClave.ForeColor = SystemColors.ButtonHighlight;
            chkMostrarClave.Location = new Point(353, 296);
            chkMostrarClave.Name = "chkMostrarClave";
            chkMostrarClave.Size = new Size(86, 24);
            chkMostrarClave.TabIndex = 2;
            chkMostrarClave.Text = " Mostrar";
            chkMostrarClave.UseVisualStyleBackColor = true;
            chkMostrarClave.CheckedChanged += chkMostrarClave_CheckedChanged_1;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(141, 226);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(206, 27);
            txtUsuario.TabIndex = 0;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.DeepSkyBlue;
            btnIngresar.FlatAppearance.BorderColor = Color.Black;
            btnIngresar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIngresar.Location = new Point(58, 388);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(137, 29);
            btnIngresar.TabIndex = 3;
            btnIngresar.Text = "Iniciar Sesión";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(42, 233);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 6;
            label2.Text = "Usuario: ";
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.ForeColor = SystemColors.ButtonHighlight;
            btnSalir.Location = new Point(345, 388);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(42, 299);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 7;
            label3.Text = "Contraseña: ";
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnSalir);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnIngresar);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(chkMostrarClave);
            panel1.Controls.Add(txtClave);
            panel1.Location = new Point(443, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(487, 569);
            panel1.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(130, 530);
            label6.Name = "label6";
            label6.Size = new Size(223, 20);
            label6.TabIndex = 10;
            label6.Text = "Todos los derechos reservados";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(130, 75);
            label1.Name = "label1";
            label1.Size = new Size(217, 37);
            label1.TabIndex = 9;
            label1.Text = "Inicio de Sesion";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Orange;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(443, 569);
            panel2.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(130, 436);
            label5.Name = "label5";
            label5.Size = new Size(162, 20);
            label5.TabIndex = 2;
            label5.Text = "(Sistema de inventario)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(100, 77);
            label4.Name = "label4";
            label4.Size = new Size(225, 28);
            label4.TabIndex = 1;
            label4.Text = "FERRETERIA SAN JOSÉ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo_ferre_trans;
            pictureBox1.Location = new Point(69, 182);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(285, 244);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DeepSkyBlue;
            ClientSize = new Size(932, 573);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLogin";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ferretería - San José - Login";
            Load += frmLogin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtClave;
        private CheckBox chkMostrarClave;
        private TextBox txtUsuario;
        private Button btnIngresar;
        private Label label2;
        private Button btnSalir;
        private Label label3;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label4;
        private PictureBox pictureBox1;
        private Label label5;
        private Label label6;
    }
}