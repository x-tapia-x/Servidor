using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerDePeliculas.Models
{
    [Table("InfoPeliculas")]
    public class InfoPelicula
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El director es obligatorio")]
        [StringLength(100)]
        [Column("Director")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "La sinopsis es obligatoria")]
        [StringLength(500)]
        [Column("Sinopsis")]
        public string Sinopsis { get; set; } = string.Empty;

        [Required(ErrorMessage = "El actor principal es obligatorio")]
        [StringLength(100)]
        [Column("ActorPrincipal")]
        public string ActorPrincipal { get; set; } = string.Empty;

        [Required(ErrorMessage = "La actriz principal es obligatoria")]
        [StringLength(100)]
        [Column("ActrizPrincipal")]
        public string ActrizPrincipal { get; set; } = string.Empty;

        [Column("Caratula")]
        public string? Caratula { get; set; }

        [Column("PeliculaId")]
        public int PeliculaId { get; set; }

        [ForeignKey("PeliculaId")]
        public Pelicula? Pelicula { get; set; }
    }
}
