using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmMarcaModal : Form
    {
        private readonly IRepository<Marcas> _repoMarcas = new RepositorioGenerico<Marcas>();
        private readonly Marcas? _marcaEditar;

        public frmMarcaModal(Marcas? marcaEditar = null)
        {
            InitializeComponent();
            _marcaEditar = marcaEditar;

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SelectNextControl(this.ActiveControl, true, true, true, true);
                }
            };

            this.Load += frmMarcaModal_Load;
        }

        private void frmMarcaModal_Load(object? sender, EventArgs e)
        {
            if (_marcaEditar != null)
            {
                this.Text = "Editar Marca";
                txtNombre.Text = _marcaEditar.Nombre;
                txtDescripcion.Text = _marcaEditar.Descripcion;
            }
            else
            {
                this.Text = "Nueva Marca";
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await GuardarMarcaAsync();
        }

        private async void btnGuardar_Click_1(object sender, EventArgs e)
        {
            await GuardarMarcaAsync();
        }

        private async void btnGuardar_Click_2(object sender, EventArgs e)
        {
            await GuardarMarcaAsync();
        }

        private async Task GuardarMarcaAsync()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre de la marca es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            btnGuardar.Enabled = false;
            try
            {
                if (_marcaEditar == null)
                {
                    var nueva = new Marcas
                    {
                        Nombre = txtNombre.Text.Trim().ToUpper(),
                        Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                            ? null
                            : txtDescripcion.Text.Trim()
                    };
                    await _repoMarcas.InsertarAsync(nueva);
                    MessageBox.Show("Marca registrada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _marcaEditar.Nombre = txtNombre.Text.Trim().ToUpper();
                    _marcaEditar.Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                        ? null
                        : txtDescripcion.Text.Trim();

                    await _repoMarcas.ActualizarAsync(_marcaEditar);
                    MessageBox.Show("Marca actualizada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) when (ex.Message.Contains("UNIQUE") || ex.Message.Contains("duplicate"))
            {
                MessageBox.Show("Ya existe una marca con ese nombre.", "Duplicado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la marca:\n{ex.Message}", "Error",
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