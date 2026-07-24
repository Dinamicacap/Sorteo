using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class ReservaRepository
    {
        private readonly ApplicationDbContext _context;

        public ReservaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Reserva>> ObtenerTodas()
        {
            return await _context.Reservas
                .OrderBy(r => r.Numero)
                .ToListAsync();
        }

        public async Task<List<string>> ObtenerNumerosReservados()
        {
            return await _context.Reservas
                .Where(r => !r.Vendido)
                .Select(r => r.Numero)
                .ToListAsync();
        }

        public async Task<bool> ExisteReserva(string numero)
        {
            return await _context.Reservas
                .AnyAsync(r => r.Numero == numero && !r.Vendido);
        }

        public async Task Agregar(Reserva reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
        }

        public async Task GuardarCambios()
        {
            await _context.SaveChangesAsync();
        }

        public async Task MarcarComoVendido(string numero)
        {
            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r => r.Numero == numero);

            if (reserva == null)
                return;

            reserva.Vendido = true;
            reserva.Pagado = true;
            reserva.Estado = "Pagado";

            await _context.SaveChangesAsync();
        }

        public async Task Liberar(string numero)
        {
            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r => r.Numero == numero && !r.Vendido);

            if (reserva == null)
                return;

            reserva.Pagado = false;
            reserva.Vendido = false;
            reserva.Estado = "Liberado";

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ClienteTieneReservas(string celular)
        {
            return await _context.Reservas
                .AnyAsync(r => r.Celular == celular);
        }

        public async Task<List<Reserva>> ObtenerPorCelular(string celular)
        {
            return await _context.Reservas
                .Where(r => r.Celular == celular)
                .OrderByDescending(r => r.FechaReserva)
                .ToListAsync();
        }

        public async Task<Reserva?> ObtenerPorId(int id)
        {
            return await _context.Reservas
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task MarcarComoPagada(int id)
        {
            var reserva = await ObtenerPorId(id);

            if (reserva == null)
                return;

            reserva.Pagado = true;
            reserva.Vendido = true;
            reserva.Estado = "Pagado";

            await _context.SaveChangesAsync();
        }

        public async Task LiberarPorId(int id)
        {
            var reserva = await ObtenerPorId(id);

            if (reserva == null)
                return;

            reserva.Pagado = false;
            reserva.Vendido = false;
            reserva.Estado = "Liberado";

            await _context.SaveChangesAsync();
        }

        //========================================================
        // Procesar un pago completo
        //========================================================
        public async Task ProcesarPago(
            List<int> reservasPagadas,
            List<int> reservasLiberadas)
        {
            var pagadas = await _context.Reservas
                .Where(r => reservasPagadas.Contains(r.Id))
                .ToListAsync();

            foreach (var reserva in pagadas)
            {
                reserva.Pagado = true;
                reserva.Vendido = true;
                reserva.Estado = "Pagado";
            }

            var liberadas = await _context.Reservas
                .Where(r => reservasLiberadas.Contains(r.Id))
                .ToListAsync();

            foreach (var reserva in liberadas)
            {
                reserva.Pagado = false;
                reserva.Vendido = false;
                reserva.Estado = "Liberado";
            }

            await _context.SaveChangesAsync();
        }

               //========================================================
        // Eliminar reservas vencidas
        //========================================================
        public async Task EliminarReservasVencidas(int minutos)
        {
            var limite = DateTime.Now.AddMinutes(-minutos);

            var reservasVencidas = await _context.Reservas
                .Where(r => !r.Vendido && r.FechaReserva <= limite)
                .ToListAsync();

            if (!reservasVencidas.Any())
                return;

            foreach (var reserva in reservasVencidas)
            {
                reserva.Estado = "Liberado";
                reserva.Pagado = false;
                reserva.Vendido = false;
            }

            await _context.SaveChangesAsync();
        }

                //========================================================
        // INICIAR UNA NUEVA RIFA
        //========================================================
        public async Task IniciarNuevaRifa()
        {
            // Eliminar detalle de pagos
            _context.DetallePagos.RemoveRange(_context.DetallePagos);

            // Eliminar pagos
            _context.Pagos.RemoveRange(_context.Pagos);

            // Eliminar reservas
            _context.Reservas.RemoveRange(_context.Reservas);

            // Eliminar clientes
            _context.Clientes.RemoveRange(_context.Clientes);

            await _context.SaveChangesAsync();
        }

        //========================================================
        // OBTENER RESERVA POR NÚMERO
        //========================================================
        public async Task<Reserva?> ObtenerPorNumero(string numero)
        {
            return await _context.Reservas
                .FirstOrDefaultAsync(r => r.Numero == numero);
        }
    }
}