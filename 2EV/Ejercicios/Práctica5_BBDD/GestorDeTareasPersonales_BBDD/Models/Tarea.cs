using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestorDeTareasPersonales_BBDD.Models
{
    [Table("Tareas")]
    public class Tarea : IValidatableObject // A nivel de clase, implementamos IValidatableObject para validaciones personalizadas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [Column("Titulo")]
        [StringLength(80, MinimumLength = 5, ErrorMessage = "El {0} debe tener entre {2} y {1} caracteres")]
        public string? Titulo { get; set; }

        /*[Required(ErrorMessage = "El campo {0} es obligatorio")]*/
        [Column("Descripcion")]
        [StringLength(80, MinimumLength = 10, ErrorMessage = "El {0} debe tener entre {2} y {1} caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [FechaFutura(ErrorMessage = "La {0} debe ser mayor que hoy")]
        public DateTime FechaApertura { get; set; }


        [Column("FechaLimite")]
        public DateTime FechaLimite { get; set; }

        [Column("Completada")]
        public bool Completada { get; set; }


        // Validación a nivel de clase
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var errores = new List<ValidationResult>();

            if (FechaLimite <= FechaApertura)
            {
                errores.Add(new ValidationResult(
                    "La fecha límite debe ser posterior a la fecha de apertura.",
                    new[] { nameof(FechaLimite) }
                ));
            }

            return errores;
        }
    }

    public class FechaFuturaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime fecha && fecha.Date <= DateTime.Today)
            {
                return new ValidationResult(ErrorMessage ?? "La fecha debe ser posterior a hoy.");
            }
            return ValidationResult.Success;
        }
    }
}
