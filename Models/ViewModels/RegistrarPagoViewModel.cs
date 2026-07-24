using SistemaRifa.Models;

namespace SistemaRifa.Models.ViewModels
{
    public class RegistrarPagoViewModel
    {
        public int ClienteId { get; set; }

        public decimal Valor { get; set; }

        // Valor de una boleta
        public decimal ValorBoleta { get; set; }

        // Medio de pago
        public string MedioPago { get; set; } = "";

        // Número de referencia
        public string Referencia { get; set; } = "";

        // Observaciones
        public string Observacion { get; set; } = "";

        // IDs seleccionados
        public List<int> ReservasSeleccionadas { get; set; } = new();

        // Todas las reservas
        public List<int> TodasLasReservas { get; set; } = new();

        // Reservas del cliente
        public List<Reserva> Reservas { get; set; } = new();
    }
}