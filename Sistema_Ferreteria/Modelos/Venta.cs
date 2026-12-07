using RepoDb.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Ferreteria.Modelos
{
        public class Ventas
        {
            public int VentaId { get; set; }
            public DateTime FechaVenta { get; set; }
            public int ClienteId { get; set; }
            public int EmpleadoId { get; set; }
        }

}
