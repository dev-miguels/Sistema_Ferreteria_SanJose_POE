using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Repositorios;
using Sistema_Ferreteria.Utilidades;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmVentas : Form
    {
        private readonly IRepository<Clientes> _repoClientes = new RepositorioGenerico<Clientes>();
        private readonly IRepository<Productos> _repoProductos = new RepositorioGenerico<Productos>();
        private readonly IRepository<Ventas> _repoVentas = new RepositorioGenerico<Ventas>();
        private readonly IRepository<DetalleVenta> _repoDetalle = new RepositorioGenerico<DetalleVenta>();

        private List<Productos> _productosDisponibles = new();
        private readonly List<ItemCarrito> _carrito = new();

        public frmVentas()
        {
            InitializeComponent();
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVenta.MultiSelect = false;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Enganchar Load directamente
            this.Load += frmVentas_Load;
        }

        private async void frmVentas_Load(object? sender, EventArgs e)
        {
            lblEmpleado.Text = $"Atiende: {SesionActual.NombreCompleto}";
            dtpFechaVenta.Value = DateTime.Now;
            await CargarClientesAsync();
            await CargarProductosAsync();
            ActualizarTablaCarrito();
        }

        private async Task CargarClientesAsync()
        {
            var clientes = await _repoClientes.ObtenerTodosAsync();
            var listaCombo = clientes.Select(c => new
            {
                c.ClienteId,
                NombreCompleto = $"{c.Nombre} {c.Apellido} {(string.IsNullOrWhiteSpace(c.Dui) ? "" : $"({c.Dui})")}"
            }).ToList();

            cmbCliente.DataSource = listaCombo;
            cmbCliente.DisplayMember = "NombreCompleto";
            cmbCliente.ValueMember = "ClienteId";
            cmbCliente.SelectedIndex = -1;
        }

        private async Task CargarProductosAsync()
        {
            _productosDisponibles = await _repoProductos.ObtenerTodosAsync();
            cmbProducto.DataSource = null;
            cmbProducto.DataSource = _productosDisponibles;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "ProductoId";
            cmbProducto.SelectedIndex = -1;

            lblStockDisponible.Text = "Stock: 0";
            lblPrecioUnitario.Text = "Precio: $0.00";
        }

        private void cmbProducto_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem is Productos prod)
            {
                lblStockDisponible.Text = $"Stock: {prod.Stock}";
                lblPrecioUnitario.Text = $"Precio: {prod.Precio:$#,##0.00}";
                numCantidad.Value = 1;
            }
            else
            {
                lblStockDisponible.Text = "Stock: 0";
                lblPrecioUnitario.Text = "Precio: $0.00";
            }
        }

        private void btnAgregarProducto_Click_1(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem is not Productos productoSeleccionado)
            {
                MessageBox.Show("Seleccione un producto.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidadSolicitada = (int)numCantidad.Value;
            if (cantidadSolicitada <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existente = _carrito.FirstOrDefault(x => x.ProductoId == productoSeleccionado.ProductoId);
            int cantidadEnCarrito = existente?.Cantidad ?? 0;

            if (cantidadEnCarrito + cantidadSolicitada > productoSeleccionado.Stock)
            {
                MessageBox.Show(
                    $"Stock insuficiente. Disponible: {productoSeleccionado.Stock}, en carrito: {cantidadEnCarrito}.",
                    "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existente != null)
            {
                existente.Cantidad += cantidadSolicitada;
            }
            else
            {
                _carrito.Add(new ItemCarrito
                {
                    ProductoId = productoSeleccionado.ProductoId,
                    Producto = productoSeleccionado.Nombre,
                    Cantidad = cantidadSolicitada,
                    PrecioUnitario = productoSeleccionado.Precio
                });
            }

            ActualizarTablaCarrito();
            cmbProducto.SelectedIndex = -1;
            numCantidad.Value = 1;
        }

        private void btnQuitarProducto_Click_1(object sender, EventArgs e)
        {
            if (dgvDetalleVenta.CurrentRow?.DataBoundItem is not ItemCarrito item)
            {
                MessageBox.Show("Seleccione una fila del carrito para quitar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _carrito.Remove(item);
            ActualizarTablaCarrito();
        }

        private void ActualizarTablaCarrito()
        {
            dgvDetalleVenta.DataSource = null;
            dgvDetalleVenta.DataSource = _carrito.ToList();

            if (dgvDetalleVenta.Columns["ProductoId"] != null)
                dgvDetalleVenta.Columns["ProductoId"].Visible = false;

            if (dgvDetalleVenta.Columns["PrecioUnitario"] != null)
                dgvDetalleVenta.Columns["PrecioUnitario"].DefaultCellStyle.Format = "$#,##0.00";

            if (dgvDetalleVenta.Columns["Subtotal"] != null)
                dgvDetalleVenta.Columns["Subtotal"].DefaultCellStyle.Format = "$#,##0.00";

            decimal total = _carrito.Sum(x => x.Subtotal);
            lblTotalVenta.Text = $"Total: {total:$#,##0.00}";
            dgvDetalleVenta.ClearSelection();
        }

        private async void btnRegistrarVenta_Click_1(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente para la venta.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCliente.Focus();
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto al carrito.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int empleadoId = SesionActual.EmpleadoLogueado?.EmpleadoId ?? 1;

            btnRegistrarVenta.Enabled = false;
            try
            {
                var nuevaVenta = new Ventas
                {
                    FechaVenta = dtpFechaVenta.Value,
                    ClienteId = Convert.ToInt32(cmbCliente.SelectedValue),
                    EmpleadoId = empleadoId
                };

                int ventaIdGenerado = await _repoVentas.InsertarAsync(nuevaVenta);

                foreach (var item in _carrito)
                {
                    var detalle = new DetalleVenta
                    {
                        VentaId = ventaIdGenerado,
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario
                    };
                    await _repoDetalle.InsertarAsync(detalle);

                    var productoBD = await _repoProductos.ObtenerPorIdAsync(item.ProductoId);
                    if (productoBD != null)
                    {
                        productoBD.Stock = Math.Max(0, productoBD.Stock - item.Cantidad);
                        await _repoProductos.ActualizarAsync(productoBD);
                    }
                }

                MessageBox.Show($"Venta #{ventaIdGenerado} registrada con éxito.\nInventario actualizado.",
                    "Venta Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                await CargarProductosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la venta:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRegistrarVenta.Enabled = true;
            }
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e) => LimpiarFormulario();

        private void LimpiarFormulario()
        {
            _carrito.Clear();
            ActualizarTablaCarrito();
            cmbCliente.SelectedIndex = -1;
            cmbProducto.SelectedIndex = -1;
            numCantidad.Value = 1;
            dtpFechaVenta.Value = DateTime.Now;
        }

        private class ItemCarrito
        {
            public int ProductoId { get; set; }
            public string Producto { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Subtotal => Cantidad * PrecioUnitario;
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblEmpleado_Click(object sender, EventArgs e) { }
        private void dtpFechaVenta_ValueChanged(object sender, EventArgs e) { }
        private void lblStockDisponible_Click(object sender, EventArgs e) { }
        private void lblPrecioUnitario_Click(object sender, EventArgs e) { }
        private void numCantidad_ValueChanged(object sender, EventArgs e) { }
        private void dgvDetalleVenta_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblTotalVenta_Click(object sender, EventArgs e) { }
    }
}