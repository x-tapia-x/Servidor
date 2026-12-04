using Microsoft.EntityFrameworkCore;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Models;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Data
{
    public class UsuariosContext:DbContext
    {
        public UsuariosContext(DbContextOptions<UsuariosContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
