using System.ComponentModel.DataAnnotations;

namespace Examen_Ejemplo2.Models
{
    public class Entrada
    {
        [Required(ErrorMessage = "El DNI es obligatorio.")]
        [RegularExpression(@"^\d{8}[A-Z]$", ErrorMessage = "El DNI debe tener 8 dígitos seguidos de una letra mayúscula.")]
        public string? DNI { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "La edad es obligatoria.")]
        [Range(18, int.MaxValue, ErrorMessage = "La edad debe ser mayor o igual a 18.")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El tipo de entrada es obligatorio.")]
        public string? TipoEntrada { get; set; }

        [Required(ErrorMessage = "El ID del evento es obligatorio.")]
        public int IdEvento { get; set; }
    }
}
