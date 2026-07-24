using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class MedioPagoRepository
    {
        private readonly ApplicationDbContext _context;

        public MedioPagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Obtener todos
        public async Task<List<MedioPago>> ObtenerTodos()
        {
            return await _context.MediosPago
                .OrderBy(x => x.Nombre)
                .ToListAsync();
        }

        // Obtener por Id
        public async Task<MedioPago?> ObtenerPorId(int id)
        {
            return await _context.MediosPago
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Agregar
        public async Task Agregar(MedioPago medio)
        {
            _context.MediosPago.Add(medio);
            await _context.SaveChangesAsync();
        }

        // Actualizar
        public async Task Actualizar(MedioPago medio)
        {
            _context.MediosPago.Update(medio);
            await _context.SaveChangesAsync();
        }

        // Eliminar
        public async Task Eliminar(int id)
        {
            var medio = await ObtenerPorId(id);

            if (medio == null)
                return;

            _context.MediosPago.Remove(medio);

            await _context.SaveChangesAsync();
        }
    }
}