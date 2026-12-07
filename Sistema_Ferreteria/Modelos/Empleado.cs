using RepoDb.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Ferreteria.Modelos
{
    public class Empleados
    {
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string? Cargo { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string ClaveHash { get; set; } = string.Empty;
        public string Rol { get; set; } = "Vendedor";
    }
}

