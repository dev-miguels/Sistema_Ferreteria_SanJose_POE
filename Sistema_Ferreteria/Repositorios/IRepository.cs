using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Ferreteria.Repositorios
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> ObtenerTodosAsync();
        Task<T?> ObtenerPorIdAsync(int id);
        Task<int> InsertarAsync(T entidad);
        Task<int> ActualizarAsync(T entidad);
        Task<int> EliminarAsync(int id);
    }
}