using Sistema_Ferreteria.Utilidades;
using System;
using System.Windows.Forms;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            lblUsuarioActivo.Text = $"Usuario conectado: {SesionActual.NombreCompleto} ({SesionActual.Rol})";
            AplicarPermisosPorRol();
        }

        private void AplicarPermisosPorRol()
        {
            bool esAdmin = SesionActual.EsAdmin;

            // Módulos exclusivos de Admin
            menuEmpleadosToolStripMenuItem.Visible = esAdmin;
            menuEmpleadosToolStripMenuItem.Enabled = esAdmin;

            menuClientesToolStripMenuItem.Visible = esAdmin;
            menuClientesToolStripMenuItem.Enabled = esAdmin;

            menuCategoriasToolStripMenuItem.Visible = esAdmin;
            menuCategoriasToolStripMenuItem.Enabled = esAdmin;

            menuMarcasToolStripMenuItem.Visible = esAdmin;
            menuMarcasToolStripMenuItem.Enabled = esAdmin;

            menuProveedoresToolStripMenuItem.Visible = esAdmin;
            menuProveedoresToolStripMenuItem.Enabled = esAdmin;

            menuReporteVentasToolStripMenuItem.Visible = esAdmin;
            menuReporteVentasToolStripMenuItem.Enabled = esAdmin;


            // Disponibles para ambos roles (Vendedor y Admin)
            menuProductosToolStripMenuItem.Visible = true;
            menuProductosToolStripMenuItem.Enabled = true;

            menuVentasToolStripMenuItem.Visible = true;
            menuVentasToolStripMenuItem.Enabled = true;

            menuCerrarSesionToolStripMenuItem.Visible = true;
            menuCerrarSesionToolStripMenuItem.Enabled = true;

            menuSalirToolStripMenuItem.Visible = true;
            menuSalirToolStripMenuItem.Enabled = true;
        }

        private void menuEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidarAdmin()) return;
            using var frm = new frmEmpleados();
            frm.ShowDialog(this);
        }

        private void menuClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidarAdmin()) return;
            using var frm = new frmClientes();
            frm.ShowDialog(this);
        }

        private void menuProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new frmProductos();
            frm.ShowDialog(this);
        }

        private void menuCategoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirCategorias();
        }

        private void menuCategoriasToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AbrirCategorias();
        }

        private void AbrirCategorias()
        {
            if (!ValidarAdmin()) return;
            using var frm = new frmCategorias();
            frm.ShowDialog(this);
        }

        private void menuMarcasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirMarcas();
        }

        private void menuMarcasToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AbrirMarcas();
        }

        private void AbrirMarcas()
        {
            if (!ValidarAdmin()) return;
            using var frm = new frmMarcas();
            frm.ShowDialog(this);
        }

        private void menuProveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirProveedores();
        }

        private void menuProveedoresToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AbrirProveedores();
        }

        private void AbrirProveedores()
        {
            if (!ValidarAdmin()) return;
            using var frm = new frmProveedores();
            frm.ShowDialog(this);
        }

        private void menuVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new frmVentas();
            frm.ShowDialog(this);
        }

        private void menuReporteVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidarAdmin()) return;
            using var frm = new frmReportes();
            frm.ShowDialog(this);
        }

        private void menuReporteStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ValidarAdmin()) return;
            using var frm = new frmReportes();
            frm.ShowDialog(this);
        }

        private bool ValidarAdmin()
        {
            if (SesionActual.EsAdmin)
                return true;

            MessageBox.Show("No tiene permisos para acceder a este módulo.", "Acceso restringido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void menuCerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SesionActual.CerrarSesion();
            this.Hide();
            var login = new frmLogin();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
        }

        private void menuSalirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblUsuarioActivo_Click(object sender, EventArgs e)
        {

        }
    }
}