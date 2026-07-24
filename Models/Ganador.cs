using System.ComponentModel.DataAnnotations;

namespace SistemaRifa.Models
{
    public class Ganador
    {
        public int Id { get; set; }

        [Required]
        public string Premio { get; set; } = "";

        [Required]
        public string Numero { get; set; } = "";
        
        public string NumeroLoteria { get; set; } = "";

        public int ClienteId { get; set; }

        public string Nombre { get; set; } = "";

        public string Celular { get; set; } = "";

        public decimal ValorPremio { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}