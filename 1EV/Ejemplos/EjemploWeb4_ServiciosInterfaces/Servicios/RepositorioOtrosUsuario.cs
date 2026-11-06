using EjemploWeb4_ServiciosValidaciones.Interfaces;
using EjemploWeb4_ServiciosValidaciones.Models;
namespace EjemploWeb4_ServiciosValidaciones.Servicios;

public class RepositorioOtrosUsuario : IRepositorioUsu
{
    List<Usuario> l;
    public List<Usuario> GetUsuarios()
    {
        return new List<Usuario>()
        {
            new Usuario()
            {
                Nickname="maria",
                Name = "María López",
                Password = "password3",
                Email = "maria@gmail.com"
            },
            new Usuario()
            {
                Nickname="pepe",
                Name = "José Sanz",
                Password = "password4",
                Email = "pepe@gmail.com"
            }
        };
    }

    public Usuario GetUsuario()
    {
        return new Usuario()
        {
            Nickname = "maria",
            Name = "María López",
            Password = "password3",
            Email = "maria@gmail.com"
        };
    }

    public Usuario GetFirst()
    {
        return new Usuario()
        {
            Nickname = "maria",
            Name = "María López",
            Password = "password3",
            Email = "maria@gmail.com"
        };
    }

    public Tutor GetTutor()
    {
        return new Tutor()
        {
            Name = "Rosa",
            Email = "DAW2"
        };
    }
}
