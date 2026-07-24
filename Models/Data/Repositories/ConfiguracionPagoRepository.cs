using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class ConfiguracionPagoRepository
    {
        private readonly ApplicationDbContext _context;

        public ConfiguracionPagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ConfiguracionPago> Obtener()
        {
            var datos = await _context.ConfiguracionPagos.FirstOrDefaultAsync();

            if (datos == null)
            {
                datos = new ConfiguracionPago();

                _context.ConfiguracionPagos.Add(datos);

                await _context.SaveChangesAsync();
            }

            return datos;
        }

        public async Task Guardar(ConfiguracionPago modelo)
        {
            // Evitar valores NULL
            modelo.Banco1 ??= "";
            modelo.TipoCuenta1 ??= "";
            modelo.Cuenta1 ??= "";
            modelo.Titular1 ??= "";

            modelo.Banco2 ??= "";
            modelo.TipoCuenta2 ??= "";
            modelo.Cuenta2 ??= "";
            modelo.Titular2 ??= "";

            modelo.Banco3 ??= "";
            modelo.TipoCuenta3 ??= "";
            modelo.Cuenta3 ??= "";
            modelo.Titular3 ??= "";

            var datos = await _context.ConfiguracionPagos.FirstOrDefaultAsync();

            if (datos == null)
            {
                _context.ConfiguracionPagos.Add(modelo);
            }
            else
            {
                datos.Banco1 = modelo.Banco1;
                datos.TipoCuenta1 = modelo.TipoCuenta1;
                datos.Cuenta1 = modelo.Cuenta1;
                datos.Titular1 = modelo.Titular1;

                datos.Banco2 = modelo.Banco2;
                datos.TipoCuenta2 = modelo.TipoCuenta2;
                datos.Cuenta2 = modelo.Cuenta2;
                datos.Titular2 = modelo.Titular2;

                datos.Banco3 = modelo.Banco3;
                datos.TipoCuenta3 = modelo.TipoCuenta3;
                datos.Cuenta3 = modelo.Cuenta3;
                datos.Titular3 = modelo.Titular3;
            }

            await _context.SaveChangesAsync();
        }
    }
}