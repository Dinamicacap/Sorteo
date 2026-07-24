using System.Collections.Generic;

namespace SistemaRifa.Models
{
    public class AdminViewModel
    {
        public Configuracion Configuracion { get; set; } = new();

        public List<string> NumerosVendidos { get; set; } = new();

        public List<Reserva> Reservas { get; set; } = new();

        // NUEVO
        public List<Cliente> Clientes { get; set; } = new();

        // DASHBOARD

        public int TotalNumeros { get; set; }

        public int Disponibles { get; set; }

        public int Reservados { get; set; }

        public int Vendidos { get; set; }

        public decimal DineroRecaudado { get; set; }

        public decimal DineroPendiente { get; set; }

        public int PorcentajeVendido { get; set; }
    }
}