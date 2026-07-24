using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using System.IO;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;
using SistemaRifa.Services;

namespace SistemaRifa.Controllers
{
    public class AdminController : Controller
    {
private readonly ConfiguracionService _config;
private readonly NumeroService _numeroService;
private readonly ReservaRepository _reservaRepository;
private readonly ReporteService _reporteService;
private readonly ConfiguracionRepository _configRepository;

        public AdminController(
    ConfiguracionService config,
    NumeroService numeroService,
    ReservaRepository reservaRepository,
    ReporteService reporteService,
    ConfiguracionRepository configRepository)

        {
            _config = config;
            _numeroService = numeroService;
            _reservaRepository = reservaRepository;
            _reporteService = reporteService;
            _configRepository = configRepository;
        }

        private bool EstaLogueado()
        {
            return HttpContext.Session.GetString("Admin") == "SI";
        }

        public async Task<IActionResult> Index(string buscar = "")
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            // Elimina automáticamente las reservas vencidas
            await _reservaRepository.EliminarReservasVencidas(
                _config.Datos.TiempoReservaMinutos);

            var reservas = await _reservaRepository.ObtenerTodas();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim().ToLower();

                reservas = reservas
                    .Where(r =>
                        r.Numero.ToLower().Contains(buscar) ||
                        r.Nombre.ToLower().Contains(buscar) ||
                        r.Celular.ToLower().Contains(buscar))
                    .ToList();
            }

            ViewBag.Buscar = buscar;

            int vendidos = reservas.Count(r => r.Vendido);
            int reservados = reservas.Count(r => !r.Vendido);
            int disponibles = 100 - vendidos - reservados;

            decimal valorBoleta = _config.Datos.ValorBoleta;

            var modelo = new AdminViewModel
            {
                Configuracion = _config.Datos,
                NumerosVendidos = _numeroService.Vendidos,
                Reservas = reservas,
                TotalNumeros = 100,
                Vendidos = vendidos,
                Reservados = reservados,
                Disponibles = disponibles,
                DineroRecaudado = vendidos * valorBoleta,
                DineroPendiente = reservados * valorBoleta,
                PorcentajeVendido = vendidos
            };

            return View(modelo);
        }

        // ===============================
        // NUEVA VISTA DE RESERVAS
        // ===============================
        public async Task<IActionResult> Reservas(string buscar = "")
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            await _reservaRepository.EliminarReservasVencidas(
                _config.Datos.TiempoReservaMinutos);

            var reservas = await _reservaRepository.ObtenerTodas();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim().ToLower();

                reservas = reservas
                    .Where(r =>
                        r.Numero.ToLower().Contains(buscar) ||
                        r.Nombre.ToLower().Contains(buscar) ||
                        r.Celular.ToLower().Contains(buscar))
                    .ToList();
            }

            ViewBag.Buscar = buscar;

            var modelo = new AdminViewModel
            {
                Configuracion = _config.Datos,
                NumerosVendidos = _numeroService.Vendidos,
                Reservas = reservas
            };

            return View(modelo);
        }

        [HttpPost]
public async Task<IActionResult> Guardar(AdminViewModel modelo)
{
    if (!EstaLogueado())
        return RedirectToAction("Index", "Login");

    await _configRepository.Guardar(modelo.Configuracion);

    await _config.Recargar();

    _numeroService.Vendidos =
        modelo.NumerosVendidos ?? new List<string>();

    TempData["Mensaje"] = "Configuración guardada correctamente.";

    return RedirectToAction(nameof(Index));
}

        [HttpPost]
        public async Task<IActionResult> MarcarComoVendido(string numero)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            await _reservaRepository.MarcarComoVendido(numero);

            if (!_numeroService.Vendidos.Contains(numero))
            {
                _numeroService.Vendidos.Add(numero);
            }

            return RedirectToAction(nameof(Reservas));
        }

        [HttpPost]
        public async Task<IActionResult> Liberar(string numero)
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            await _reservaRepository.Liberar(numero);

            return RedirectToAction(nameof(Reservas));
        }

        // ==========================================
        // INICIAR UNA NUEVA RIFA
        // ==========================================
       [HttpGet]
public async Task<IActionResult> NuevaRifa()
{
    if (!EstaLogueado())
        return RedirectToAction("Index", "Login");
// ==========================
// Generar reporte final
// ==========================

var pdf = _reporteService.GenerarReporteFinal(_config.Datos);

var carpeta = Path.Combine(
    Directory.GetCurrentDirectory(),
    "wwwroot",
    "Reportes");

if (!Directory.Exists(carpeta))
{
    Directory.CreateDirectory(carpeta);
}

var archivo = Path.Combine(
    carpeta,
    $"Reporte_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

System.IO.File.WriteAllBytes(archivo, pdf);
    // Borra clientes, reservas y pagos
    await _reservaRepository.IniciarNuevaRifa();

    // Limpia los números vendidos
    _numeroService.Vendidos.Clear();

    // Reinicia únicamente los datos de la rifa
    _config.Datos.NombreRifa = "";
    _config.Datos.Fecha = DateTime.Now.ToString("dd/MM/yyyy");
    _config.Datos.Hora = "";
    _config.Datos.Loteria = "";

    _config.Datos.Premio1 = 0;
    _config.Datos.Premio2 = 0;
    _config.Datos.Premio3 = 0;

    TempData["Mensaje"] = "✅ Nueva rifa iniciada correctamente.";

    return RedirectToAction(nameof(Index));
}

        [HttpGet]
        public async Task<IActionResult> ExportarExcel()
        {
            if (!EstaLogueado())
                return RedirectToAction("Index", "Login");

            var reservas = await _reservaRepository.ObtenerTodas();

            using var workbook = new XLWorkbook();

            var hoja = workbook.Worksheets.Add("Reservas");

            hoja.Cell(1, 1).Value = "Número";
            hoja.Cell(1, 2).Value = "Estado";
            hoja.Cell(1, 3).Value = "Cliente";
            hoja.Cell(1, 4).Value = "Celular";
            hoja.Cell(1, 5).Value = "Fecha";

            int fila = 2;

            foreach (var reserva in reservas.OrderBy(r => r.Numero))
            {
                hoja.Cell(fila, 1).Value = reserva.Numero;
                hoja.Cell(fila, 2).Value = reserva.Vendido ? "VENDIDO" : "RESERVADO";
                hoja.Cell(fila, 3).Value = reserva.Nombre;
                hoja.Cell(fila, 4).Value = reserva.Celular;
                hoja.Cell(fila, 5).Value = reserva.FechaReserva.ToString("dd/MM/yyyy HH:mm");

                fila++;
            }

            hoja.Columns().AdjustToContents();

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            stream.Position = 0;

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Reservas_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }
    }
}