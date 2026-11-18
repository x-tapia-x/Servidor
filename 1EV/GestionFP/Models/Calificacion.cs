using System.ComponentModel.DataAnnotations;

namespace GestionFP.Models
{
    public class Calificacion : IValidatableObject
    {
        public int Id { get; set; }

        public int MatriculaId { get; set; }

        public int ModuloId { get; set; }

        [Range(typeof(decimal), "0", "10",
            ErrorMessage = "La nota debe estar entre 0 y 10.")]
        public decimal Nota { get; set; }

        public DateOnly FechaEvaluacion { get; set; }
            = DateOnly.FromDateTime(DateTime.Today);

        // Propiedad calculada.
        public bool Aprobado
        {
            get { return Nota >= 5; }
        }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

            if (FechaEvaluacion == default)
            {
                yield return new ValidationResult(
                    "La fecha de evaluación es obligatoria.",
                    new[] { nameof(FechaEvaluacion) });
            }
            else if (FechaEvaluacion > hoy)
            {
                yield return new ValidationResult(
                    "La fecha de evaluación no puede ser futura.",
                    new[] { nameof(FechaEvaluacion) });
            }
        }
    }
}
