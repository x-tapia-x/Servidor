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

        public void Anyadir(Usuario usuario)
        {
            usuarios.Add(usuario);
        }

        public Usuario GetUsuario(int id)
        {
            return usuarios[id-1];
        }

        public Usuario GetUsuario(string email)
        {
            foreach (var u in usuarios)
            {
                if (u.Email == email)
                {
                    return u;
                }
            }
            return null;
            // return usuarios.FirstOrDefault(u => u.Email == email);)
        }

        public void Eliminar(Usuario usuario)
        {
            usuarios.Remove(usuario);
        }

    }
}
