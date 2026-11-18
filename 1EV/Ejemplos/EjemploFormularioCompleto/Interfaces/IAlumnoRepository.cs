using EjemploFormularioCompleto.Models;

namespace EjemploFormularioCompleto.Interfaces
{
    public interface IAlumnoRepository
    {
        List<Alumno> ObtenerTodos();

        Alumno? ObtenerPorId(int id);

        Alumno Agregar(Alumno alumno);

        bool Actualizar(Alumno alumno);

        bool Eliminar(int id);
    }
}
