using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerDePeliculas.Models
{
    [Table("InfoPeliculas")]
    public class InfoPelicula
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Director { get; set; }

        [StringLength(500)]
        public string? Sinopsis { get; set; }

        [StringLength(100)]
        public string? ActorPrincipal { get; set; }

        [StringLength(100)]
        public string? ActrizPrincipal { get; set; }

        // --- RELACIÓN CON PELÍCULA (1 a 1) ---
        public int PeliculaId { get; set; } // Clave foránea hacia Peliculas
        [ForeignKey("PeliculaId")]
        public Pelicula? Pelicula { get; set; } // Navegación de vuelta al padre
    }
}
