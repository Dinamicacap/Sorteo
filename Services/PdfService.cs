using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SistemaRifa.Services
{
    public class PdfService
    {
        public byte[] GenerarComprobante(
            string nombreRifa,
            string cliente,
            string celular,
            List<string> numeros,
            decimal valor,
            string medioPago,
            string referencia,
            DateTime fecha)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .AlignCenter()
                        .Text(nombreRifa)
                        .FontSize(24)
                        .Bold();

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text("COMPROBANTE DE PAGO")
                            .FontSize(18)
                            .Bold();

                        col.Item().LineHorizontal(1);

                        col.Item().Text($"Cliente: {cliente}");
                        col.Item().Text($"Celular: {celular}");
                        col.Item().Text($"Fecha: {fecha:dd/MM/yyyy HH:mm}");

                        col.Item().LineHorizontal(1);

                        col.Item().Text("Números pagados:")
                            .Bold();

                        col.Item().Text(string.Join(" - ", numeros));

                        col.Item().LineHorizontal(1);

                        col.Item().Text($"Valor: {valor:C}");
                        col.Item().Text($"Medio de pago: {medioPago}");
                        col.Item().Text($"Referencia: {referencia}");

                        col.Item().LineHorizontal(1);

                        col.Item()
                            .AlignCenter()
                            .Text("🍀 ¡MUCHA SUERTE! 🍀")
                            .Bold()
                            .FontSize(18);
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("SistemaRifa");
                });
            }).GeneratePdf();
        }
    }
}