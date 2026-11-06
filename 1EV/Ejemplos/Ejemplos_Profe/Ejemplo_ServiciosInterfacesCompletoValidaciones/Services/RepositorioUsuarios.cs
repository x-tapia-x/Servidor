using Ejemplo_Servicios.Models;
using Ejemplo_Servicios.Interfaces;

namespace Ejemplo_Servicios.Services
{
    public class RepositorioUsuarios:IRepositorioUsu
    {
        private List<Models.Usuario> usuarios;
        public RepositorioUsuarios()
        {
            usuarios = new List<Models.Usuario>()
            {
                new Usuario()
                {
                    Nickname = "rosaro",
                    Name = "Rosa Rodríguez",
                    Password = "password1",
                    Email = "rosa@gmail.com"
                },
                new Usuario()
                {
                    Nickname = "juanito",
                    Name = "Juan Pérez",
                    Password= "password2",
                    Email = "juan@gmail.com"
                }
            };
        }

        public List<Models.Usuario> GetUsuarios()
        {
            return usuarios;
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
            //foreach (var u in usuarios)
            //{
            //    if (u.Email == email)
            //    {
            //        return u;
            //    }
            //}
            //return null;
            
            return usuarios.FirstOrDefault(u => u.Email == email);
        }
    }
}
