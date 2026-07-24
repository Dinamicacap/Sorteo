using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaRifa.Data;
using SistemaRifa.Models;

namespace SistemaRifa.Services
{
    public class ReporteService
    {
        private readonly ApplicationDbContext _context;

        public ReporteService(ApplicationDbContext context)
        {
            _context = context;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GenerarReporteFinal(Configuracion config)
        {
            int clientes = _context.Clientes.Count();

            int reservados = _context.Reservas.Count(r => !r.Vendido);

            int vendidos = _context.Reservas.Count(r => r.Vendido);

            decimal totalRecaudado = _context.Pagos.Sum(p => (decimal?)p.Valor) ?? 0;

            decimal pendiente = reservados * config.ValorBoleta;

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("REPORTE FINAL DE LA RIFA")
                            .FontSize(24)
                            .Bold()
                            .FontColor(Colors.Blue.Darken2);

                        col.Item().Text(config.NombreRifa)
                            .FontSize(18);

                        col.Item().Text($"Fecha del reporte: {DateTime.Now:dd/MM/yyyy HH:mm}");
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().LineHorizontal(1);

                        col.Item().Text($"Rifa: {config.NombreRifa}");

                        col.Item().Text($"Fecha del sorteo: {config.Fecha}");

                        col.Item().Text($"Hora: {config.Hora}");

                        col.Item().Text($"Lotería: {config.Loteria}");

                        col.Item().Text($"Valor boleta: ${config.ValorBoleta:N0}");

                        col.Item().LineHorizontal(1);

                        col.Item().Text("ESTADÍSTICAS")
                            .Bold()
                            .FontSize(16);

                        col.Item().Text($"Clientes registrados: {clientes}");

                        col.Item().Text($"Boletas vendidas: {vendidos}");

                        col.Item().Text($"Boletas reservadas: {reservados}");

                        col.Item().Text($"Dinero recaudado: ${totalRecaudado:N0}");

                        col.Item().Text($"Dinero pendiente: ${pendiente:N0}");

                        col.Item().LineHorizontal(1);

                        col.Item().Text("PREMIOS")
                            .Bold();

                        col.Item().Text($"Primer Premio : ${config.Premio1:N0}");

                        col.Item().Text($"Segundo Premio : ${config.Premio2:N0}");

                        col.Item().Text($"Tercer Premio : ${config.Premio3:N0}");

                        col.Item().LineHorizontal(1);

                        col.Item()
                            .AlignCenter()
                            .Text("SistemaRifa")
                            .Bold();
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Reporte generado automáticamente");
                });
            }).GeneratePdf();
        }
    }
}