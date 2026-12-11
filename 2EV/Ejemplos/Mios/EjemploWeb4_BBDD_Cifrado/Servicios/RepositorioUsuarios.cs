using EjemploWeb4_BBDD_Cifrado.Interfaces;
using EjemploWeb4_BBDD_Cifrado.Models;
using EjemploWeb4_BBDD_Cifrado.Servicios;
using EjemploWeb4_BBDD_Cifrado.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EjemploWeb4_BBDD_Cifrado.Servicios
{
    public class RepositorioUsuarios : IRepositorioUsu
    {
        private Tutor t;

        private readonly UsuariosContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        // Recibimos el contexto por inyección de dependencias en el constructor
        public RepositorioUsuarios(UsuariosContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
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

 

        public async Task Anyadir(Usuario usuario)
        {
            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, usuario.PasswordHash);
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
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

        public async Task<bool> LogInUser(LogInViewModel logIn)
        {
            Usuario u = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == logIn.Email);
            if (u == null)
            {
                return false;
            }
            var result = _passwordHasher.VerifyHashedPassword(u, u.PasswordHash, logIn.Password);
            return result == PasswordVerificationResult.Success;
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
