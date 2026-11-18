using System.ComponentModel.DataAnnotations;

namespace EjemploFormularioValidaciones_2.Validaciones
{
    public class PrimeraMayusculaAttribute: ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            // 1. Si es null o texto vacío (""), lo da por válido (Success) para no pisar a [Required]
            //    y para evitar que value.ToString()[0] lance error por intentar leer la posición 0 de un texto vacío.
            if (value == null || string.IsNullOrEmpty(value.ToString()))
                return ValidationResult.Success;

            // 2. Convierte el valor a string, coge el primer carácter ([0]) y lo vuelve a pasar a string
            string primeraLeta = value.ToString()[0].ToString();

            // 3. Compara esa primera letra con su versión en mayúscula.
            //    Si son distintas (ej. "l" != "L"), devuelve el error de validación.
            if (primeraLeta != primeraLeta.ToUpper())
                return new ValidationResult("La primera en mayúsculas");

            // 4. Si llegó hasta aquí, es válida
            return ValidationResult.Success;
        }
    }
}
