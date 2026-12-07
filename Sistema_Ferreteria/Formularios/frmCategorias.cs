using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmCategorias : Form
    {
        private readonly IRepository<Categorias> _repoCategorias = new RepositorioGenerico<Categorias>();
        private List<Categorias> _listaCategorias = new();

        public frmCategorias()
        {
            InitializeComponent();

            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.ReadOnly = true;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Load += frmCategorias_Load;
        }

        private async void frmCategorias_Load(object? sender, EventArgs e)
        {
            await CargarCategoriasAsync();
        }

        private async Task CargarCategoriasAsync()
        {
            try
            {
                var datos = await _repoCategorias.ObtenerTodosAsync();
                _listaCategorias = datos.OrderByDescending(c => c.CategoriaId).ToList();
                FiltrarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTabla()
        {
            string filtro = txtBuscar.Text.Trim().ToLower();
            var filtrados = string.IsNullOrEmpty(filtro)
                ? _listaCategorias
                : _listaCategorias.Where(c =>
                    c.Nombre.ToLower().Contains(filtro) ||
                    (c.Descripcion != null && c.Descripcion.ToLower().Contains(filtro))).ToList();

            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = filtrados;

            if (dgvCategorias.Columns["CategoriaId"] != null)
                dgvCategorias.Columns["CategoriaId"].Visible = false;

            dgvCategorias.ClearSelection();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            FiltrarTabla();
        }

        private async void btnNuevo_Click(object sender, EventArgs e)
        {
            await AbrirModalNuevaCategoriaAsync();
        }

        private async void btnNuevo_Click_1(object sender, EventArgs e)
        {
            await AbrirModalNuevaCategoriaAsync();
        }

        private async Task AbrirModalNuevaCategoriaAsync()
        {
            using var modal = new frmCategoriaModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarCategoriasAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            await EditarCategoriaSeleccionadaAsync();
        }

        private async void btnEditar_Click_1(object sender, EventArgs e)
        {
            await EditarCategoriaSeleccionadaAsync();
        }

        private async Task EditarCategoriaSeleccionadaAsync()
        {
            if (dgvCategorias.CurrentRow?.DataBoundItem is not Categorias seleccionada)
            {
                MessageBox.Show("Seleccione una categoría de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var modal = new frmCategoriaModal(seleccionada);
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarCategoriasAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            await EliminarCategoriaSeleccionadaAsync();
        }

        private async void btnEliminar_Click_1(object sender, EventArgs e)
        {
            await EliminarCategoriaSeleccionadaAsync();
        }

        private async Task EliminarCategoriaSeleccionadaAsync()
        {
            if (dgvCategorias.CurrentRow?.DataBoundItem is not Categorias seleccionada)
            {
                MessageBox.Show("Seleccione una categoría de la tabla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar la categoría '{seleccionada.Nombre}'?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    await _repoCategorias.EliminarAsync(seleccionada.CategoriaId);
                    MessageBox.Show("Categoría eliminada correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarCategoriasAsync();
                }
                catch (Exception ex) when (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    MessageBox.Show(
                        $"No se puede eliminar '{seleccionada.Nombre}' porque está asignada a uno o más productos.",
                        "Categoría en Uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al intentar eliminar la categoría:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            FiltrarTabla();
        }
    }
}