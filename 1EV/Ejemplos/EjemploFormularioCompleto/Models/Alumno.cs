using EjemploFormularioCompleto.Validaciones;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EjemploFormularioCompleto.Models
{
    public class Alumno
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El {0} es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El {0} debe tener entre 3 y 50 caracteres")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El {0} es obligatorio")]
        [EmailAddress(ErrorMessage = "El {0} no tiene un formato válido")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "El {0} es obligatorio")]
        public string? Curso { get; set; }

        [Range(0, 10, ErrorMessage = "La {0} debe estar entre 0 y 10")]
        public double Nota { get; set; }

        [Required(ErrorMessage = "La {0} es obligatoria")]
        [NoFechaFutura]
        public DateOnly? FechaNacimiento { get; set; }

        // VALIDACIÓN A NIVEL DE CLASE
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            List<ValidationResult> errores = new List<ValidationResult>();

            if (FechaNacimiento != null)
            {
                // Sacamos la fecha completa de hoy (día, mes y año)
                DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

                // 1. Primero restamos solo los años (sin mirar todavía si ya pasó su cumpleaños este año)
                // Ejemplo: si hoy es 17/11/2026 y nació el 25/12/2010 -> 2026 - 2010 = 16
                int edad = hoy.Year - FechaNacimiento.Value.Year;

                // 2. Aquí es donde comprobamos los MESES y los DÍAS:
                // hoy.AddYears(-edad) retrocede "edad" años manteniendo el mes y el día de hoy (17/11/2010).
                // Si su fecha de nacimiento (25/12/2010) es mayor que esa fecha (17/11/2010),
                // significa que su mes o día de cumpleaños aún no ha llegado este año.
                if (FechaNacimiento.Value > hoy.AddYears(-edad))
                {
                    // Como todavía no ha cumplido años este año, le restamos 1 (pasa de 16 a 15)
                    edad--;
                }

                // 3. Comprobamos la edad real ya ajustada por día, mes y año
                if (edad < 16)
                {
                    errores.Add(new ValidationResult(
                        "El alumno debe tener al menos 16 años",
                        new[] { nameof(FechaNacimiento) }
                    ));
                }
            }

            return errores;
        }
    }
}
