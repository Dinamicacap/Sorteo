using System.ComponentModel.DataAnnotations;

namespace SistemaRifa.Models
{
    public class ConfiguracionPago
    {
        public int Id { get; set; }

        [Display(Name="Banco 1")]
        public string Banco1 { get; set; } = "";

        public string TipoCuenta1 { get; set; } = "";

        public string Cuenta1 { get; set; } = "";

        public string Titular1 { get; set; } = "";

        //-------------------------------------

        public string Banco2 { get; set; } = "";

        public string TipoCuenta2 { get; set; } = "";

        public string Cuenta2 { get; set; } = "";

        public string Titular2 { get; set; } = "";

        //-------------------------------------

        public string Banco3 { get; set; } = "";

        public string TipoCuenta3 { get; set; } = "";

        public string Cuenta3 { get; set; } = "";

        public string Titular3 { get; set; } = "";
    }
}