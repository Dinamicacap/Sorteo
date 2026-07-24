using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaRifa.Data;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;

namespace SistemaRifa.Controllers
{
    public class GanadoresController : Controller
    {
        private readonly GanadorRepository _ganadorRepository;
        private readonly ApplicationDbContext _context;

        public GanadoresController(
            GanadorRepository ganadorRepository,
            ApplicationDbContext context)
        {
            _ganadorRepository = ganadorRepository;
            _context = context;
        }

        //========================================
        // VISTA
        //========================================

        public async Task<IActionResult> Index()
        {
            var modelo = await _ganadorRepository.ObtenerTodos();

            return View(modelo);
        }

        //========================================
        // BUSCAR GANADORES
        //========================================

        [HttpGet]
        public async Task<IActionResult> Buscar(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length != 4)
            {
                return BadRequest();
            }

            string primer = id.Substring(0, 2);
            string segundo = id.Substring(1, 2);
            string tercero = id.Substring(2, 2);

            var premios = new[]
            {
                new { Nombre = "🥇 Primer Premio", Numero = primer, Valor = 50000m },
                new { Nombre = "🥈 Segundo Premio", Numero = segundo, Valor = 30000m },
                new { Nombre = "🥉 Tercer Premio", Numero = tercero, Valor = 20000m }
            };

            var resultado = new List<object>();

            foreach (var premio in premios)
            {
                var reserva = await _context.Reservas
                    .FirstOrDefaultAsync(x => x.Numero == premio.Numero);

                if (reserva == null)
                {
                    resultado.Add(new
                    {
                        premio = premio.Nombre,
                        numero = premio.Numero,
                        nombre = "SIN GANADOR",
                        celular = "",
                        valorPremio = premio.Valor
                    });
                }
                else
                {
                    resultado.Add(new
                    {
                        premio = premio.Nombre,
                        numero = premio.Numero,
                        nombre = reserva.Nombre,
                        celular = reserva.Celular,
                        valorPremio = premio.Valor
                    });
                }
            }

            return Json(resultado);
        }

        //========================================
        // GUARDAR SORTEO
        //========================================

        [HttpPost]
        public async Task<IActionResult> GuardarSorteo([FromBody] string numeroLoteria)
        {
            if (string.IsNullOrWhiteSpace(numeroLoteria))
                return BadRequest();

            if (numeroLoteria.Length != 4)
                return BadRequest();

            await _ganadorRepository.Limpiar();

            string primer = numeroLoteria.Substring(0, 2);
            string segundo = numeroLoteria.Substring(1, 2);
            string tercero = numeroLoteria.Substring(2, 2);

            var premios = new[]
            {
                new { Premio = "🥇 Primer Premio", Numero = primer, Valor = 50000m },
                new { Premio = "🥈 Segundo Premio", Numero = segundo, Valor = 30000m },
                new { Premio = "🥉 Tercer Premio", Numero = tercero, Valor = 20000m }
            };

            foreach (var item in premios)
            {
                var reserva = await _context.Reservas
                    .FirstOrDefaultAsync(x => x.Numero == item.Numero);

                if (reserva == null)
                    continue;

                await _ganadorRepository.Guardar(new Ganador
                {
                    Premio = item.Premio,
                    Numero = item.Numero,
                    NumeroLoteria = numeroLoteria,
                    ClienteId = reserva.ClienteId,
                    Nombre = reserva.Nombre,
                    Celular = reserva.Celular,
                    ValorPremio = item.Valor
                });
            }

            return Ok();
        }
    }
}