using GestorDeTareasPersonales_PorClase.Models;
using GestorDeTareasPersonales_PorClase.Data;

namespace GestorDeTareasPersonales_PorClase.Servicios
{
    public class RepositorioTareas
    {

        private TareasContext _context;

        public RepositorioTareas(TareasContext context)
        {
            _context = context;
        }

        public List<Tarea> GetTareas()
        {
            return _context.Tareas.ToList();
        }

        public void CambiarEstado(int id)
        {
            // Buscamos la tarea que coincida con el Id recibido
            var tarea = _context.Tareas.FirstOrDefault(t => t.Id == id);

            if (tarea != null)
            {
                // Si estaba en false pasa a true, y viceversa
                tarea.Completada = !tarea.Completada;
            }
        }
    }
}
