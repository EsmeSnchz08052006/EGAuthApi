using AuthApi.Entidades;
using AuthApi.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthApi.Repositorios
{
    public class CategoriaESRepository : ICategoriaESRepository
    {
        private readonly AppDbContext _context;
        public CategoriaESRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoriaES>> ObtenerTodasAsync()
        {
            return await _context.CategoriasES.ToListAsync();
        }

        public async Task<CategoriaES> ObtenerPorIdAsync(int id)
        {
            return await _context.CategoriasES.FindAsync(id);
        }

        public async Task<CategoriaES> CrearAsync(CategoriaES categoria)
        {
            _context.CategoriasES.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<bool> ActualizarAsync(CategoriaES categoria)
        {
            _context.CategoriasES.Update(categoria);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var categoria = await _context.CategoriasES.FindAsync(id);
            if (categoria == null) return false;
            _context.CategoriasES.Remove(categoria);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
