using AlquilerDePeliculas.Data;
using AlquilerDePeliculas.Models;

namespace AlquilerDePeliculas.Servicios
{
    public class RepositorioPeliculas
    {
        private PeliculasContext _context;
        public RepositorioPeliculas(PeliculasContext context)
        {
            _context = context;
        }

        public List<Pelicula> GetPeliculas()
        {
            return _context.Peliculas.ToList();
        }

        public Pelicula buscarPelicula(int id)
        {
            return _context.Peliculas.FirstOrDefault(p => p.Id == id);
        }
    }
}
