using System.ComponentModel.DataAnnotations;

namespace SistemaRifa.Models
{
    public class Pago
    {
        [Key]
        public int Id { get; set; }

        public int ClienteId { get; set; }

        [Required]
        public decimal Valor { get; set; }

        public DateTime FechaPago { get; set; }

        // Nequi, Daviplata, Llave, Transferencia, Efectivo...
        [Required]
        [MaxLength(50)]
        public string MedioPago { get; set; } = "";

        // Número de comprobante o referencia
        [MaxLength(100)]
        public string Referencia { get; set; } = "";

        // Observaciones adicionales
        [MaxLength(250)]
        public string Observacion { get; set; } = "";
    }
}