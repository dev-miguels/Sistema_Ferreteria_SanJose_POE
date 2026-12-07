using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmMarcas : Form
    {
        private readonly IRepository<Marcas> _repoMarcas = new RepositorioGenerico<Marcas>();
        private List<Marcas> _listaMarcas = new();

        public frmMarcas()
        {
            InitializeComponent();

            dgvMarcas.AllowUserToAddRows = false;
            dgvMarcas.ReadOnly = true;
            dgvMarcas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMarcas.MultiSelect = false;
            dgvMarcas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Load += frmMarcas_Load;
        }

        private async void frmMarcas_Load(object? sender, EventArgs e)
        {
            await CargarMarcasAsync();
        }

        private async Task CargarMarcasAsync()
        {
            try
            {
                var datos = await _repoMarcas.ObtenerTodosAsync();
                _listaMarcas = datos.OrderByDescending(m => m.MarcaId).ToList();
                FiltrarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar marcas:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTabla()
        {
            string filtro = txtBuscar.Text.Trim().ToLower();
            var filtradas = string.IsNullOrEmpty(filtro)
                ? _listaMarcas
                : _listaMarcas.Where(m =>
                    m.Nombre.ToLower().Contains(filtro) ||
                    (m.Descripcion != null && m.Descripcion.ToLower().Contains(filtro))).ToList();

            dgvMarcas.DataSource = null;
            dgvMarcas.DataSource = filtradas;

            if (dgvMarcas.Columns["MarcaId"] != null)
                dgvMarcas.Columns["MarcaId"].Visible = false;

            dgvMarcas.ClearSelection();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            FiltrarTabla();
        }

        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            FiltrarTabla();
        }

        private async void btnNuevo_Click(object sender, EventArgs e)
        {
            using var modal = new frmMarcaModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarMarcasAsync();
        }

        private async void btnNuevo_Click_1(object sender, EventArgs e)
        {
            using var modal = new frmMarcaModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarMarcasAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            await EditarMarcaSeleccionadaAsync();
        }

        private async void btnEditar_Click_1(object sender, EventArgs e)
        {
            await EditarMarcaSeleccionadaAsync();
        }

        private async Task EditarMarcaSeleccionadaAsync()
        {
            if (dgvMarcas.CurrentRow?.DataBoundItem is not Marcas seleccionada)
            {
                MessageBox.Show("Seleccione una marca de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var modal = new frmMarcaModal(seleccionada);
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarMarcasAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            await EliminarMarcaSeleccionadaAsync();
        }

        private async void btnEliminar_Click_1(object sender, EventArgs e)
        {
            await EliminarMarcaSeleccionadaAsync();
        }

        private async Task EliminarMarcaSeleccionadaAsync()
        {
            if (dgvMarcas.CurrentRow?.DataBoundItem is not Marcas seleccionada)
            {
                MessageBox.Show("Seleccione una marca de la tabla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar la marca '{seleccionada.Nombre}'?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    await _repoMarcas.EliminarAsync(seleccionada.MarcaId);
                    MessageBox.Show("Marca eliminada correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarMarcasAsync();
                }
                catch (Exception ex) when (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    MessageBox.Show(
                        $"No se puede eliminar '{seleccionada.Nombre}' porque está asignada a uno o más productos.",
                        "Marca en Uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al intentar eliminar la marca:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnNuevo_Click_2(object sender, EventArgs e)
        {
            using var modal = new frmMarcaModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarMarcasAsync();
        }

        private async void btnEditar_Click_2(object sender, EventArgs e)
        {
            await EditarMarcaSeleccionadaAsync();
        }

        private async void btnEliminar_Click_2(object sender, EventArgs e)
        {
            await EliminarMarcaSeleccionadaAsync();
        }

        private void txtBuscar_TextChanged_2(object sender, EventArgs e)
        {
            FiltrarTabla();
        }
    }
}