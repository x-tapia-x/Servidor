using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Interfaces;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Models;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Servicios;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Servicios
{
    public class RepositorioUsuarios : IRepositorioUsu
    {
        private List<Usuario> usuarios;
        private Tutor t;

        public RepositorioUsuarios()
        {
            usuarios = new List<Usuario>()
            {
                 new Usuario()
                {                    Nickname = "rosaro",
                    Name = "Rosa Rodriguez",
                    Password = "passwrosa",
                    Email = "rosa@gmail.com"

                },
                new Usuario()
                {
                    Nickname = "juanito",
                    Name = "Juan Pérez",
                    Password = "passwjuan",
                    Email = "juan@gmail.com"

                }
            };
            t = new Tutor()
            {
                Name = "Rosa",
                Email = "DAW2"
            };

        }

        public List<Usuario> GetUsuarios()
        {
            return usuarios;
        }

        public Tutor GetTutor()
        {
            return t;
        }

        public Usuario GetFirst()
        {
            return usuarios[0];
        }

    }
}
