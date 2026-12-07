using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmEmpleados : Form
    {
        private readonly IRepository<Empleados> _repoEmpleados = new RepositorioGenerico<Empleados>();
        private List<Empleados> _listaEmpleados = new();

        public frmEmpleados()
        {
            InitializeComponent();

            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Enganchar eventos directamente
            this.Load += frmEmpleados_Load;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
        }

        private async void frmEmpleados_Load(object? sender, EventArgs e)
        {
            await CargarEmpleadosAsync();
        }

        private async Task CargarEmpleadosAsync()
        {
            try
            {
                var datos = await _repoEmpleados.ObtenerTodosAsync();
                _listaEmpleados = datos.OrderByDescending(emp => emp.EmpleadoId).ToList();
                FiltrarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTabla()
        {
            string filtro = txtBuscar.Text.Trim().ToLower();
            var filtrados = string.IsNullOrEmpty(filtro)
                ? _listaEmpleados
                : _listaEmpleados.Where(emp =>
                    emp.Nombre.ToLower().Contains(filtro) ||
                    emp.Apellido.ToLower().Contains(filtro) ||
                    emp.Usuario.ToLower().Contains(filtro)).ToList();

            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = filtrados;

            if (dgvEmpleados.Columns["EmpleadoId"] != null)
                dgvEmpleados.Columns["EmpleadoId"].Visible = false;
            if (dgvEmpleados.Columns["ClaveHash"] != null)
                dgvEmpleados.Columns["ClaveHash"].Visible = false;
            if (dgvEmpleados.Columns["Rol"] != null)
                dgvEmpleados.Columns["Rol"].Visible = false;

            dgvEmpleados.ClearSelection();
        }

        private void txtBuscar_TextChanged(object? sender, EventArgs e)
        {
            FiltrarTabla();
        }

        private async void btnNuevo_Click(object sender, EventArgs e)
        {
            using var modal = new frmEmpleadoModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarEmpleadosAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow?.DataBoundItem is not Empleados seleccionado)
            {
                MessageBox.Show("Seleccione un empleado para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var modal = new frmEmpleadoModal(seleccionado);
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarEmpleadosAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow?.DataBoundItem is not Empleados seleccionado)
            {
                MessageBox.Show("Seleccione un empleado para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"¿Eliminar al empleado {seleccionado.Nombre} {seleccionado.Apellido}?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await _repoEmpleados.EliminarAsync(seleccionado.EmpleadoId);
                    await CargarEmpleadosAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se puede eliminar (tiene ventas asociadas): " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void frmEmpleados_Load_1(object sender, EventArgs e)
        {

        }
    }
}