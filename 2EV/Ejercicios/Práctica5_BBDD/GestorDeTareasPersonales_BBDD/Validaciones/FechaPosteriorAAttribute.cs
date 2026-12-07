/*
using System.ComponentModel.DataAnnotations;

public class FechaPosteriorAAttribute : ValidationAttribute
{
    private readonly string _propiedadFechaInicio;

    public FechaPosteriorAAttribute(string propiedadFechaInicio)
    {
        _propiedadFechaInicio = propiedadFechaInicio;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Si FechaLimite no es DateTime, dejamos que [Required] u otro atributo lo gestione
        if (value is not DateTime fechaLimite)
            return ValidationResult.Success;

        // Buscamos la propiedad FechaCreacion en el objeto
        var propiedadInicio = validationContext.ObjectType.GetProperty(_propiedadFechaInicio);
        if (propiedadInicio == null)
            return new ValidationResult($"Propiedad desconocida: {_propiedadFechaInicio}");

        var valorInicio = propiedadInicio.GetValue(validationContext.ObjectInstance);

        if (valorInicio is DateTime fechaCreacion && fechaLimite <= fechaCreacion)
        {
            return new ValidationResult(
                ErrorMessage ?? $"La {validationContext.DisplayName} debe ser posterior a {_propiedadFechaInicio}.",
                new[] { validationContext.MemberName! }
            );
        }

        return ValidationResult.Success;
    }
}
*/