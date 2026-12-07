using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmProveedorModal : Form
    {
        private readonly IRepository<Proveedores> _repoProveedores = new RepositorioGenerico<Proveedores>();
        private readonly Proveedores? _proveedorEditar;

        public frmProveedorModal(Proveedores? proveedorEditar = null)
        {
            InitializeComponent();
            _proveedorEditar = proveedorEditar;

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SelectNextControl(this.ActiveControl, true, true, true, true);
                }
            };

            this.Load += frmProveedorModal_Load;
        }

        private void frmProveedorModal_Load(object? sender, EventArgs e)
        {
            if (_proveedorEditar != null)
            {
                this.Text = "Editar Proveedor";
                txtNombreEmpresa.Text = _proveedorEditar.NombreEmpresa;
                txtContacto.Text = _proveedorEditar.Contacto;
                txtTelefono.Text = _proveedorEditar.Telefono;
                txtCorreo.Text = _proveedorEditar.Correo;
                txtDireccion.Text = _proveedorEditar.Direccion;
            }
            else
            {
                this.Text = "Nuevo Proveedor";
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await GuardarProveedorAsync();
        }

        private async void btnGuardar_Click_1(object sender, EventArgs e)
        {
            await GuardarProveedorAsync();
        }

        private async void btnGuardar_Click_2(object sender, EventArgs e)
        {
            await GuardarProveedorAsync();
        }

        private async Task GuardarProveedorAsync()
        {
            if (string.IsNullOrWhiteSpace(txtNombreEmpresa.Text))
            {
                MessageBox.Show("El nombre de la empresa es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreEmpresa.Focus();
                return;
            }

            btnGuardar.Enabled = false;
            try
            {
                if (_proveedorEditar == null)
                {
                    var nuevo = new Proveedores
                    {
                        NombreEmpresa = txtNombreEmpresa.Text.Trim().ToUpper(),
                        Contacto = string.IsNullOrWhiteSpace(txtContacto.Text) ? null : txtContacto.Text.Trim(),
                        Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                        Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                        Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim()
                    };
                    await _repoProveedores.InsertarAsync(nuevo);
                    MessageBox.Show("Proveedor registrado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _proveedorEditar.NombreEmpresa = txtNombreEmpresa.Text.Trim().ToUpper();
                    _proveedorEditar.Contacto = string.IsNullOrWhiteSpace(txtContacto.Text) ? null : txtContacto.Text.Trim();
                    _proveedorEditar.Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();
                    _proveedorEditar.Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim();
                    _proveedorEditar.Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim();

                    await _repoProveedores.ActualizarAsync(_proveedorEditar);
                    MessageBox.Show("Proveedor actualizado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el proveedor:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnCancelar_Click_2(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}