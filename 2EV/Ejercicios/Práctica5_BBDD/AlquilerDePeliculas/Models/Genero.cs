using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerDePeliculas.Models
{
    [Table("Generos")]
    public class Genero
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El género es obligatorio")]
        [StringLength(100)]
        [Column("Genero")]
        public string Nombre { get; set; } = string.Empty;
    }
}