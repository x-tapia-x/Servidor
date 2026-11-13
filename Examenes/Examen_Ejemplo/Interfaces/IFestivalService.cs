using Examen_Ejemplo.Models;
using Examen_Ejemplo.Serevicios;

namespace Examen_Ejemplo.Interfaces
{
    public interface IFestivalService
    {
        List<EventoViewModel> ObtenerCatalogo();
        int getEntradasDisponibles(Evento e);
    }
}
