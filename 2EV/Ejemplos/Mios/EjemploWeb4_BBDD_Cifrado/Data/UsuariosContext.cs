using Microsoft.EntityFrameworkCore;
using EjemploWeb4_BBDD_Cifrado.Models;

namespace EjemploWeb4_BBDD_Cifrado.Data
{
    public class UsuariosContext:DbContext
    {
        public UsuariosContext(DbContextOptions<UsuariosContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
