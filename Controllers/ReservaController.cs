using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;

namespace SistemaRifa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservaController : ControllerBase
    {
        private readonly ClienteRepository _clienteRepository;
        private readonly ReservaRepository _reservaRepository;

        public ReservaController(
            ClienteRepository clienteRepository,
            ReservaRepository reservaRepository)
        {
            _clienteRepository = clienteRepository;
            _reservaRepository = reservaRepository;
        }

        public class ReservaRequest
        {
            public string Nombre { get; set; } = "";

            public string Celular { get; set; } = "";

            public List<string> Numeros { get; set; } = new();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ReservaRequest request)
        {
            try
            {
                if (request.Numeros == null || request.Numeros.Count == 0)
                    return BadRequest("No se recibieron números.");

                var cliente =
                    await _clienteRepository.ObtenerPorCelular(request.Celular);

                if (cliente == null)
                {
                    cliente = await _clienteRepository.Crear(
                        request.Nombre,
                        request.Celular);
                }

                foreach (var numero in request.Numeros)
                {
                    if (await _reservaRepository.ExisteReserva(numero))
                    {
                        return BadRequest(
                            $"El número {numero} ya fue reservado por otro usuario.");
                    }

                    var reserva = new Reserva
                    {
                        ClienteId = cliente.Id,
                        Numero = numero,
                        Nombre = cliente.Nombre,
                        Celular = cliente.Celular,
                        FechaReserva = DateTime.Now,
                        Vendido = false,
                        Pagado = false,
                        Estado = "Reservado"
                    };

                    await _reservaRepository.Agregar(reserva);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}