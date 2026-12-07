using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmProductoModal : Form
    {
        private readonly IRepository<Productos> _repoProductos = new RepositorioGenerico<Productos>();
        private readonly IRepository<Categorias> _repoCategorias = new RepositorioGenerico<Categorias>();
        private readonly IRepository<Marcas> _repoMarcas = new RepositorioGenerico<Marcas>();
        private readonly IRepository<Proveedores> _repoProveedores = new RepositorioGenerico<Proveedores>();
        private readonly Productos? _productoEditar;

        private void txtNombre_TextChanged(object sender, EventArgs e) { }
        private void txtDescripcion_TextChanged(object sender, EventArgs e) { }
        private void numPrecio_ValueChanged(object sender, EventArgs e) { }
        private void numStock_ValueChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        public frmProductoModal(Productos? productoEditar = null)
        {
            InitializeComponent();
            _productoEditar = productoEditar;

            numPrecio.DecimalPlaces = 2;
            numPrecio.Minimum = 0;
            numPrecio.Maximum = 1000000;

            numStock.Minimum = 0;
            numStock.Maximum = 1000000;

            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SelectNextControl(this.ActiveControl, true, true, true, true);
                }
            };

            this.Load += frmProductoModal_Load;
        }

        private async void frmProductoModal_Load(object? sender, EventArgs e)
        {
            await CargarCatalogosAsync();

            if (_productoEditar != null)
            {
                this.Text = "Editar Producto";
                txtNombre.Text = _productoEditar.Nombre;
                txtDescripcion.Text = _productoEditar.Descripcion;
                numPrecio.Value = _productoEditar.Precio;
                numStock.Value = _productoEditar.Stock;

                if (_productoEditar.CategoriaId.HasValue)
                    cmbCategoria.SelectedValue = _productoEditar.CategoriaId.Value;

                if (_productoEditar.MarcaId.HasValue)
                    cmbMarca.SelectedValue = _productoEditar.MarcaId.Value;

                cmbProveedor.SelectedValue = _productoEditar.ProveedorId ?? 0;
            }
            else
            {
                this.Text = "Nuevo Producto";
                if (cmbProveedor.Items.Count > 0)
                    cmbProveedor.SelectedValue = 0;
            }
        }

        private async Task CargarCatalogosAsync()
        {
            try
            {
                var categorias = (await _repoCategorias.ObtenerTodosAsync())
                    .OrderBy(c => c.Nombre)
                    .ToList();

                var marcas = (await _repoMarcas.ObtenerTodosAsync())
                    .OrderBy(m => m.Nombre)
                    .ToList();

                var proveedores = (await _repoProveedores.ObtenerTodosAsync())
                    .OrderBy(p => p.NombreEmpresa)
                    .Select(p => new ProveedorItem
                    {
                        ProveedorId = p.ProveedorId,
                        NombreEmpresa = p.NombreEmpresa
                    })
                    .ToList();

                proveedores.Insert(0, new ProveedorItem
                {
                    ProveedorId = 0,
                    NombreEmpresa = "-- Sin proveedor --"
                });

                cmbCategoria.DataSource = null;
                cmbCategoria.DisplayMember = nameof(Categorias.Nombre);
                cmbCategoria.ValueMember = nameof(Categorias.CategoriaId);
                cmbCategoria.DataSource = categorias;
                cmbCategoria.SelectedIndex = -1;

                cmbMarca.DataSource = null;
                cmbMarca.DisplayMember = nameof(Marcas.Nombre);
                cmbMarca.ValueMember = nameof(Marcas.MarcaId);
                cmbMarca.DataSource = marcas;
                cmbMarca.SelectedIndex = -1;

                cmbProveedor.DataSource = null;
                cmbProveedor.DisplayMember = nameof(ProveedorItem.NombreEmpresa);
                cmbProveedor.ValueMember = nameof(ProveedorItem.ProveedorId);
                cmbProveedor.DataSource = proveedores;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías, marcas o proveedores:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await GuardarProductoAsync();
        }

        private async void btnGuardar_Click_1(object sender, EventArgs e)
        {
            await GuardarProductoAsync();
        }

        private async Task GuardarProductoAsync()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (cmbCategoria.SelectedValue is not int categoriaId || categoriaId <= 0)
            {
                MessageBox.Show("Seleccione una categoría para el producto.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return;
            }

            if (cmbMarca.SelectedValue is not int marcaId || marcaId <= 0)
            {
                MessageBox.Show("Seleccione una marca para el producto.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMarca.Focus();
                return;
            }

            if (numPrecio.Value <= 0)
            {
                MessageBox.Show("El precio debe ser mayor a $0.00.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPrecio.Focus();
                return;
            }

            int? proveedorId = cmbProveedor.SelectedValue is int provId && provId > 0
                ? provId
                : null;

            btnGuardar.Enabled = false;
            try
            {
                if (_productoEditar == null)
                {
                    var nuevo = new Productos
                    {
                        Nombre = txtNombre.Text.Trim().ToUpper(),
                        Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                        Precio = numPrecio.Value,
                        Stock = (int)numStock.Value,
                        CategoriaId = categoriaId,
                        MarcaId = marcaId,
                        ProveedorId = proveedorId
                    };
                    await _repoProductos.InsertarAsync(nuevo);
                    MessageBox.Show("Producto registrado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _productoEditar.Nombre = txtNombre.Text.Trim().ToUpper();
                    _productoEditar.Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim();
                    _productoEditar.Precio = numPrecio.Value;
                    _productoEditar.Stock = (int)numStock.Value;
                    _productoEditar.CategoriaId = categoriaId;
                    _productoEditar.MarcaId = marcaId;
                    _productoEditar.ProveedorId = proveedorId;

                    await _repoProductos.ActualizarAsync(_productoEditar);
                    MessageBox.Show("Producto actualizado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el producto:\n{ex.Message}", "Error",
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

        private sealed class ProveedorItem
        {
            public int ProveedorId { get; set; }
            public string NombreEmpresa { get; set; } = string.Empty;
        }
    }
}