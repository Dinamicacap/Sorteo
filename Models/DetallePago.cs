using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaRifa.Models
{
    public class DetallePago
    {
        [Key]
        public int Id { get; set; }

        public int PagoId { get; set; }

        [ForeignKey("PagoId")]
        public Pago? Pago { get; set; }

        public int ReservaId { get; set; }

        public string Numero { get; set; } = "";

        public decimal Valor { get; set; }
    }
}