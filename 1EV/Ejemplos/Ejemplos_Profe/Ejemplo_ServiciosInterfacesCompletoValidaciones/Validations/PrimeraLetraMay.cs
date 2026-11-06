using System.ComponentModel.DataAnnotations;

namespace Ejemplo_Servicios.Validations
{
    public class PrimeraLetraMay : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                string nombre = value.ToString();
                if (nombre.Length > 0 && char.IsUpper(nombre[0]))                
                    return ValidationResult.Success;                
                return new ValidationResult("La primera letra debe ser mayúscula");
                
            }
            return new ValidationResult("El campo es obligatorio");
        }
    
    }
}
