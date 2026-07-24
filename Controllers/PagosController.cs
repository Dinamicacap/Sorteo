using Microsoft.AspNetCore.Mvc;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;
using SistemaRifa.Models.ViewModels;
using SistemaRifa.Services;

namespace SistemaRifa.Controllers
{
    public class PagosController : Controller
    {
        private readonly PagoRepository _pagoRepository;
        private readonly ClienteRepository _clienteRepository;
        private readonly ReservaRepository _reservaRepository;
        private readonly ConfiguracionService _config;

        public PagosController(
            PagoRepository pagoRepository,
            ClienteRepository clienteRepository,
            ReservaRepository reservaRepository,
            ConfiguracionService config)
        {
            _pagoRepository = pagoRepository;
            _clienteRepository = clienteRepository;
            _reservaRepository = reservaRepository;
            _config = config;
        }

        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("Admin") == "SI";
        }

        //==========================
        // LISTA DE PAGOS
        //==========================
        public IActionResult Index()
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            return View();
        }

        //==========================
        // REGISTRAR PAGO (GET)
        //==========================
        public async Task<IActionResult> Registrar(int clienteId)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var cliente = await _clienteRepository.ObtenerPorId(clienteId);

            if (cliente == null)
                return NotFound();

            var reservas = await _reservaRepository.ObtenerPorCelular(cliente.Celular);

            ViewBag.Cliente = cliente;

            var modelo = new RegistrarPagoViewModel
            {
                ClienteId = clienteId,
                Valor = 0,
                ValorBoleta = _config.Datos.ValorBoleta,
                MedioPago = "",
                Referencia = "",
                Observacion = "",
                Reservas = reservas,
                ReservasSeleccionadas = new List<int>(),
                TodasLasReservas = reservas.Select(r => r.Id).ToList()
            };

            return View(modelo);
        }

        //==========================
        // REGISTRAR PAGO (POST)
        //==========================
        [HttpPost]
        public async Task<IActionResult> Registrar(RegistrarPagoViewModel modelo)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var cliente = await _clienteRepository.ObtenerPorId(modelo.ClienteId);

            if (cliente == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                modelo.Reservas =
                    await _reservaRepository.ObtenerPorCelular(cliente.Celular);

                modelo.ValorBoleta = _config.Datos.ValorBoleta;

                ViewBag.Cliente = cliente;

                return View(modelo);
            }

            var pago = new Pago
            {
                ClienteId = modelo.ClienteId,
                Valor = modelo.Valor,
                MedioPago = modelo.MedioPago,
                Referencia = modelo.Referencia,
                Observacion = modelo.Observacion,
                FechaPago = DateTime.Now
            };

            await _pagoRepository.Agregar(pago);

            var reservasPagadas = modelo.ReservasSeleccionadas;

            var reservasLiberadas = modelo.TodasLasReservas
                .Except(reservasPagadas)
                .ToList();

            await _reservaRepository.ProcesarPago(
                reservasPagadas,
                reservasLiberadas);

            TempData["Mensaje"] = "Pago registrado correctamente.";

            var numerosPagados = await _reservaRepository
                .ObtenerPorCelular(cliente.Celular);

            return RedirectToAction(
                "Comprobante",
                new
                {
                    clienteId = cliente.Id,
                    cliente = cliente.Nombre,
                    celular = cliente.Celular,
                    numeros = string.Join(" - ",
                        numerosPagados
                            .Where(r => r.Vendido)
                            .Select(r => r.Numero)),
                    valor = modelo.Valor,
                    medioPago = modelo.MedioPago,
                    referencia = modelo.Referencia
                });
        }

        //==========================
        // COMPROBANTE
        //==========================
        public IActionResult Comprobante(
            int clienteId,
            string cliente,
            string celular,
            string numeros,
            decimal valor,
            string medioPago,
            string referencia)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            ViewBag.ClienteId = clienteId;
            ViewBag.Cliente = cliente;
            ViewBag.Celular = celular;
            ViewBag.Numeros = numeros;
            ViewBag.Valor = "$" + valor.ToString("0");
            ViewBag.MedioPago = medioPago;
            ViewBag.Referencia = referencia;
            ViewBag.Fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            return View();
        }
    }
}