using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Reportes;
using Sistema_Ferreteria.Repositorios;

namespace Sistema_Ferreteria.Formularios
{
    public partial class frmReportes : Form
    {
        private readonly RepositorioReportes _repoReportes = new();
        private readonly IRepository<Productos> _repoProductos = new RepositorioGenerico<Productos>();

        private readonly ComboBox _cmbOrdenarPor = new();
        private readonly Label _lblOrdenarPor = new();

        private List<ReporteVentaItem> _datosVentas = new();

        public frmReportes()
        {
            InitializeComponent();
            ConfigurarControlOrdenamiento();

            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.ReadOnly = true;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.MultiSelect = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Load += frmReportes_Load;
        }

        private void ConfigurarControlOrdenamiento()
        {
            _lblOrdenarPor.Text = "Ordenar por:";
            _lblOrdenarPor.ForeColor = Color.White;
            _lblOrdenarPor.Font = cmbProductoFiltro.Font;
            _lblOrdenarPor.AutoSize = true;

            _cmbOrdenarPor.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbOrdenarPor.Font = cmbProductoFiltro.Font;
            _cmbOrdenarPor.Width = cmbProductoFiltro.Width;
            _cmbOrdenarPor.Items.AddRange(new object[]
            {
                "Fecha: más antigua a más reciente",
                "Fecha: más reciente a más antigua",
                "Más vendidos (mayor cantidad)",
                "Menos vendidos (menor cantidad)",
                "Mayor total vendido"
            });
            _cmbOrdenarPor.SelectedIndex = 0;

            if (cmbProductoFiltro.Parent != null)
            {
                _lblOrdenarPor.Location = new Point(
                    cmbProductoFiltro.Left - _lblOrdenarPor.Width - 10,
                    cmbProductoFiltro.Bottom + 10);
                _cmbOrdenarPor.Location = new Point(
                    cmbProductoFiltro.Left,
                    cmbProductoFiltro.Bottom + 8);

                int diferenciaY = _cmbOrdenarPor.Bottom + 8 - btnConsultar.Top;
                if (diferenciaY > 0)
                {
                    btnConsultar.Top += diferenciaY;
                    btnExportarPdf.Top += diferenciaY;
                }

                cmbProductoFiltro.Parent.Controls.Add(_lblOrdenarPor);
                cmbProductoFiltro.Parent.Controls.Add(_cmbOrdenarPor);
            }

            _cmbOrdenarPor.SelectedIndexChanged += async (s, e) =>
            {
                if (this.IsHandleCreated)
                    await ConsultarReporteAsync();
            };
        }

        private CriterioOrdenVenta ObtenerCriterioOrdenActual()
        {
            return _cmbOrdenarPor.SelectedIndex switch
            {
                1 => CriterioOrdenVenta.FechaDescendente,
                2 => CriterioOrdenVenta.MasVendidos,
                3 => CriterioOrdenVenta.MenosVendidos,
                4 => CriterioOrdenVenta.MayorTotal,
                _ => CriterioOrdenVenta.FechaAscendente
            };
        }

