using System;
using System.Linq;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;
using Sistema_Ferreteria.Utilidades;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmEmpleadoModal : Form
    {
        private readonly IRepository<Empleados> _repoEmpleados = new RepositorioGenerico<Empleados>();
        private readonly Empleados? _empleadoEditar;

        public frmEmpleadoModal(Empleados? empleadoEditar = null)
        {
            InitializeComponent();
            _empleadoEditar = empleadoEditar;

            ConfigurarComboCargo();

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SelectNextControl(this.ActiveControl, true, true, true, true);
                }
            };

            txtNombre.KeyPress += ValidarSoloLetras_KeyPress;
            txtApellido.KeyPress += ValidarSoloLetras_KeyPress;
        }

        private void ConfigurarComboCargo()
        {
            cmbCargo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCargo.Items.Clear();
            cmbCargo.Items.Add("Administrador");
            cmbCargo.Items.Add("Vendedor");
        }

        private void frmEmpleadoModal_Load(object? sender, EventArgs e)
        {
            if (_empleadoEditar != null)
            {
                this.Text = "Editar Empleado (Deje clave vacía para conservar la actual)";
                txtNombre.Text = _empleadoEditar.Nombre;
                txtApellido.Text = _empleadoEditar.Apellido;

                if (!string.IsNullOrWhiteSpace(_empleadoEditar.Cargo) &&
                    cmbCargo.Items.Contains(_empleadoEditar.Cargo))
                {
                    cmbCargo.SelectedItem = _empleadoEditar.Cargo;
                }
                else
                {
                    cmbCargo.SelectedIndex = 1; // "Vendedor" por defecto
                }

                txtTelefono.Text = _empleadoEditar.Telefono ?? string.Empty;
                txtCorreo.Text = _empleadoEditar.Correo;
                txtUsuario.Text = _empleadoEditar.Usuario;
            }
            else
            {
                this.Text = "Nuevo Empleado";
                cmbCargo.SelectedIndex = 1; // "Vendedor" por defecto al crear
            }
        }

        private static bool TryObtenerTelefonoFormateado(MaskedTextBox campo, out string? telefonoFormateado)
        {
            telefonoFormateado = null;

            string soloDigitos = new string(campo.Text.Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(soloDigitos))
            {
                return true;
            }

            if (!campo.MaskFull)
            {
                MessageBox.Show("Complete el formato de Teléfono (1234-5678) antes de guardar.",
                    "Formato incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                campo.Focus();
                return false;
            }

            telefonoFormateado = campo.Text.Trim();
            return true;
        }

        private async void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Nombre, apellido y usuario son obligatorios.", "Campos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCargo.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un cargo (Administrador o Vendedor).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCargo.Focus();
                return;
            }

            if (_empleadoEditar == null && string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Debe asignar una contraseña para el nuevo empleado.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtClave.Focus();
                return;
            }

            if (!TryObtenerTelefonoFormateado(txtTelefono, out string? telefonoFormateado))
                return;

            string cargoSeleccionado = cmbCargo.SelectedItem.ToString()!;
            string rolAsignado = cargoSeleccionado == "Administrador" ? "Admin" : "Vendedor";

            btnGuardar.Enabled = false;
            try
            {
                if (_empleadoEditar == null)
                {
                    var nuevo = new Empleados
                    {
                        Nombre = txtNombre.Text.Trim().ToUpper(),
                        Apellido = txtApellido.Text.Trim().ToUpper(),
                        Cargo = cargoSeleccionado,
                        Rol = rolAsignado,
                        Telefono = telefonoFormateado,
                        Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                        Usuario = txtUsuario.Text.Trim(),
                        ClaveHash = Encriptador.ConvertirASha256(txtClave.Text.Trim())
                    };
                    await _repoEmpleados.InsertarAsync(nuevo);
                    MessageBox.Show("Empleado registrado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _empleadoEditar.Nombre = txtNombre.Text.Trim().ToUpper();
                    _empleadoEditar.Apellido = txtApellido.Text.Trim().ToUpper();
                    _empleadoEditar.Cargo = cargoSeleccionado;
                    _empleadoEditar.Rol = rolAsignado;
                    _empleadoEditar.Telefono = telefonoFormateado;
                    _empleadoEditar.Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim();
                    _empleadoEditar.Usuario = txtUsuario.Text.Trim();

                    if (!string.IsNullOrWhiteSpace(txtClave.Text))
                        _empleadoEditar.ClaveHash = Encriptador.ConvertirASha256(txtClave.Text.Trim());

                    await _repoEmpleados.ActualizarAsync(_empleadoEditar);
                    MessageBox.Show("Empleado actualizado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar empleado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ValidarSoloLetras_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten letras.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Métodos vacíos mantenidos para no romper referencias del diseñador si existen
        private void txtNombre_TextChanged(object sender, EventArgs e) { }
        private void txtApellido_TextChanged(object sender, EventArgs e) { }
        private void txtCargo_TextChanged(object sender, EventArgs e) { }
        private void cmbCargo_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtTelefono_TextChanged(object sender, EventArgs e) { }
        private void txtCorreo_TextChanged(object sender, EventArgs e) { }
        private void txtUsuario_TextChanged(object sender, EventArgs e) { }
        private void txtClave_TextChanged(object sender, EventArgs e) { }

        private void cmbCargo_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}