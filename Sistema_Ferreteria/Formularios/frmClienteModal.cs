using System;
using System.Linq;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmClienteModal : Form
    {
        private readonly IRepository<Clientes> _repoClientes = new RepositorioGenerico<Clientes>();
        private readonly Clientes? _clienteEditar;

        public frmClienteModal(Clientes? clienteEditar = null)
        {
            InitializeComponent();
            _clienteEditar = clienteEditar;

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SelectNextControl(this.ActiveControl, true, true, true, true);
                }
            };

            txtNombre.KeyPress += txtSoloLetras_KeyPress;
            txtApellido.KeyPress += txtSoloLetras_KeyPress;
        }

        private void frmClienteModal_Load(object? sender, EventArgs e)
        {
            if (_clienteEditar != null)
            {
                this.Text = "Editar Cliente";
                txtNombre.Text = _clienteEditar.Nombre;
                txtApellido.Text = _clienteEditar.Apellido;
                txtDui.Text = _clienteEditar.Dui ?? string.Empty;
                txtTelefono.Text = _clienteEditar.Telefono ?? string.Empty;
                txtCorreo.Text = _clienteEditar.Correo;
                txtDireccion.Text = _clienteEditar.Direccion;
            }
            else
            {
                this.Text = "Nuevo Cliente";
            }
        }

        private static bool TryObtenerValorMascara(MaskedTextBox campo, string nombreCampo, out string? valorFormateado)
        {
            valorFormateado = null;

            string soloDigitos = new string(campo.Text.Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(soloDigitos))
            {
                return true;
            }

            if (!campo.MaskFull)
            {
                MessageBox.Show($"Complete el formato de {nombreCampo} antes de guardar.",
                    "Formato incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                campo.Focus();
                return false;
            }

            valorFormateado = campo.Text.Trim();
            return true;
        }

        private async void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Nombre y apellido son obligatorios.", "Campos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryObtenerValorMascara(txtDui, "DUI (12345678-9)", out string? duiFormateado))
                return;

            if (!TryObtenerValorMascara(txtTelefono, "Teléfono (1234-5678)", out string? telefonoFormateado))
                return;

            btnGuardar.Enabled = false;
            try
            {
                if (_clienteEditar == null)
                {
                    var nuevo = new Clientes
                    {
                        Nombre = txtNombre.Text.Trim().ToUpper(),
                        Apellido = txtApellido.Text.Trim().ToUpper(),
                        Dui = duiFormateado,
                        Telefono = telefonoFormateado,
                        Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                        Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim()
                    };
                    await _repoClientes.InsertarAsync(nuevo);
                    MessageBox.Show("Cliente registrado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _clienteEditar.Nombre = txtNombre.Text.Trim().ToUpper();
                    _clienteEditar.Apellido = txtApellido.Text.Trim().ToUpper();
                    _clienteEditar.Dui = duiFormateado;
                    _clienteEditar.Telefono = telefonoFormateado;
                    _clienteEditar.Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim();
                    _clienteEditar.Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();

                    await _repoClientes.ActualizarAsync(_clienteEditar);
                    MessageBox.Show("Cliente actualizado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cliente: " + ex.Message, "Error",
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

        private void txtSoloLetras_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten letras.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e) { }
        private void txtApellido_TextChanged(object sender, EventArgs e) { }
        private void txtDui_TextChanged(object sender, EventArgs e) { }
        private void txtTelefono_TextChanged(object sender, EventArgs e) { }
        private void txtCorreo_TextChanged(object sender, EventArgs e) { }
        private void txtDireccion_TextChanged(object sender, EventArgs e) { }
    }
}