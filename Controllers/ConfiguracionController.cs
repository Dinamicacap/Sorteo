using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;

namespace SistemaRifa.Controllers
{
    public class ConfiguracionController : Controller
    {
        private readonly ConfiguracionRepository _repository;

        public ConfiguracionController(ConfiguracionRepository repository)
        {
            _repository = repository;
        }

        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("Admin") == "SI";
        }

        //=========================
        // MOSTRAR CONFIGURACIÓN
        //=========================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var modelo = await _repository.Obtener();

            return View(modelo);
        }

        //=========================
        // GUARDAR CONFIGURACIÓN
        //=========================
        [HttpPost]
        public async Task<IActionResult> Guardar(Configuracion modelo)
                {
                    Console.WriteLine("********** ENTRÓ AL MÉTODO GUARDAR **********");
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            if (!ModelState.IsValid)
                return View("Index", modelo);

            await _repository.Guardar(modelo);

            TempData["Mensaje"] = "✅ Configuración guardada correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}