using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmProveedores : Form
    {
        private readonly IRepository<Proveedores> _repoProveedores = new RepositorioGenerico<Proveedores>();
        private List<Proveedores> _listaProveedores = new();

        public frmProveedores()
        {
            InitializeComponent();

            dgvProveedores.AllowUserToAddRows = false;
            dgvProveedores.ReadOnly = true;
            dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProveedores.MultiSelect = false;
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Load += frmProveedores_Load;
        }

        private async void frmProveedores_Load(object? sender, EventArgs e)
        {
            await CargarProveedoresAsync();
        }

        private async Task CargarProveedoresAsync()
        {
            try
            {
                var datos = await _repoProveedores.ObtenerTodosAsync();
                _listaProveedores = datos.OrderByDescending(p => p.ProveedorId).ToList();
                FiltrarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proveedores:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTabla()
        {
            string filtro = txtBuscar.Text.Trim().ToLower();
            var filtrados = string.IsNullOrEmpty(filtro)
                ? _listaProveedores
                : _listaProveedores.Where(p =>
                    p.NombreEmpresa.ToLower().Contains(filtro) ||
                    (p.Contacto != null && p.Contacto.ToLower().Contains(filtro)) ||
                    (p.Telefono != null && p.Telefono.ToLower().Contains(filtro)) ||
                    (p.Correo != null && p.Correo.ToLower().Contains(filtro)) ||
                    (p.Direccion != null && p.Direccion.ToLower().Contains(filtro))).ToList();

            dgvProveedores.DataSource = null;
            dgvProveedores.DataSource = filtrados;

            if (dgvProveedores.Columns["ProveedorId"] != null)
                dgvProveedores.Columns["ProveedorId"].Visible = false;

            dgvProveedores.ClearSelection();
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
            await AbrirModalNuevoProveedorAsync();
        }

        private async void btnNuevo_Click_1(object sender, EventArgs e)
        {
            await AbrirModalNuevoProveedorAsync();
        }

        private async void btnNuevo_Click_2(object sender, EventArgs e)
        {
            await AbrirModalNuevoProveedorAsync();
        }

        private async Task AbrirModalNuevoProveedorAsync()
        {
            using var modal = new frmProveedorModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarProveedoresAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            await EditarProveedorSeleccionadoAsync();
        }

        private async void btnEditar_Click_1(object sender, EventArgs e)
        {
            await EditarProveedorSeleccionadoAsync();
        }

        private async void btnEditar_Click_2(object sender, EventArgs e)
        {
            await EditarProveedorSeleccionadoAsync();
        }

        private async Task EditarProveedorSeleccionadoAsync()
        {
            if (dgvProveedores.CurrentRow?.DataBoundItem is not Proveedores seleccionado)
            {
                MessageBox.Show("Seleccione un proveedor de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var modal = new frmProveedorModal(seleccionado);
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarProveedoresAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            await EliminarProveedorSeleccionadoAsync();
        }

        private async void btnEliminar_Click_1(object sender, EventArgs e)
        {
            await EliminarProveedorSeleccionadoAsync();
        }

        private async void btnEliminar_Click_2(object sender, EventArgs e)
        {
            await EliminarProveedorSeleccionadoAsync();
        }

        private async Task EliminarProveedorSeleccionadoAsync()
        {
            if (dgvProveedores.CurrentRow?.DataBoundItem is not Proveedores seleccionado)
            {
                MessageBox.Show("Seleccione un proveedor de la tabla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar al proveedor '{seleccionado.NombreEmpresa}'?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    await _repoProveedores.EliminarAsync(seleccionado.ProveedorId);
                    MessageBox.Show("Proveedor eliminado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarProveedoresAsync();
                }
                catch (Exception ex) when (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    MessageBox.Show(
                        $"No se puede eliminar '{seleccionado.NombreEmpresa}' porque está asignado a uno o más productos.",
                        "Proveedor en Uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al intentar eliminar el proveedor:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtBuscar_TextChanged_2(object sender, EventArgs e)
        {
            FiltrarTabla();
        }
    }
}