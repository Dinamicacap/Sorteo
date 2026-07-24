using SistemaRifa.Data.Repositories;
using SistemaRifa.Models;

namespace SistemaRifa.Services
{
    public class ConfiguracionService
    {
        private readonly ConfiguracionRepository _repository;

        public Configuracion Datos { get; private set; } = new();

        public ConfiguracionService(ConfiguracionRepository repository)
        {
            _repository = repository;

            // Carga la configuración desde la base de datos
            Datos = _repository.Obtener().Result;
        }

        public async Task Recargar()
        {
            Datos = await _repository.Obtener();
        }
    }
}