        private async void frmReportes_Load(object? sender, EventArgs e)
        {
            try
            {
                dtpFechaInicio.Value = DateTime.Today.AddMonths(-1);
                dtpFechaFin.Value = DateTime.Today;

                dtpFechaInicio.Enabled = true;
                dtpFechaFin.Enabled = true;
                cmbProductoFiltro.Enabled = true;

                await CargarProductosComboAsync();
                await ConsultarReporteAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar el reporte:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarProductosComboAsync()
        {
            var productos = await _repoProductos.ObtenerTodosAsync();
            var opciones = new List<Productos>
            {
                new Productos { ProductoId = 0, Nombre = "-- TODOS LOS PRODUCTOS --" }
            };
            opciones.AddRange(productos.OrderBy(p => p.Nombre));

            cmbProductoFiltro.DisplayMember = "Nombre";
            cmbProductoFiltro.ValueMember = "ProductoId";
            cmbProductoFiltro.DataSource = opciones;
            cmbProductoFiltro.SelectedIndex = 0;
        }

        private async void btnConsultar_Click_1(object sender, EventArgs e)
        {
            await ConsultarReporteAsync();
        }

        private bool ValidarRangoFechas(out DateTime fechaInicio, out DateTime fechaFin)
        {
            fechaInicio = dtpFechaInicio.Value.Date;
            fechaFin = dtpFechaFin.Value.Date.AddDays(1).AddTicks(-1);

            if (dtpFechaInicio.Value.Date > dtpFechaFin.Value.Date)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor que la fecha final.",
                    "Rango de fechas inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaInicio.Focus();
                return false;
            }

            return true;
        }

        private async Task ConsultarReporteAsync()
        {
            try
            {
                if (!ValidarRangoFechas(out DateTime inicio, out DateTime fin))
                    return;

                btnConsultar.Enabled = false;
                dgvReporte.DataSource = null;

                int productoId = Convert.ToInt32(cmbProductoFiltro.SelectedValue ?? 0);
                int? filtroProducto = productoId == 0 ? null : productoId;

                _datosVentas = await _repoReportes.ObtenerProductosVendidosAsync(
                    inicio, fin, filtroProducto, ObtenerCriterioOrdenActual());

                dgvReporte.DataSource = _datosVentas;
                FormatearColumnasVentas();
                dgvReporte.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar historial de ventas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConsultar.Enabled = true;
            }
        }

        private void FormatearColumnasVentas()
        {
            if (dgvReporte.Columns["ProductoId"] != null)
                dgvReporte.Columns["ProductoId"].Visible = false;

            if (dgvReporte.Columns["FechaVenta"] != null)
            {
                dgvReporte.Columns["FechaVenta"].HeaderText = "Fecha de Venta";
                dgvReporte.Columns["FechaVenta"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dgvReporte.Columns["Producto"] != null)
                dgvReporte.Columns["Producto"].HeaderText = "Producto";

            if (dgvReporte.Columns["CantidadVendida"] != null)
            {
                dgvReporte.Columns["CantidadVendida"].HeaderText = "Unidades Vendidas";
                dgvReporte.Columns["CantidadVendida"].DefaultCellStyle.Format = "N0";
            }

            if (dgvReporte.Columns["PrecioPromedio"] != null)
            {
                dgvReporte.Columns["PrecioPromedio"].HeaderText = "Precio Unitario";
                dgvReporte.Columns["PrecioPromedio"].DefaultCellStyle.Format = "$#,##0.00";
            }

            if (dgvReporte.Columns["TotalVendido"] != null)
            {
                dgvReporte.Columns["TotalVendido"].HeaderText = "Subtotal";
                dgvReporte.Columns["TotalVendido"].DefaultCellStyle.Format = "$#,##0.00";
            }
        }

        private void btnExportarPdf_Click_1(object sender, EventArgs e)
        {
            if (_datosVentas.Count == 0)
            {
                MessageBox.Show("No hay datos de ventas para exportar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialogoGuardar = new SaveFileDialog
            {
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                FileName = $"Historial_Ventas_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (dialogoGuardar.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ReporteVentasPdf.Exportar(dialogoGuardar.FileName, _datosVentas,
                    dtpFechaInicio.Value.Date, dtpFechaFin.Value.Date);

                MessageBox.Show("Reporte PDF generado exitosamente.", "PDF Exportado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Process.Start(new ProcessStartInfo(dialogoGuardar.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar PDF:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpFechaInicio_ValueChanged(object sender, EventArgs e) { }
        private void dtpFechaFin_ValueChanged(object sender, EventArgs e) { }
        private void cmbProductoFiltro_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dgvReporte_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void frmReportes_Load_1(object sender, EventArgs e)
        {

        }
    }
}