using Microsoft.EntityFrameworkCore;
using GestorDeTareasPersonales_BBDD.Models;

namespace GestorDeTareasPersonales_BBDD.Data
{
    public class TareasContext : DbContext
    {
        public TareasContext(DbContextOptions<TareasContext> options) : base(options)
        {
        }

        public DbSet<Tarea> Tareas { get; set; }
    }
}
