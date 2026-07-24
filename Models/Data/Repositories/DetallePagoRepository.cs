using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class DetallePagoRepository
    {
        private readonly ApplicationDbContext _context;

        public DetallePagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //==========================
        // Guardar detalle
        //==========================
        public async Task Agregar(DetallePago detalle)
        {
            _context.Add(detalle);
            await _context.SaveChangesAsync();
        }

        //==========================
        // Guardar varios detalles
        //==========================
        public async Task AgregarLista(List<DetallePago> detalles)
        {
            _context.AddRange(detalles);
            await _context.SaveChangesAsync();
        }

        //==========================
        // Obtener detalles de un pago
        //==========================
        public async Task<List<DetallePago>> ObtenerPorPago(int pagoId)
        {
            return await _context.Set<DetallePago>()
                .Where(d => d.PagoId == pagoId)
                .OrderBy(d => d.Numero)
                .ToListAsync();
        }
    }
}