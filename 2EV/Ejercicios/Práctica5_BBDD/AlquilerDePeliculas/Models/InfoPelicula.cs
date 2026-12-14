using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerDePeliculas.Models
{
    [Table("InfoPeliculas")]
    public class InfoPelicula : Pelicula
    {
        [Required(ErrorMessage = "El director es obligatorio")]
        [StringLength(150)]
        [Column("Director")]
        public string Director { get; set; } = string.Empty;

        [Column("Sinopsis")]
        public string? Sinopsis { get; set; }

        [StringLength(150)]
        [Column("ActorPrincipal")]
        public string? ActorPrincipal { get; set; }

        [StringLength(150)]
        [Column("ActrizPrincipal")]
        public string? ActrizPrincipal { get; set; }

        [StringLength(500)]
        [Column("Caratula")]
        public string? Caratula { get; set; }
    }
}