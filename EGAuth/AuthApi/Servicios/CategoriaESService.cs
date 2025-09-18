using AuthApi.DTOs.CategoriaESDTOs;
using AuthApi.Entidades;
using AuthApi.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthApi.Servicios
{
	public class CategoriaESService : ICategoriaESService
	{
		private readonly ICategoriaESRepository _repo;
		public CategoriaESService(ICategoriaESRepository repo)
		{
			_repo = repo;
		}

		public async Task<IEnumerable<CategoriaESListDto>> ObtenerTodasAsync()
		{
			var categorias = await _repo.ObtenerTodasAsync();
			return categorias.Select(c => new CategoriaESListDto
			{
				Id = c.Id,
				Nombre = c.Nombre
			});
		}

		public async Task<CategoriaESDetailDto> ObtenerPorIdAsync(int id)
		{
			var c = await _repo.ObtenerPorIdAsync(id);
			if (c == null) return null;
			return new CategoriaESDetailDto
			{
				Id = c.Id,
				Nombre = c.Nombre,
				Descripcion = c.Descripcion
			};
		}

		public async Task<CategoriaESDetailDto> CrearAsync(CategoriaESCreateDto dto)
		{
			var categoria = new CategoriaES
			{
				Nombre = dto.Nombre,
				Descripcion = dto.Descripcion
			};
			var creada = await _repo.CrearAsync(categoria);
			return new CategoriaESDetailDto
			{
				Id = creada.Id,
				Nombre = creada.Nombre,
				Descripcion = creada.Descripcion
			};
		}

		public async Task<bool> ActualizarAsync(CategoriaESUpdateDto dto)
		{
			var categoria = await _repo.ObtenerPorIdAsync(dto.Id);
			if (categoria == null) return false;
			categoria.Nombre = dto.Nombre;
			categoria.Descripcion = dto.Descripcion;
			return await _repo.ActualizarAsync(categoria);
		}

		public async Task<bool> EliminarAsync(int id)
		{
			return await _repo.EliminarAsync(id);
		}
	}
}
