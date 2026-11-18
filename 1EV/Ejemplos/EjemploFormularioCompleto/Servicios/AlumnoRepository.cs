using EjemploFormularioCompleto.Models;

namespace EjemploFormularioCompleto.Servicios
{
    public class AlumnoRepository
    {
        private readonly Dictionary<int, Alumno> alumnos = new();

        private int siguienteId = 1;

        public AlumnoRepository()
        {
            alumnos.Add(1, new Alumno
            {
                Id = 1,
                Nombre = "Ana García",
                Email = "ana@gmail.com",
                Curso = "C#",
                Nota = 8,
                FechaNacimiento = new DateOnly(2003, 5, 10)
            });

            alumnos.Add(2, new Alumno
            {
                Id = 2,
                Nombre = "Luis Pérez",
                Email = "luis@gmail.com",
                Curso = "Java",
                Nota = 6,
                FechaNacimiento = new DateOnly(2002, 8, 15)
            });

            alumnos.Add(3, new Alumno
            {
                Id = 3,
                Nombre = "Marta López",
                Email = "marta@gmail.com",
                Curso = "C#",
                Nota = 9,
                FechaNacimiento = new DateOnly(2001, 3, 20)
            });

            siguienteId = 4;
        }

        public List<Alumno> ObtenerTodos()
        {
            return alumnos.Values.ToList();
        }

        public Alumno? ObtenerPorId(int id)
        {
            return alumnos.GetValueOrDefault(id);
        }

        public Alumno Agregar(Alumno alumno)
        {
            alumno.Id = siguienteId++;

            alumnos.Add(alumno.Id, alumno);

            return alumno;
        }

        public bool Actualizar(Alumno alumno)
        {
            if (!alumnos.ContainsKey(alumno.Id))
                return false;

            alumnos[alumno.Id] = alumno;

            return true;
        }

        public bool Eliminar(int id)
        {
            return alumnos.Remove(id);
        }
    }
}
