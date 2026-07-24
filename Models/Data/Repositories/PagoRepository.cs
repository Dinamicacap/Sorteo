using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class PagoRepository
    {
        private readonly ApplicationDbContext _context;

        public PagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //==========================================
        // Obtener todos los pagos de un cliente
        //==========================================
        public async Task<List<Pago>> ObtenerPorCliente(int clienteId)
        {
            return await _context.Pagos
                .Where(p => p.ClienteId == clienteId)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }

        //==========================================
        // Obtener un pago por Id
        //==========================================
        public async Task<Pago?> ObtenerPorId(int id)
        {
            return await _context.Pagos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        //==========================================
        // Obtener los detalles de un pago
        //==========================================
        public async Task<List<DetallePago>> ObtenerDetalle(int pagoId)
        {
            return await _context.DetallePagos
                .Where(d => d.PagoId == pagoId)
                .OrderBy(d => d.Numero)
                .ToListAsync();
        }

        //==========================================
        // Registrar un nuevo pago
        //==========================================
        public async Task<int> Agregar(Pago pago)
        {
            _context.Pagos.Add(pago);

            await _context.SaveChangesAsync();

            return pago.Id;
        }

        //==========================================
        // Guardar una boleta del pago
        //==========================================
        public async Task AgregarDetalle(DetallePago detalle)
        {
            _context.DetallePagos.Add(detalle);

            await _context.SaveChangesAsync();
        }

        //==========================================
        // Guardar varias boletas
        //==========================================
        public async Task AgregarDetalles(List<DetallePago> detalles)
        {
            _context.DetallePagos.AddRange(detalles);

            await _context.SaveChangesAsync();
        }

        //==========================================
        // Total pagado
        //==========================================
        public async Task<decimal> TotalPagado(int clienteId)
        {
            return await _context.Pagos
                .Where(p => p.ClienteId == clienteId)
                .SumAsync(p => (decimal?)p.Valor) ?? 0;
        }
    }
}