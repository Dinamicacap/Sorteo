using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Services;

namespace SistemaRifa.Controllers
{
    public class HomeController : Controller
    {
        private readonly ConfiguracionService _config;
        private readonly ReservaRepository _reservaRepository;

        public HomeController(
            ConfiguracionService config,
            ReservaRepository reservaRepository)
        {
            _config = config;
            _reservaRepository = reservaRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Elimina automáticamente las reservas vencidas
            await _reservaRepository.EliminarReservasVencidas(
                _config.Datos.TiempoReservaMinutos);

            // Obtiene todas las reservas
            var reservas = await _reservaRepository.ObtenerTodas();

            // Números PAGADOS (desaparecen del listado)
            ViewBag.NumerosVendidos = reservas
                .Where(r => r.Estado == "Pagado")
                .Select(r => r.Numero)
                .ToList();

            // Números RESERVADOS (siguen en amarillo)
            ViewBag.NumerosReservados = reservas
                .Where(r => r.Estado == "Reservado")
                .Select(r => r.Numero)
                .ToList();

            // Mostrar la página principal
            return View(_config.Datos);
        }
    }
}