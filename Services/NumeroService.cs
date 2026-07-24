using SistemaRifa.Models;

namespace SistemaRifa.Services
{
    public class NumeroService
    {
        public List<string> Vendidos { get; set; } = new();

        public List<string> Reservados { get; set; } = new();
    }
}