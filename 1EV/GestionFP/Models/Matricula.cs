using System.ComponentModel.DataAnnotations;

namespace GestionFP.Models
{
    public class Matricula : IValidatableObject
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un alumno.")]
        public int AlumnoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un ciclo.")]
        public int CicloId { get; set; }

        [Required(ErrorMessage = "El curso académico es obligatorio.")]
        [RegularExpression(@"^\d{4}/\d{4}$",
            ErrorMessage = "Utiliza el formato 2026/2027.")]
        public string CursoAcademico { get; set; }

        public DateOnly FechaMatricula { get; set; }
            = DateOnly.FromDateTime(DateTime.Today);

        public Modalidad Modalidad { get; set; }

        public EstadoMatricula Estado { get; set; }
            = EstadoMatricula.Activa;

        // IDs de los módulos que el alumno ha seleccionado.
        public List<int> ModulosIds { get; set; }
            = new List<int>();

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

            if (FechaMatricula == default)
            {
                yield return new ValidationResult(
                    "La fecha de matrícula es obligatoria.",
                    new[] { nameof(FechaMatricula) });
            }
            else if (FechaMatricula > hoy)
            {
                yield return new ValidationResult(
                    "La fecha de matrícula no puede ser futura.",
                    new[] { nameof(FechaMatricula) });
            }

            if (!string.IsNullOrWhiteSpace(CursoAcademico))
            {
                string[] cursos = CursoAcademico.Split('/');

                if (cursos.Length == 2 &&
                    int.TryParse(cursos[0], out int inicio) &&
                    int.TryParse(cursos[1], out int fin))
                {
                    if (fin != inicio + 1)
                    {
                        yield return new ValidationResult(
                            "Los años del curso académico deben ser consecutivos.",
                            new[] { nameof(CursoAcademico) });
                    }
                }
            }

            if (ModulosIds == null || ModulosIds.Count == 0)
            {
                yield return new ValidationResult(
                    "Debes seleccionar al menos un módulo.",
                    new[] { nameof(ModulosIds) });
            }
        }
    }
}
