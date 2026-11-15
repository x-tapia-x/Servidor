using Examen_Ejemplo.Models;
using Examen_Ejemplo.Servicios;

namespace Examen_Ejemplo.Interfaces
{
    public interface IFestivalService
    {
        List<EventoViewModel> ObtenerCatalogo();
        int getEntradasDisponibles(Evento e);

        public Dictionary<string, double> precios { get; set;  }

        public bool AgregarAsistente(Entrada entrada);

        public List<Entrada> ObtenerAsistentes();

        public List<EntradaViewModel> ObtenerEntradasPorDNI(string dni);
    }
}
