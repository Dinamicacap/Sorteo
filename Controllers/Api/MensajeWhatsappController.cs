using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;

namespace SistemaRifa.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class MensajeWhatsappController : ControllerBase
    {
        private readonly MensajeWhatsappRepository _mensajeRepository;
        private readonly ConfiguracionRepository _configuracionRepository;

        public MensajeWhatsappController(
            MensajeWhatsappRepository mensajeRepository,
            ConfiguracionRepository configuracionRepository)
        {
            _mensajeRepository = mensajeRepository;
            _configuracionRepository = configuracionRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var mensaje = await _mensajeRepository.Obtener();
            var config = await _configuracionRepository.Obtener();

            var medios = new List<object>();

            if (!string.IsNullOrWhiteSpace(config.Cuenta1))
            {
                medios.Add(new
                {
                    tipo = config.MedioPago1,
                    numero = config.Cuenta1,
                    titular = config.Titular1
                });
            }

            if (!string.IsNullOrWhiteSpace(config.Cuenta2))
            {
                medios.Add(new
                {
                    tipo = config.MedioPago2,
                    numero = config.Cuenta2,
                    titular = config.Titular2
                });
            }

            if (!string.IsNullOrWhiteSpace(config.Cuenta3))
            {
                medios.Add(new
                {
                    tipo = config.MedioPago3,
                    numero = config.Cuenta3,
                    titular = config.Titular3
                });
            }

            if (!string.IsNullOrWhiteSpace(config.Cuenta4))
            {
                medios.Add(new
                {
                    tipo = config.MedioPago4,
                    numero = config.Cuenta4,
                    titular = config.Titular4
                });
            }

            return Ok(new
            {
                mensaje = mensaje.Mensaje,
                whatsappAdministrador = mensaje.WhatsappAdministrador,
                mediosPago = medios
            });
        }
    }
}