using System.ComponentModel.DataAnnotations;

namespace EjemploWeb4_BBDD_Cifrado.Models
{
    public class LogInViewModel
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La {0} debe tener almenos {1} caracteres")]
        public string? Password { get; set; }
    }
}
