using Microsoft.EntityFrameworkCore;
using GestorDeTareasPersonales_PorClase.Models;

namespace GestorDeTareasPersonales_PorClase.Data
{
    public class TareasContext : DbContext
    {
        public TareasContext(DbContextOptions<TareasContext> options) : base(options)
        {
        }

        public DbSet<Tarea> Tareas { get; set; }
    }
}
