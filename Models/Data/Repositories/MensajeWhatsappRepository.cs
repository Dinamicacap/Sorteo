using Microsoft.EntityFrameworkCore;
using SistemaRifa.Models;

namespace SistemaRifa.Data.Repositories
{
    public class MensajeWhatsappRepository
    {
        private readonly ApplicationDbContext _context;

        public MensajeWhatsappRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MensajeWhatsapp> Obtener()
        {
            var datos = await _context.MensajesWhatsapp
                                      .FirstOrDefaultAsync();

            if (datos == null)
            {
                datos = new MensajeWhatsapp
                {
                    Mensaje =
@"Muchas gracias por participar en nuestra rifa.

Sus números son:

{NUMEROS}

Valor:
{TOTAL}

Por favor realizar el pago por cualquiera de estos medios.",

                    Nequi = "",
                    TitularNequi = "",

                    Daviplata = "",
                    TitularDaviplata = "",

                    Llave = "",
                    TitularLlave = "",

                    WhatsappAdministrador = ""
                };

                _context.MensajesWhatsapp.Add(datos);
                await _context.SaveChangesAsync();
            }

            return datos;
        }

        public async Task Guardar(MensajeWhatsapp datos)
        {
            _context.MensajesWhatsapp.Update(datos);
            await _context.SaveChangesAsync();
        }
    }
}