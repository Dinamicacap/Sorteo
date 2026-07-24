using System.ComponentModel.DataAnnotations;

namespace SistemaRifa.Models
{
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        // NUEVO
        public int ClienteId { get; set; }

        public string Numero { get; set; } = "";

        // Estos se mantienen temporalmente
        public string Nombre { get; set; } = "";

        public string Celular { get; set; } = "";

        public DateTime FechaReserva { get; set; }

        public bool Vendido { get; set; }

        public bool Pagado { get; set; } = false;

        public string Estado { get; set; } = "Reservado";
    }
}