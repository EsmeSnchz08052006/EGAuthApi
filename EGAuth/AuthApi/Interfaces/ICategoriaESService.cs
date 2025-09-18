using AuthApi.DTOs.CategoriaESDTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthApi.Interfaces
{
    public interface ICategoriaESService
    {
        Task<IEnumerable<CategoriaESListDto>> ObtenerTodasAsync();
        Task<CategoriaESDetailDto> ObtenerPorIdAsync(int id);
        Task<CategoriaESDetailDto> CrearAsync(CategoriaESCreateDto dto);
        Task<bool> ActualizarAsync(CategoriaESUpdateDto dto);
        Task<bool> EliminarAsync(int id);
    }
}
