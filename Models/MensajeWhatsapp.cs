namespace SistemaRifa.Models
{
    public class MensajeWhatsapp
    {
        public int Id { get; set; }

        public string Mensaje { get; set; } = "";

        public string Nequi { get; set; } = "";

        public string TitularNequi { get; set; } = "";

        public string Daviplata { get; set; } = "";

        public string TitularDaviplata { get; set; } = "";

        public string Llave { get; set; } = "";

        public string TitularLlave { get; set; } = "";
        
        public string WhatsappAdministrador { get; set; } = "";
    }
}