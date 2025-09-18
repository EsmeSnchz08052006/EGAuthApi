using AuthApi.Entidades;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthApi.Interfaces
{
    public interface ICategoriaESRepository
    {
        Task<IEnumerable<CategoriaES>> ObtenerTodasAsync();
        Task<CategoriaES> ObtenerPorIdAsync(int id);
        Task<CategoriaES> CrearAsync(CategoriaES categoria);
        Task<bool> ActualizarAsync(CategoriaES categoria);
        Task<bool> EliminarAsync(int id);
    }
}
