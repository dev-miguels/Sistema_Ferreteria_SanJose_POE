using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace Sistema_Ferreteria.Configuracion
{
    internal class ConexionBD
    {
        private static readonly string _cadenaConexion =
            ConfigurationManager.ConnectionStrings["conexionBD"]?.ConnectionString
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'conexionBD' en App.config.");

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}

