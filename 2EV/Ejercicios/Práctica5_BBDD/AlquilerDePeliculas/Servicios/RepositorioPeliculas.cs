using AlquilerDePeliculas.Data;
using AlquilerDePeliculas.Models;
using Microsoft.EntityFrameworkCore;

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
            return _context.Peliculas
            .Include(p => p.Genero) // Hace el JOIN con la tabla Generos
            .ToList();
        }

        public Pelicula buscarPelicula(int id)
        {
            var pelicula = _context.Peliculas
            .Include(p => p.Genero)        // Rellena pelicula.Genero
            .Include(p => p.InfoPelicula)  // Rellena pelicula.InfoPelicula
            .FirstOrDefault(p => p.Id == id);
            return pelicula;
        }

        public bool EliminarPelicula(int id)
        {
            var pelicula = _context.Peliculas.Find(id);
            if (pelicula != null)
            {
                _context.Peliculas.Remove(pelicula);
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
