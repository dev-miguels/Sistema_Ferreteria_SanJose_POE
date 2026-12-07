using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmClientes : Form
    {
        private readonly IRepository<Clientes> _repoClientes = new RepositorioGenerico<Clientes>();
        private List<Clientes> _listaClientes = new();

        public frmClientes()
        {
            InitializeComponent();

            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Conectar evento Load directamente
            this.Load += frmClientes_Load;
        }

        private async void frmClientes_Load(object? sender, EventArgs e)
        {
            await CargarClientesAsync();
        }

        private async Task CargarClientesAsync()
        {
            try
            {
                var datos = await _repoClientes.ObtenerTodosAsync();
                _listaClientes = datos.OrderByDescending(c => c.ClienteId).ToList();
                FiltrarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTabla()
        {
            string filtro = txtBuscar.Text.Trim().ToLower();
            var filtrados = string.IsNullOrEmpty(filtro)
                ? _listaClientes
                : _listaClientes.Where(c =>
                    c.Nombre.ToLower().Contains(filtro) ||
                    c.Apellido.ToLower().Contains(filtro) ||
                    (c.Dui != null && c.Dui.Contains(filtro))).ToList();

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = filtrados;

            if (dgvClientes.Columns["ClienteId"] != null)
                dgvClientes.Columns["ClienteId"].Visible = false;

            dgvClientes.ClearSelection();
        }

        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            FiltrarTabla();
        }

        private async void btnNuevo_Click_1(object sender, EventArgs e)
        {
            using var modal = new frmClienteModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarClientesAsync();
        }

        private async void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow?.DataBoundItem is not Clientes seleccionado)
            {
                MessageBox.Show("Seleccione un cliente para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var modal = new frmClienteModal(seleccionado);
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarClientesAsync();
        }

        private async void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow?.DataBoundItem is not Clientes seleccionado)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"¿Eliminar al cliente {seleccionado.Nombre} {seleccionado.Apellido}?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await _repoClientes.EliminarAsync(seleccionado.ClienteId);
                    await CargarClientesAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se puede eliminar (tiene ventas asociadas): " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}