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
        [StringLength(50)]
        [Column("Genero")] // Mapea la propiedad 'Nombre' a la columna 'Genero' de la BD
        public string Nombre { get; set; } = string.Empty;

        public ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
    }
}
