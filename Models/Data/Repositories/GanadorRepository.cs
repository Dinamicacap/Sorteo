using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class GanadorRepository
    {
        private readonly ApplicationDbContext _context;

        public GanadorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Ganador>> ObtenerTodos()
        {
            return await _context.Ganadores
                .OrderBy(g => g.Fecha)
                .ToListAsync();
        }

        public async Task Guardar(Ganador ganador)
        {
            ganador.Fecha = DateTime.Now;

            _context.Ganadores.Add(ganador);

            await _context.SaveChangesAsync();
        }

        public async Task Limpiar()
        {
            _context.Ganadores.RemoveRange(_context.Ganadores);

            await _context.SaveChangesAsync();
        }
    }
}