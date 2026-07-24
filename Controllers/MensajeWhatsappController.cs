using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;

namespace SistemaRifa.Controllers
{
    public class MensajeWhatsappController : Controller
    {
        private readonly MensajeWhatsappRepository _repository;

        public MensajeWhatsappController(
            MensajeWhatsappRepository repository)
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
        public async Task<IActionResult> Guardar(Models.MensajeWhatsapp modelo)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            await _repository.Guardar(modelo);

            TempData["Mensaje"] =
                "Configuración guardada correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}