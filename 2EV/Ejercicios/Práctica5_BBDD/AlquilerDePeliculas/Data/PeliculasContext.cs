using Microsoft.EntityFrameworkCore;
using AlquilerDePeliculas.Models;

namespace AlquilerDePeliculas.Data
{
    public class PeliculasContext : DbContext
    {
        public PeliculasContext(DbContextOptions<PeliculasContext> options) : base(options)
        {
        }

        // Cada DbSet equivale a UNA tabla real en la base de datos:
        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Genero> Generos { get; set; }
        public DbSet<InfoPelicula> InfoPeliculas { get; set; }
    }
}