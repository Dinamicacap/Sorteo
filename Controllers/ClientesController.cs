using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;

namespace SistemaRifa.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ClienteRepository _clienteRepository;
        private readonly ReservaRepository _reservaRepository;
        private readonly PagoRepository _pagoRepository;

        public ClientesController(
            ClienteRepository clienteRepository,
            ReservaRepository reservaRepository,
            PagoRepository pagoRepository)
        {
            _clienteRepository = clienteRepository;
            _reservaRepository = reservaRepository;
            _pagoRepository = pagoRepository;
        }

        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("Admin") == "SI";
        }

        // ==========================
        // LISTA DE CLIENTES
        // ==========================
        public async Task<IActionResult> Index(string buscar = "")
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            List<Cliente> clientes;

            if (string.IsNullOrWhiteSpace(buscar))
                clientes = await _clienteRepository.ObtenerTodos();
            else
                clientes = await _clienteRepository.Buscar(buscar);

            ViewBag.Buscar = buscar;

            return View(clientes);
        }

        // ==========================
        // HISTORIAL DEL CLIENTE
        // ==========================
        public async Task<IActionResult> Historial(int id)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var cliente = await _clienteRepository.ObtenerPorId(id);

            if (cliente == null)
                return NotFound();

            var reservas = await _reservaRepository.ObtenerPorCelular(cliente.Celular);

            var pagos = await _pagoRepository.ObtenerPorCliente(cliente.Id);

            var totalPagado = await _pagoRepository.TotalPagado(cliente.Id);

            ViewBag.Cliente = cliente;
            ViewBag.Pagos = pagos;
            ViewBag.TotalPagado = totalPagado;

            return View(reservas);
        }

        // ==========================
        // EDITAR (GET)
        // ==========================
        public async Task<IActionResult> Editar(int id)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var cliente = await _clienteRepository.ObtenerPorId(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // ==========================
        // EDITAR (POST)
        // ==========================
        [HttpPost]
        public async Task<IActionResult> Editar(Cliente cliente)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            if (!ModelState.IsValid)
                return View(cliente);

            await _clienteRepository.Actualizar(cliente);

            TempData["Mensaje"] = "Cliente actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================
        // ELIMINAR
        // ==========================
        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var cliente = await _clienteRepository.ObtenerPorId(id);

            if (cliente == null)
                return RedirectToAction(nameof(Index));

            bool tieneReservas =
                await _reservaRepository.ClienteTieneReservas(cliente.Celular);

            if (tieneReservas)
            {
                TempData["Error"] =
                    "No se puede eliminar el cliente porque tiene reservas registradas.";

                return RedirectToAction(nameof(Index));
            }

            await _clienteRepository.Eliminar(id);

            TempData["Mensaje"] =
                "Cliente eliminado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // ======================================
        // INFORMACIÓN PARA EL MODAL DE COBROS
        // ======================================

        [HttpGet]
        public async Task<IActionResult> ObtenerCobro(int id)
        {
            if (!EstaLogueado())
                return Unauthorized();

            var cliente = await _clienteRepository.ObtenerPorId(id);

            if (cliente == null)
                return NotFound();

            var reservas = await _reservaRepository.ObtenerPorCelular(cliente.Celular);

            decimal valorBoleta = 2000;

            var total = reservas.Count * valorBoleta;

            return Json(new
            {
                nombre = cliente.Nombre,
                celular = cliente.Celular,
                numeros = reservas.Select(r => r.Numero).ToList(),
                cantidad = reservas.Count,
                valorBoleta,
                total
            });
        }
    }
}