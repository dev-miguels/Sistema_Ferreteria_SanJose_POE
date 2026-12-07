namespace Sistema_Ferreteria.Formularios
{
    partial class frmReportes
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
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            cmbProductoFiltro = new ComboBox();
            btnConsultar = new Button();
            btnExportarPdf = new Button();
            dgvReporte = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(46, 85);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(250, 27);
            dtpFechaInicio.TabIndex = 2;
            dtpFechaInicio.ValueChanged += dtpFechaInicio_ValueChanged;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(449, 85);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(250, 27);
            dtpFechaFin.TabIndex = 3;
            dtpFechaFin.ValueChanged += dtpFechaFin_ValueChanged;
            // 
            // cmbProductoFiltro
            // 
            cmbProductoFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductoFiltro.FormattingEnabled = true;
            cmbProductoFiltro.Location = new Point(280, 139);
            cmbProductoFiltro.Name = "cmbProductoFiltro";
            cmbProductoFiltro.Size = new Size(249, 28);
            cmbProductoFiltro.TabIndex = 4;
            cmbProductoFiltro.SelectedIndexChanged += cmbProductoFiltro_SelectedIndexChanged;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.DeepSkyBlue;
            btnConsultar.Location = new Point(180, 222);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(94, 29);
            btnConsultar.TabIndex = 5;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click_1;
            // 
            // btnExportarPdf
            // 
            btnExportarPdf.BackColor = Color.Red;
            btnExportarPdf.ForeColor = SystemColors.ButtonHighlight;
            btnExportarPdf.Location = new Point(467, 222);
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.Size = new Size(94, 29);
            btnExportarPdf.TabIndex = 6;
            btnExportarPdf.Text = "ExportarPdf";
            btnExportarPdf.UseVisualStyleBackColor = false;
            btnExportarPdf.Click += btnExportarPdf_Click_1;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.BackgroundColor = SystemColors.ButtonHighlight;
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(1, 280);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersWidth = 51;
            dgvReporte.Size = new Size(810, 200);
            dgvReporte.TabIndex = 7;
            dgvReporte.CellContentClick += dgvReporte_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(162, 147);
            label1.Name = "label1";
            label1.Size = new Size(112, 20);
            label1.TabIndex = 8;
            label1.Text = "Filtrar producto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(332, 9);
            label2.Name = "label2";
            label2.Size = new Size(196, 28);
            label2.TabIndex = 9;
            label2.Text = "Historial de ventas ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(148, 55);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 10;
            label3.Text = "Fecha inicio";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(551, 55);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 11;
            label4.Text = "Fecha final";
            // 
            // frmReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(812, 483);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvReporte);
            Controls.Add(btnExportarPdf);
            Controls.Add(btnConsultar);
            Controls.Add(cmbProductoFiltro);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmReportes";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmReportes_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private ComboBox cmbProductoFiltro;
        private Button btnConsultar;
        private Button btnExportarPdf;
        private DataGridView dgvReporte;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}