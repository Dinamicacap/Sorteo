using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Models;

namespace SistemaRifa.Controllers
{
    public class LoginController : Controller
    {
        // Mostrar formulario de login
        [HttpGet]
        public IActionResult Index()
        {
            // Si ya inició sesión, entra al panel
            if (HttpContext.Session.GetString("Admin") == "SI")
            {
                return RedirectToAction("Index", "Admin");
            }

            return View(new LoginViewModel());
        }

        // Validar usuario y contraseña
        [HttpPost]
        public IActionResult Index(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            // Usuario y contraseña iniciales
            if (modelo.Usuario == "admin" &&
                modelo.Password == "123456")
            {
                HttpContext.Session.SetString("Admin", "SI");

                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos.";

            return View(modelo);
        }

        // Cerrar sesión
        [HttpGet]
        public IActionResult Salir()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(nameof(Index));
        }
    }
}