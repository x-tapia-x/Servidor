using Examen_Ejemplo2.Models;
using Examen_Ejemplo2.Servicios;

namespace Examen_Ejemplo2.Interfaces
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
