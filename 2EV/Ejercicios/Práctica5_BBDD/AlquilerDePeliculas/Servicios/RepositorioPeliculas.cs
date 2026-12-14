using AlquilerDePeliculas.Data;
using AlquilerDePeliculas.Exceptions;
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
            return _context.Peliculas.ToList();
        }

        public List<InfoPelicula> GetInfoPeliculas()
        {
            return _context.InfoPeliculas.ToList();
        }

        public Pelicula buscarPelicula(int id)
        {
            var pelicula = _context.Peliculas.FirstOrDefault(p => p.Id == id);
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

        public bool ActualizarPrecioPelicula(ActualizarPrecioPeliculaViewModel modeloViewModel)
        {
            var pelicula = _context.Peliculas.Find(modeloViewModel.Id);
            if (pelicula != null)
            {
                if(modeloViewModel.Precio < 0)
                {
                    throw new ErrorPrecioExcepcion("El precio no puede ser negativo");
                }

                if (modeloViewModel.Precio == pelicula.Precio)
                {
                    throw new ErrorPrecioExcepcion("El precio no puede ser el mismo");
                }
                pelicula.Precio = modeloViewModel.Precio;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
