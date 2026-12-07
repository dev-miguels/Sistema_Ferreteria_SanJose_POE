using System;

namespace Sistema_Ferreteria.Modelos
{
    public class ReporteVentaItem
    {
        public DateTime FechaVenta { get; set; }
        public int ProductoId { get; set; }
        public string Producto { get; set; } = string.Empty;
        public int CantidadVendida { get; set; }
        public decimal PrecioPromedio { get; set; }
        public decimal TotalVendido { get; set; }
    }
}