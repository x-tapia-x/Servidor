using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerDePeliculas.Models
{
    [Table("Generos")]
    public class Genero
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? Nombre { get; set; }

        // Propiedad de navegación: Un género tiene muchas películas
        public ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
    }
}
