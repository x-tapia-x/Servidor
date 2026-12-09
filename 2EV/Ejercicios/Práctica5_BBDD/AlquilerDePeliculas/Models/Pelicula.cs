using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlquilerDePeliculas.Models
{
    [Table("Peliculas")]
    public class Pelicula
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100)]
        [Column("Titulo")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de estreno es obligatoria")]
        [DataType(DataType.Date)]
        [Column("FechaEstreno")]
        public DateTime FechaEstreno { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Column("Precio", TypeName = "decimal(10, 2)")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un género")]
        [Column("GeneroId")]
        public int GeneroId { get; set; }

        [ForeignKey("GeneroId")]
        public Genero? Genero { get; set; }

        public InfoPelicula? InfoPelicula { get; set; }
    }
}
