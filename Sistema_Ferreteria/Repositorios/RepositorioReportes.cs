using Sistema_Ferreteria.Configuracion;
using Sistema_Ferreteria.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Sistema_Ferreteria.Repositorios
{
    public enum CriterioOrdenVenta
    {
        FechaAscendente = 0,
        FechaDescendente = 1,
        MasVendidos = 2,
        MenosVendidos = 3,
        MayorTotal = 4
    }

    public class RepositorioReportes
    {
        // Reporte (a): Historial detallado de productos vendidos con filtro de fechas, producto y orden
        public async Task<List<ReporteVentaItem>> ObtenerProductosVendidosAsync(
            DateTime? fechaInicial = null,
            DateTime? fechaFinal = null,
            int? productoId = null,
            CriterioOrdenVenta criterioOrden = CriterioOrdenVenta.FechaAscendente)
        {
            if (fechaInicial.HasValue && fechaFinal.HasValue && fechaInicial.Value.Date > fechaFinal.Value.Date)
                throw new ArgumentException("La fecha inicial no puede ser posterior a la fecha final.");

            string orderBy = criterioOrden switch
            {
                CriterioOrdenVenta.FechaDescendente => "ORDER BY v.FechaVenta DESC, dv.DetalleVentaId DESC",
                CriterioOrdenVenta.MasVendidos => "ORDER BY dv.Cantidad DESC, v.FechaVenta ASC",
                CriterioOrdenVenta.MenosVendidos => "ORDER BY dv.Cantidad ASC, v.FechaVenta ASC",
                CriterioOrdenVenta.MayorTotal => "ORDER BY (dv.Cantidad * dv.PrecioUnitario) DESC, v.FechaVenta ASC",
                _ => "ORDER BY v.FechaVenta ASC, dv.DetalleVentaId ASC"
            };

            string sql = $@"
SELECT v.FechaVenta,
       p.ProductoId,
       p.Nombre AS Producto,
       dv.Cantidad AS CantidadVendida,
       dv.PrecioUnitario AS PrecioPromedio,
       (dv.Cantidad * dv.PrecioUnitario) AS TotalVendido
FROM dbo.DetalleVenta dv
INNER JOIN dbo.Productos p ON p.ProductoId = dv.ProductoId
INNER JOIN dbo.Ventas v ON v.VentaId = dv.VentaId
WHERE (@FechaInicial IS NULL OR v.FechaVenta >= @FechaInicial)
  AND (@FechaFinalExclusiva IS NULL OR v.FechaVenta < @FechaFinalExclusiva)
  AND (@ProductoId IS NULL OR p.ProductoId = @ProductoId)
{orderBy};";

            var resultado = new List<ReporteVentaItem>();
            using (var conexion = ConexionBD.ObtenerConexion())
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = sql;
                comando.Parameters.Add("@FechaInicial", SqlDbType.DateTime2).Value =
                    fechaInicial.HasValue ? fechaInicial.Value.Date : DBNull.Value;
                comando.Parameters.Add("@FechaFinalExclusiva", SqlDbType.DateTime2).Value =
                    fechaFinal.HasValue ? fechaFinal.Value.Date.AddDays(1) : DBNull.Value;
                comando.Parameters.Add("@ProductoId", SqlDbType.Int).Value =
                    (object?)productoId ?? DBNull.Value;

                await conexion.OpenAsync();
                using (var lector = await comando.ExecuteReaderAsync())
                {
                    while (await lector.ReadAsync())
                    {
                        resultado.Add(new ReporteVentaItem
                        {
                            FechaVenta = lector.GetDateTime(0),
                            ProductoId = lector.GetInt32(1),
                            Producto = lector.GetString(2),
                            CantidadVendida = lector.GetInt32(3),
                            PrecioPromedio = lector.GetDecimal(4),
                            TotalVendido = lector.GetDecimal(5)
                        });
                    }
                }
            }
            return resultado;
        }

        // Reporte (b): Stock de inventario (individual por ProductoId o catálogo general)
        public async Task<List<Productos>> ObtenerStockAsync(int? productoId = null)
        {
            const string sql = @"
SELECT ProductoId, Nombre, Descripcion, Precio, Stock
FROM dbo.Productos
WHERE (@ProductoId IS NULL OR ProductoId = @ProductoId)
ORDER BY Nombre ASC;";

            var resultado = new List<Productos>();
            using (var conexion = ConexionBD.ObtenerConexion())
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = sql;
                comando.Parameters.Add("@ProductoId", SqlDbType.Int).Value = (object?)productoId ?? DBNull.Value;

                await conexion.OpenAsync();
                using (var lector = await comando.ExecuteReaderAsync())
                {
                    while (await lector.ReadAsync())
                    {
                        resultado.Add(new Productos
                        {
                            ProductoId = lector.GetInt32(0),
                            Nombre = lector.GetString(1),
                            Descripcion = lector.IsDBNull(2) ? "Sin descripción" : lector.GetString(2),
                            Precio = lector.GetDecimal(3),
                            Stock = lector.GetInt32(4)
                        });
                    }
                }
            }
            return resultado;
        }
    }
}