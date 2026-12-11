using EjemploWeb4_BBDD_Cifrado.Models;

namespace EjemploWeb4_BBDD_Cifrado.Interfaces
{
    public interface IRepositorioUsu
    {
        public Task<List<Usuario>> GetUsuarios();
        public Tutor GetTutor();

        public Task Anyadir(Usuario usuario);
        public Usuario GetUsuario(int id);

        public Task<bool> LogInUser(LogInViewModel logIn);

        public Usuario GetUsuario(string email);
        public Usuario EditarNickname(string email, string nuevoNickname);

        public void Eliminar(Usuario usuario);
    }
}
