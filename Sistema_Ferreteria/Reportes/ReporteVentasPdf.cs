using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Sistema_Ferreteria.Modelos;
using Sistema_Ferreteria.Utilidades;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace Sistema_Ferreteria.Reportes
{
    public static class ReporteVentasPdf
    {
        public static void Exportar(string ruta, IList<ReporteVentaItem> ventas,
            DateTime fechaInicial, DateTime fechaFinal)
        {
            var documento = new Document();
            documento.Info.Title = "Historial de Productos Vendidos";
            documento.Info.Author = "Ferreteria - San Jose";

            var normal = documento.Styles[StyleNames.Normal]!;
            normal.Font.Name = "Arial";
            normal.Font.Size = 9;

            var seccion = documento.AddSection();
            seccion.PageSetup.PageFormat = PageFormat.A4;
            seccion.PageSetup.Orientation = MigraDoc.DocumentObjectModel.Orientation.Landscape;
            seccion.PageSetup.TopMargin = Unit.FromCentimeter(2);
            seccion.PageSetup.BottomMargin = Unit.FromCentimeter(1.8);
            seccion.PageSetup.LeftMargin = Unit.FromCentimeter(1.5);
            seccion.PageSetup.RightMargin = Unit.FromCentimeter(1.5);

            var encabezado = seccion.Headers.Primary.AddParagraph("FERRETERIA - SAN JOSE | HISTORIAL DE PRODUCTOS VENDIDOS");
            encabezado.Format.Font.Bold = true;
            encabezado.Format.Font.Color = Colors.DarkSlateBlue;

            var titulo = seccion.AddParagraph("Historial de Productos Vendidos");
            titulo.Format.Font.Size = 18;
            titulo.Format.Font.Bold = true;
            titulo.Format.SpaceAfter = Unit.FromCentimeter(0.3);

            seccion.AddParagraph("Período: " + Fecha(fechaInicial) + " al " + Fecha(fechaFinal));
            seccion.AddParagraph("Emitido por: " + SesionActual.NombreCompleto);
            seccion.AddParagraph("Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));

            int totalUnidades = ventas.Sum(v => v.CantidadVendida);
            decimal montoTotal = ventas.Sum(v => v.TotalVendido);
            var total = seccion.AddParagraph(
                $"Registros: {ventas.Count}   |   Unidades vendidas: {totalUnidades}   |   Monto Total: {montoTotal.ToString("C2", CultureInfo.GetCultureInfo("en-US"))}");
            total.Format.Font.Bold = true;
            total.Format.SpaceAfter = Unit.FromCentimeter(0.5);

            var tabla = seccion.AddTable();
            tabla.Borders.Width = 0.5;
            tabla.Borders.Color = Colors.LightGray;
            tabla.TopPadding = 5;
            tabla.BottomPadding = 5;

            double[] anchos = { 4.2, 10.5, 3.5, 4.2, 4.3 };
            foreach (var ancho in anchos)
                tabla.AddColumn(Unit.FromCentimeter(ancho));

            var cabecera = tabla.AddRow();
            cabecera.HeadingFormat = true;
            cabecera.Shading.Color = Colors.DarkSlateBlue;
            cabecera.Format.Font.Color = Colors.White;
            cabecera.Format.Font.Bold = true;

            string[] columnas = { "Fecha de Venta", "Producto", "Unidades", "Precio Unitario", "Subtotal" };
            for (int i = 0; i < columnas.Length; i++)
                cabecera.Cells[i].AddParagraph(columnas[i]);

            var culturaMoneda = CultureInfo.GetCultureInfo("en-US");
            for (int i = 0; i < ventas.Count; i++)
            {
                var item = ventas[i];
                var fila = tabla.AddRow();
                fila.VerticalAlignment = VerticalAlignment.Center;
                if (i % 2 == 0)
                    fila.Shading.Color = Colors.WhiteSmoke;

                string[] valores =
                {
                    item.FechaVenta.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                    item.Producto,
                    item.CantidadVendida.ToString(),
                    item.PrecioPromedio.ToString("C2", culturaMoneda),
                    item.TotalVendido.ToString("C2", culturaMoneda)
                };

                for (int j = 0; j < valores.Length; j++)
                    fila.Cells[j].AddParagraph(valores[j] ?? "");
            }

            var pie = seccion.Footers.Primary.AddParagraph();
            pie.Format.Alignment = ParagraphAlignment.Right;
            pie.AddText("Página ");
            pie.AddPageField();
            pie.AddText(" de ");
            pie.AddNumPagesField();

            var renderizador = new PdfDocumentRenderer() { Document = documento };
            renderizador.RenderDocument();
            using (var pdf = renderizador.PdfDocument)
                pdf.Save(ruta);
        }

        private static string Fecha(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
    }
}