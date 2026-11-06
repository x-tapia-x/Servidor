using System.ComponentModel.DataAnnotations;
using Ejemplo_Servicios.Validations;

namespace Ejemplo_Servicios.Models
{
    public class Usuario : IValidatableObject

    {
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public String? Nickname { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
       
        public String? Name { get; set; }
        // [PrimeraLetraMay]

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        // [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]+$",
        //   ErrorMessage = "La {0} debe contener al menos una mayúscula, una minúscula, un número y un carácter especial (@$!%*?&)")]
        public String? Password { get; set; }
       
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [EmailAddress(ErrorMessage = "El campo {0} debe ser una dirección de correo electrónico válida")]
        public String? Email { get; set; }

       public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {          
            IEnumerable<ValidationResult> errores = new List<ValidationResult>();

            // 1. Validar Name
            if (!string.IsNullOrEmpty(Name) && !char.IsUpper(Name[0]))                 
                errores = errores.Append(new ValidationResult(
                    "La primera letra del nombre debe ser mayúscula",
                    new[] { nameof(Name) }
                ));                        

            // 2. Validar Password detalladamente
            if (!string.IsNullOrEmpty(Password))
            {
                if (!Password.Any(char.IsUpper))
                    errores = errores.Append(new ValidationResult(
                        "La contraseña debe contener al menos una letra mayúscula",
                        new[] { nameof(Password) }
                    ));

                if (!Password.Any(char.IsLower))
                    errores = errores.Append(new ValidationResult(
                        "La contraseña debe contener al menos una letra minúscula",
                        new[] { nameof(Password) }
                    ));

                if (!Password.Any(char.IsDigit))
                    errores = errores.Append(new ValidationResult(
                        "La contraseña debe contener al menos un número",
                        new[] { nameof(Password) }
                    ));

                if (!Password.Any(c => !char.IsLetterOrDigit(c)))
                    errores = errores.Append(new ValidationResult(
                        "La contraseña debe contener al menos un carácter especial",
                        new[] { nameof(Password) }
                    ));
            }

            return errores;
        }
    }
}
