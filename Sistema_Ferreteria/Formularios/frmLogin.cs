using System;
using System.Linq;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;
using Sistema_Ferreteria.Utilidades;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmLogin : Form
    {
        private readonly IRepository<Empleados> _repoEmpleados = new RepositorioGenerico<Empleados>();

        public frmLogin()
        {
            InitializeComponent();

            // Asegurar estado inicial oculto y permitir iniciar sesión con Enter
            txtClave.UseSystemPasswordChar = true;
            this.AcceptButton = btnIngresar;
        }

        private async void btnIngresar_Click_1(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clavePlana = txtClave.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clavePlana))
            {
                MessageBox.Show("Por favor, ingrese su usuario y contraseña.",
                    "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            try
            {
                btnIngresar.Enabled = false;

                string claveEncriptada = Encriptador.ConvertirASha256(clavePlana);

                var empleados = await _repoEmpleados.ObtenerTodosAsync();
                var empleadoValido = empleados.FirstOrDefault(emp =>
                    emp.Usuario.Equals(usuario, StringComparison.OrdinalIgnoreCase) &&
                    emp.ClaveHash.Equals(claveEncriptada, StringComparison.OrdinalIgnoreCase));

                if (empleadoValido != null)
                {
                    SesionActual.EmpleadoLogueado = empleadoValido;

                    MessageBox.Show($"¡Bienvenido(a), {SesionActual.NombreCompleto}!",
                        "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    frmPrincipal principal = new frmPrincipal();
                    principal.FormClosed += (s, args) => this.Close();
                    principal.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.",
                        "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtClave.Clear();
                    txtClave.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con la base de datos:\n{ex.Message}",
                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnIngresar.Enabled = true;
            }
        }

        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkMostrarClave_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkMostrarClave.Checked)
            {
                txtClave.UseSystemPasswordChar = false;
                txtClave.PasswordChar = '\0';
            }
            else
            {
                txtClave.UseSystemPasswordChar = true;
            }
        }

        private void txtClave_TextChanged(object sender, EventArgs e) { }
        private void txtUsuario_TextChanged(object sender, EventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}