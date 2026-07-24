using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;

namespace SistemaRifa.Controllers
{
    public class MedioPagoController : Controller
    {
        private readonly MedioPagoRepository _repository;

        public MedioPagoController(MedioPagoRepository repository)
        {
            _repository = repository;
        }

        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("Admin") == "SI";
        }

        // LISTA
        public async Task<IActionResult> Index()
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var lista = await _repository.ObtenerTodos();

            return View(lista);
        }

        // NUEVO
        public IActionResult Crear()
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            return View(new MedioPago());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(MedioPago modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            await _repository.Agregar(modelo);

            return RedirectToAction(nameof(Index));
        }

        // EDITAR
        public async Task<IActionResult> Editar(int id)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var medio = await _repository.ObtenerPorId(id);

            if (medio == null)
                return NotFound();

            return View(medio);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(MedioPago modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            await _repository.Actualizar(modelo);

            return RedirectToAction(nameof(Index));
        }

        // ELIMINAR
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            await _repository.Eliminar(id);

            return RedirectToAction(nameof(Index));
        }
    }
}