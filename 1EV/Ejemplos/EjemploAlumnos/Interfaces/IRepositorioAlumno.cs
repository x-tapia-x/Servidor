using EjemploAlumnos.Models;

namespace EjemploAlumnos.Interfaces
{
    public interface IRepositorioAlumno
    {
        void Añadir(Alumno alumno);

        List<Alumno> ObtenerTodos();
    }
}
