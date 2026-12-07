using Sistema_Ferreteria.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Ferreteria.Utilidades
{

    public static class SesionActual
    {
        public static Empleados? EmpleadoLogueado { get; set; }

        public static string NombreCompleto =>
            EmpleadoLogueado != null
                ? $"{EmpleadoLogueado.Nombre} {EmpleadoLogueado.Apellido}".Trim()
                : "Invitado";

        public static string Rol =>
            string.IsNullOrWhiteSpace(EmpleadoLogueado?.Rol)
                ? "Vendedor"
                : EmpleadoLogueado!.Rol.Trim();

        public static bool EsAdmin =>
            Rol.Equals("Admin", System.StringComparison.OrdinalIgnoreCase);

        public static bool EsVendedor =>
            Rol.Equals("Vendedor", System.StringComparison.OrdinalIgnoreCase);

        public static void CerrarSesion()
        {
            EmpleadoLogueado = null;
        }
    }
}
