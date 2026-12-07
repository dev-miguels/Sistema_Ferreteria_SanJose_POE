using System;
using System.Windows.Forms;
using RepoDb;

namespace Sistema_Ferreteria
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Inicializar proveedor SQL Server para RepoDb
            GlobalConfiguration.Setup().UseSqlServer();

            ApplicationConfiguration.Initialize();
            Application.Run(new Formularios.frmLogin());
        }
    }
}