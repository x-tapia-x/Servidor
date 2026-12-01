using Microsoft.EntityFrameworkCore;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Models;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Data
{
    public class UsuariosContext:DbContext
    {
        public UsuariosContext(DbContextOptions<UsuariosContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
