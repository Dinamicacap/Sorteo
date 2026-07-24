using System.ComponentModel.DataAnnotations;

namespace SistemaRifa.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Nombre { get; set; } = "";

        [Required]
        [MaxLength(20)]
        public string Celular { get; set; } = "";

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}