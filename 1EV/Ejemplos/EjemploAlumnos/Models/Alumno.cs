using System.ComponentModel.DataAnnotations;

namespace EjemploAlumnos.Models
{
    public class Alumno
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar un turno")]
        public string Turno { get; set; } = string.Empty;

        public string? Beca { get; set; }

        [Required(ErrorMessage = "Debes seleccionar alguna asignatura")]
        [MinLength(1, ErrorMessage = "Debes seleccionar al menos una asignatura")]
        public string[]? Asignaturas { get; set; }
    }
}
