using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class ClienteRepository
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente?> ObtenerPorCelular(string celular)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Celular == celular);
        }

        public async Task<Cliente> Crear(string nombre, string celular)
        {
            var cliente = new Cliente
            {
                Nombre = nombre,
                Celular = celular,
                FechaRegistro = DateTime.Now
            };

            _context.Clientes.Add(cliente);

            await _context.SaveChangesAsync();

            return cliente;
        }

        // ===========================
        // OBTENER TODOS LOS CLIENTES
        // ===========================

        public async Task<List<Cliente>> ObtenerTodos()
        {
            return await _context.Clientes
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        // ===========================
        // BUSCAR CLIENTES
        // ===========================

        public async Task<List<Cliente>> Buscar(string texto)
        {
            texto = texto.Trim().ToLower();

            return await _context.Clientes
                .Where(c =>
                    c.Nombre.ToLower().Contains(texto) ||
                    c.Celular.ToLower().Contains(texto))
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        // ===========================
        // OBTENER POR ID
        // ===========================

        public async Task<Cliente?> ObtenerPorId(int id)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // ===========================
        // ACTUALIZAR
        // ===========================

        public async Task Actualizar(Cliente cliente)
        {
            _context.Clientes.Update(cliente);

            await _context.SaveChangesAsync();
        }

        // ===========================
        // ELIMINAR
        // ===========================

        public async Task Eliminar(int id)
        {
            var cliente = await ObtenerPorId(id);

            if (cliente == null)
                return;

            _context.Clientes.Remove(cliente);

            await _context.SaveChangesAsync();
        }
    }
}