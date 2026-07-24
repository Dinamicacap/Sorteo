using System.ComponentModel.DataAnnotations;

namespace SistemaRifa.Models
{
    public class MedioPago
    {
        public int Id { get; set; }

        [Required]
        public string Tipo { get; set; } = "";

        [Required]
        public string Nombre { get; set; } = "";

        public string TipoCuenta { get; set; } = "";

        [Required]
        public string Numero { get; set; } = "";

        public string Titular { get; set; } = "";

        public bool Activo { get; set; } = true;
    }
}