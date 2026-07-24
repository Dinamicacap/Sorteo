namespace SistemaRifa.Models
{
    public class NumeroAdmin
    {
        public string Numero { get; set; } = "";

        public string Estado { get; set; } = "Disponible";

        public string Nombre { get; set; } = "";

        public string Celular { get; set; } = "";

        public DateTime? Fecha { get; set; }
    }
}