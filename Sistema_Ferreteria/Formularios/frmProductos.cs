using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmProductos : Form
    {
        private readonly IRepository<Productos> _repoProductos = new RepositorioGenerico<Productos>();
        private readonly IRepository<Categorias> _repoCategorias = new RepositorioGenerico<Categorias>();
        private readonly IRepository<Marcas> _repoMarcas = new RepositorioGenerico<Marcas>();
        private readonly IRepository<Proveedores> _repoProveedores = new RepositorioGenerico<Proveedores>();

        private List<ProductoFila> _listaProductos = new();
        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        public frmProductos()
        {
            InitializeComponent();

            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Load += frmProductos_Load;
            dgvProductos.DataBindingComplete += dgvProductos_DataBindingComplete;
        }

        private async void frmProductos_Load(object? sender, EventArgs e)
        {
            await CargarProductosAsync();
        }

        private async Task CargarProductosAsync()
        {
            try
            {
                var productos = await _repoProductos.ObtenerTodosAsync();
                var categorias = (await _repoCategorias.ObtenerTodosAsync())
                    .ToDictionary(c => c.CategoriaId, c => c.Nombre);
                var marcas = (await _repoMarcas.ObtenerTodosAsync())
                    .ToDictionary(m => m.MarcaId, m => m.Nombre);
                var proveedores = (await _repoProveedores.ObtenerTodosAsync())
                    .ToDictionary(p => p.ProveedorId, p => p.NombreEmpresa);

                _listaProductos = productos
                    .OrderByDescending(p => p.ProductoId)
                    .Select(p => new ProductoFila
                    {
                        Producto = p,
                        ProductoId = p.ProductoId,
                        Nombre = p.Nombre,
                        Descripcion = p.Descripcion,
                        Categoria = p.CategoriaId.HasValue && categorias.TryGetValue(p.CategoriaId.Value, out var catNombre)
                            ? catNombre
                            : "Sin categoría",
                        Marca = p.MarcaId.HasValue && marcas.TryGetValue(p.MarcaId.Value, out var marNombre)
                            ? marNombre
                            : "Sin marca",
                        Proveedor = p.ProveedorId.HasValue && proveedores.TryGetValue(p.ProveedorId.Value, out var provNombre)
                            ? provNombre
                            : "Sin proveedor",
                        Precio = p.Precio,
                        Stock = p.Stock
                    })
                    .ToList();

                FiltrarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarTabla()
        {
            string filtro = txtBuscar.Text.Trim().ToLower();
            var filtrados = string.IsNullOrEmpty(filtro)
                ? _listaProductos
                : _listaProductos.Where(p =>
                    p.Nombre.ToLower().Contains(filtro) ||
                    (p.Descripcion != null && p.Descripcion.ToLower().Contains(filtro)) ||
                    p.Categoria.ToLower().Contains(filtro) ||
                    p.Marca.ToLower().Contains(filtro) ||
                    p.Proveedor.ToLower().Contains(filtro)).ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = filtrados;

            if (dgvProductos.Columns["Producto"] != null)
                dgvProductos.Columns["Producto"].Visible = false;

            if (dgvProductos.Columns["ProductoId"] != null)
            {
                dgvProductos.Columns["ProductoId"].Visible = true;
                dgvProductos.Columns["ProductoId"].HeaderText = "ID";
            }

            if (dgvProductos.Columns["Precio"] != null)
                dgvProductos.Columns["Precio"].DefaultCellStyle.Format = "$#,##0.00";

            AplicarSemaforoStock();
            dgvProductos.ClearSelection();
        }

        private void dgvProductos_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvProductos.Columns["Producto"] != null)
                dgvProductos.Columns["Producto"].Visible = false;

            AplicarSemaforoStock();
        }

        private void AplicarSemaforoStock()
        {
            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                if (fila.DataBoundItem is ProductoFila prod)
                {
                    if (prod.Stock <= 5)
                    {
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 202, 202);
                        fila.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                        fila.DefaultCellStyle.Font = new Font(dgvProductos.Font, FontStyle.Bold);
                    }
                    else if (prod.Stock <= 10)
                    {
                        fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
                        fila.DefaultCellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                        fila.DefaultCellStyle.Font = new Font(dgvProductos.Font, FontStyle.Bold);
                    }
                    else
                    {
                        fila.DefaultCellStyle.BackColor = Color.White;
                        fila.DefaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
                        fila.DefaultCellStyle.Font = new Font(dgvProductos.Font, FontStyle.Regular);
                    }
                }
            }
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
            await AbrirModalNuevoAsync();
        }

        private async void btnNuevo_Click_1(object sender, EventArgs e)
        {
            await AbrirModalNuevoAsync();
        }

        private async Task AbrirModalNuevoAsync()
        {
            using var modal = new frmProductoModal();
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarProductosAsync();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            await AbrirModalEditarAsync();
        }

        private async void btnEditar_Click_1(object sender, EventArgs e)
        {
            await AbrirModalEditarAsync();
        }

        private async Task AbrirModalEditarAsync()
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is not ProductoFila filaSeleccionada)
            {
                MessageBox.Show("Seleccione un producto de la tabla para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var modal = new frmProductoModal(filaSeleccionada.Producto);
            if (modal.ShowDialog(this) == DialogResult.OK)
                await CargarProductosAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            await EliminarProductoSeleccionadoAsync();
        }

        private async void btnEliminar_Click_1(object sender, EventArgs e)
        {
            await EliminarProductoSeleccionadoAsync();
        }

        private async Task EliminarProductoSeleccionadoAsync()
        {
            if (dgvProductos.CurrentRow?.DataBoundItem is not ProductoFila filaSeleccionada)
            {
                MessageBox.Show("Seleccione un producto de la tabla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var seleccionado = filaSeleccionada.Producto;

            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar el producto '{seleccionado.Nombre}'?",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    await _repoProductos.EliminarAsync(seleccionado.ProductoId);
                    MessageBox.Show("Producto eliminado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarProductosAsync();
                }
                catch (Exception ex) when (ex.Message.Contains("REFERENCE constraint") || ex.Message.Contains("FK_"))
                {
                    MessageBox.Show(
                        $"No se puede eliminar '{seleccionado.Nombre}' porque ya está registrado en una o más ventas.\n\nSi ya no desea venderlo, puede editarlo y dejar su stock en 0.",
                        "Producto en Uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error al intentar eliminar el producto:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private sealed class ProductoFila
        {
            public Productos Producto { get; set; } = null!;
            public int ProductoId { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public string Categoria { get; set; } = string.Empty;
            public string Marca { get; set; } = string.Empty;
            public string Proveedor { get; set; } = string.Empty;
            public decimal Precio { get; set; }
            public int Stock { get; set; }
        }
    }
}