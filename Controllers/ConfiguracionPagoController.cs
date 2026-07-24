using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;

namespace SistemaRifa.Controllers
{
    public class ConfiguracionPagoController : Controller
    {
        private readonly ConfiguracionPagoRepository _repository;

        public ConfiguracionPagoController(ConfiguracionPagoRepository repository)
        {
            _repository = repository;
        }

        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("Admin") == "SI";
        }

        public async Task<IActionResult> Index()
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var modelo = await _repository.Obtener();

            return View(modelo);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(ConfiguracionPago modelo)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            await _repository.Guardar(modelo);

            TempData["Mensaje"] = "Información de pago actualizada correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}