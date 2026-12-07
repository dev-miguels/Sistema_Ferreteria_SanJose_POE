using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmCategoriaModal : Form
    {
        private readonly IRepository<Categorias> _repoCategorias = new RepositorioGenerico<Categorias>();
        private readonly Categorias? _categoriaEditar;

        public frmCategoriaModal(Categorias? categoriaEditar = null)
        {
            InitializeComponent();
            _categoriaEditar = categoriaEditar;

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SelectNextControl(this.ActiveControl, true, true, true, true);
                }
            };

            this.Load += frmCategoriaModal_Load;
        }

        private void frmCategoriaModal_Load(object? sender, EventArgs e)
        {
            if (_categoriaEditar != null)
            {
                this.Text = "Editar Categoría";
                txtNombre.Text = _categoriaEditar.Nombre;
                txtDescripcion.Text = _categoriaEditar.Descripcion;
            }
            else
            {
                this.Text = "Nueva Categoría";
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await GuardarCategoriaAsync();
        }

        private async void btnGuardar_Click_1(object sender, EventArgs e)
        {
            await GuardarCategoriaAsync();
        }

        private async Task GuardarCategoriaAsync()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre de la categoría es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            btnGuardar.Enabled = false;
            try
            {
                if (_categoriaEditar == null)
                {
                    var nueva = new Categorias
                    {
                        Nombre = txtNombre.Text.Trim().ToUpper(),
                        Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                            ? null
                            : txtDescripcion.Text.Trim()
                    };
                    await _repoCategorias.InsertarAsync(nueva);
                    MessageBox.Show("Categoría registrada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _categoriaEditar.Nombre = txtNombre.Text.Trim().ToUpper();
                    _categoriaEditar.Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                        ? null
                        : txtDescripcion.Text.Trim();

                    await _repoCategorias.ActualizarAsync(_categoriaEditar);
                    MessageBox.Show("Categoría actualizada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) when (ex.Message.Contains("UNIQUE") || ex.Message.Contains("duplicate"))
            {
                MessageBox.Show("Ya existe una categoría con ese nombre.", "Duplicado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la categoría:\n{ex.Message}", "Error",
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
    }
}