using P3_Ejer_05.Models;

namespace P3_Ejer_05.Servicios
{
    public class RepositorioAlumnos
    {
        private List<Alumno> alumnos;

        public RepositorioAlumnos()
        {
            alumnos = new List<Alumno>()
            {
                new Alumno() { Dni = "12345678A", Nombre = "Giorgi", Apellidos = "Siradze", Telefono = "600111222", Curso = "DAW202727", Edad = "21" },
                new Alumno() { Dni = "23456789B", Nombre = "Edwin Alexander", Apellidos = "Sarmiento Cerda", Telefono = "611222333", Curso = "DAW202726", Edad = "22" },
                new Alumno() { Dni = "34567890C", Nombre = "Luis Enrique", Apellidos = "Cabrera Lora", Telefono = "622333444", Curso = "DAW202602", Edad = "22" },
                new Alumno() { Dni = "45678901D", Nombre = "Daniel", Apellidos = "Calatayud Ardila", Telefono = "633444555", Curso = "DAW202705", Edad = "19" },
                new Alumno() { Dni = "56789012E", Nombre = "David", Apellidos = "Calle Díaz", Telefono = "644555666", Curso = "DAW202604", Edad = "20" },
                new Alumno() { Dni = "67890123F", Nombre = "Alicia", Apellidos = "Diego Díaz", Telefono = "655666777", Curso = "DAW202731", Edad = "21" },
                new Alumno() { Dni = "78901234G", Nombre = "Bryan Isaac", Apellidos = "Espinoza Chispon", Telefono = "666777888", Curso = "DAW202711", Edad = "23" },
                new Alumno() { Dni = "89012345H", Nombre = "Sara Aelyn", Apellidos = "Garay Bocanegra", Telefono = "677888999", Curso = "DAW202713", Edad = "20" },
                new Alumno() { Dni = "90123456I", Nombre = "Carlos Alejandro", Apellidos = "Montaño Guzman", Telefono = "688999000", Curso = "DAW202721", Edad = "22" },
                new Alumno() { Dni = "01234567J", Nombre = "Aarón", Apellidos = "Morales Gómez", Telefono = "699000111", Curso = "DAW202732", Edad = "19" }
            };
        }

        public List<Alumno> GetAlumnos()
        {
            return alumnos;
        }
    }
}
