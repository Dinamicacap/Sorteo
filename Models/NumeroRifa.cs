namespace SistemaRifa.Models
{
    public class NumeroRifa
    {
        public string Numero { get; set; } = "";

        public string Estado { get; set; } = "Disponible";
        // Disponible
        // Reservado
        // Vendido

        public string? NombreCliente { get; set; }

        public string? Celular { get; set; }

        public DateTime? FechaReserva { get; set; }
    }
}