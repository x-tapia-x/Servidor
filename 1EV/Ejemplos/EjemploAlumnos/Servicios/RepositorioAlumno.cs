using EjemploAlumnos.Models;
using EjemploAlumnos.Interfaces;

namespace EjemploAlumnos.Servicios
{
    public class RepositorioAlumno : IRepositorioAlumno
    {

        private List<Alumno> alumnos = new List<Alumno>();

        public void Añadir(Alumno alumno)
        {
            alumno.Id = alumnos.Count + 1;

            alumnos.Add(alumno);
        }

        public List<Alumno> ObtenerTodos()
        {
            return alumnos;
        }
    }
}
