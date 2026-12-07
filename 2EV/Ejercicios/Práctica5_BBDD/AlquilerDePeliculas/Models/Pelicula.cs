namespace AlquilerDePeliculas.Models
{
    public class Pelicula
    {
        public int id { get; set; }
        public string? titulo { get; set; }
        public DateOnly fecha_estreno { get; set; }
        public int genero_id { get; set; }
        public double precio { get; set; }
    }
}
