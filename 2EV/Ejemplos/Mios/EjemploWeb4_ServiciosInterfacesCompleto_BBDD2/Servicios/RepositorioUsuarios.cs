using EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Interfaces;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Models;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Servicios;
using EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Data;
using Microsoft.EntityFrameworkCore;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Servicios
{
    public class RepositorioUsuarios : IRepositorioUsu
    {
        private Tutor t;

        private UsuariosContext _context;

        // Recibimos el contexto por inyección de dependencias en el constructor
        public RepositorioUsuarios(UsuariosContext context)
        {
            _context = context;
            t = new Tutor()
            {
                Name = "Rosa",
                Email = "DAW2"
            };
        }

        public async Task<List<Usuario>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return usuarios;
            // return await _context.Usuarios.ToListAsync(); 
        }

        public Tutor GetTutor()
        {
            return t;
        }

 

        public void Anyadir(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        public Usuario GetUsuario(int id)
        {
            return _context.Usuarios.FirstOrDefault(u => u.Id == id);
        }

        public Usuario GetUsuario(string email)
        {
            return _context.Usuarios.FirstOrDefault(u => u.Email == email);
            // return _context.Usuarios.Find(email); // buscar por el campo clave (primary key) de la tabla, que en este caso es el email
        }


        public bool EditarUsuario()
        {
            return true;
        }

        public Usuario EditarNickname(string email, string nuevoNickname)
        {
            Usuario u = GetUsuario(email);
            if (u != null)
            {
                u.Nickname = nuevoNickname;
                _context.SaveChanges();
            }
            return u;
        }

        public void Eliminar(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();
        }

    }
}
