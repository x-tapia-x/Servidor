using GestorDeTareasPersonales_PorAtributos.Models;

namespace GestorDeTareasPersonales_PorAtributos.Servicios
{
    public class RepositorioTareas
    {
        private List<Tarea> tareas;

        public RepositorioTareas()
        {
            tareas = new List<Tarea>()
            {
                new Tarea()
                {
                    Id = 1,
                    Titulo = "Comprar suministros de oficina",
                    Descripcion = "Comprar folios A4, bolígrafos azules, carpetas clasificadoras y tóner.",
                    FechaApertura = new DateTime(2026, 10, 20),
                    FechaLimite = new DateTime(2026, 10, 25),
                    Completada = false
                },
                new Tarea()
                {
                    Id = 2,
                    Titulo = "Renovar DNI y Pasaporte",
                    Descripcion = "Pedir cita previa en la comisaría y llevar fotos de carnet recientes.",
                    FechaApertura = new DateTime(2026, 10, 10),
                    FechaLimite = new DateTime(2026, 10, 18),
                    Completada = true
                },
                new Tarea()
                {
                    Id = 3,
                    Titulo = "Revisión anual del coche",
                    Descripcion = "Llevar el vehículo al taller para cambio de aceite, filtros y revisión de frenos.",
                    FechaApertura = new DateTime(2026, 10, 15),
                    FechaLimite = new DateTime(2026, 10, 30),
                    Completada = false
                },
                new Tarea()
                {
                    Id = 4,
                    Titulo = "Preparar presentación del proyecto Web",
                    Descripcion = "Diseñar las diapositivas sobre la arquitectura MVC y la capa de servicios.",
                    FechaApertura = new DateTime(2026, 10, 1),
                    FechaLimite = new DateTime(2026, 10, 12),
                    Completada = true
                },
                new Tarea()
                {
                    Id = 5,
                    Titulo = "Planificar rutina de ejercicios",
                    Descripcion = "Organizar la tabla de entrenamientos de fuerza y cardio para las próximas semanas.",
                    FechaApertura = DateTime.Now,
                    FechaLimite = DateTime.Now.AddDays(7),
                    Completada = false
                }
            };
        }

        public List<Tarea> GetTareas()
        {
            return tareas;
        }

        public void CambiarEstado(int id)
        {
            // Buscamos la tarea que coincida con el Id recibido
            var tarea = tareas.FirstOrDefault(t => t.Id == id);

            if (tarea != null)
            {
                // Si estaba en false pasa a true, y viceversa
                tarea.Completada = !tarea.Completada;
            }
        }
    }
}
