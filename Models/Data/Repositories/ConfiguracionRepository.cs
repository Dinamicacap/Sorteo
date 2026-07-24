using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class ConfiguracionRepository
    {
        private readonly ApplicationDbContext _context;

        public ConfiguracionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //====================================
// OBTENER CONFIGURACIÓN
//====================================
public async Task<Configuracion> Obtener()
{
    var configuracion = await _context.Configuracion
        .FirstOrDefaultAsync();

    if (configuracion == null)
    {
        configuracion = new Configuracion
        {
            NombreRifa = "GRAN RIFA",
            Fecha = "",
            Hora = "",
            Loteria = "",
            Premio1 = 0,
            Premio2 = 0,
            Premio3 = 0,
            ValorBoleta = 0,
            TiempoReservaMinutos = 30
        };

        _context.Configuracion.Add(configuracion);
        await _context.SaveChangesAsync();
    }

    return configuracion;
}

       //====================================
// GUARDAR CONFIGURACIÓN
//====================================

public async Task Guardar(Configuracion configuracion)
{
    var actual = await _context.Configuracion.FirstOrDefaultAsync();

    if (actual == null)
    {
        _context.Configuracion.Add(configuracion);
    }
    else
    {
        actual.NombreRifa = configuracion.NombreRifa;
        actual.Fecha = configuracion.Fecha;
        actual.Hora = configuracion.Hora;
        actual.Loteria = configuracion.Loteria;
        actual.Premio1 = configuracion.Premio1;
        actual.Premio2 = configuracion.Premio2;
        actual.Premio3 = configuracion.Premio3;
        actual.ValorBoleta = configuracion.ValorBoleta;
        actual.TiempoReservaMinutos = configuracion.TiempoReservaMinutos;

        actual.MedioPago1 = configuracion.MedioPago1;
        actual.Cuenta1 = configuracion.Cuenta1;
        actual.Titular1 = configuracion.Titular1;

        actual.MedioPago2 = configuracion.MedioPago2;
        actual.Cuenta2 = configuracion.Cuenta2;
        actual.Titular2 = configuracion.Titular2;

        actual.MedioPago3 = configuracion.MedioPago3;
        actual.Cuenta3 = configuracion.Cuenta3;
        actual.Titular3 = configuracion.Titular3;

        actual.MedioPago4 = configuracion.MedioPago4;
        actual.Cuenta4 = configuracion.Cuenta4;
        actual.Titular4 = configuracion.Titular4;

        _context.Configuracion.Update(actual);
    }

    var cambios = await _context.SaveChangesAsync();

    Console.WriteLine($"REGISTROS ACTUALIZADOS: {cambios}");
    
Console.WriteLine($"CAMBIOS GUARDADOS: {cambios}");
}
    
}
}