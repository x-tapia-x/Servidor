using Examen_Ejemplo2.Models;
using Examen_Ejemplo2.Servicios;

namespace Examen_Ejemplo2.Interfaces
{
    public interface IFestivalService
    {
        public List<EventoViewModel> ObtenerCatalogo();
        public List<EventoViewModel> ObtenerCatalogoActual();

        public List<EventoViewModel> ObtenerCatalogoEntreFechas(DateTime fechaDesde, DateTime fechaHasta);
        public int getEntradasDisponibles(Evento e);

        public bool AgregarAsistente(Entrada entrada);

        public List<Entrada> ObtenerAsistentes();

        public List<EntradaViewModel> ObtenerEntradasPorDNI(string dni);
    }
}
