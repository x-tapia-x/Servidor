using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [Column("NickName")]
        [StringLength(80, ErrorMessage = "El {0} no puede superar los {1} caracteres")]
        public string Nickname { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [Column("Name")]
        [StringLength(100, ErrorMessage = "El {0} no puede superar los {1} caracteres")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [Column("Password")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La {0} debe tener entre {2} y {1} caracteres")]
        // [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del {0} no es válido")]
        [StringLength(150)]
        [Column("Email")]
        public string Email { get; set; } = string.Empty;
    }
}
