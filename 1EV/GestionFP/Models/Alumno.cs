using System.ComponentModel.DataAnnotations;

namespace GestionFP.Models
{
    public class Alumno
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100, ErrorMessage = "Los apellidos no pueden superar los 100 caracteres.")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [RegularExpression(@"^\d{8}[A-Za-z]$",
            ErrorMessage = "El DNI debe tener 8 números y una letra.")]
        public string DNI { get; set; }

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Introduce un email válido.")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Introduce un teléfono válido.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateOnly FechaNacimiento { get; set; }

        [StringLength(150)]
        public string Direccion { get; set; }

        public bool TieneBeca { get; set; }

        // Propiedad calculada: no se introduce en el formulario.
        public string NombreCompleto
        {
            get { return Nombre + " " + Apellidos; }
        }

        // Edad calculada a partir de la fecha de nacimiento.
        public int Edad
        {
            get
            {
                DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

                int edad = hoy.Year - FechaNacimiento.Year;

                if (FechaNacimiento > hoy.AddYears(-edad))
                {
                    edad--;
                }

                return edad;
            }
        }

        // Validación personalizada.
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

            if (FechaNacimiento >= hoy)
            {
                yield return new ValidationResult(
                    "La fecha de nacimiento debe ser anterior a hoy.",
                    new[] { nameof(FechaNacimiento) });
            }
        }
    }
}
