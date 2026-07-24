namespace SistemaRifa.Models
{
    public class Configuracion
    {
        public int Id { get; set; }

        public string NombreRifa { get; set; } = "";

        public string Fecha { get; set; } = "";

        public string Hora { get; set; } = "";

        public string Loteria { get; set; } = "";

        public decimal Premio1 { get; set; }

        public decimal Premio2 { get; set; }

        public decimal Premio3 { get; set; }

        public decimal ValorBoleta { get; set; }

        // Tiempo que una reserva permanece activa
        public int TiempoReservaMinutos { get; set; } = 30;

        //==================================
        // MEDIOS DE PAGO
        //==================================

        public string MedioPago1 { get; set; } = "Nequi";
        public string Cuenta1 { get; set; } = "";
        public string Titular1 { get; set; } = "";

        public string MedioPago2 { get; set; } = "Daviplata";
        public string Cuenta2 { get; set; } = "";
        public string Titular2 { get; set; } = "";

        public string MedioPago3 { get; set; } = "";
        public string Cuenta3 { get; set; } = "";
        public string Titular3 { get; set; } = "";

        public string MedioPago4 { get; set; } = "";
        public string Cuenta4 { get; set; } = "";
        public string Titular4 { get; set; } = "";
    }
}