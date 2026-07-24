using Microsoft.AspNetCore.Mvc;

namespace SistemaRifa.Controllers
{
    public class ReportesController : Controller
    {
        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("Admin") == "SI";
        }

        public IActionResult Index()
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            return View();
        }
    }
}