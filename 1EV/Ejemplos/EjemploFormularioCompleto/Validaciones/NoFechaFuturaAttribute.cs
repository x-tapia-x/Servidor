using System.ComponentModel.DataAnnotations;

namespace EjemploFormularioCompleto.Validaciones
{
    public class NoFechaFuturaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // 1. Si viene vacío (null), dejamos que [Required] se encargue
            if (value == null)
                return ValidationResult.Success;

            // 2. Convertimos el valor recibido a DateOnly y sacamos la fecha de hoy
            DateOnly fecha = (DateOnly)value;
            DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

            // 3. Si la fecha es mayor que hoy, devolvemos el error
            if (fecha > hoy)
            {
                // Usa el ErrorMessage del atributo si lo pusiste en el modelo, o este mensaje por defecto
                return new ValidationResult("La fecha no puede ser futura");
            }

            // 4. Si es hoy o anterior, es válida
            return ValidationResult.Success;
        }
        /*
         public override bool IsValid(object? value)
        {
            if (value == null)
                return true;

            DateOnly fecha = (DateOnly)value;
            DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

            return fecha <= hoy;
        }
        */
    }
}
