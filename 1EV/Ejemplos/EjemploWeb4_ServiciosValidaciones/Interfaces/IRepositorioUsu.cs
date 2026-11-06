using EjemploWeb4_ServiciosValidaciones.Models;

namespace EjemploWeb4_ServiciosValidaciones.Interfaces
{
    public interface IRepositorioUsu
    {
        public List<Usuario> GetUsuarios();
        public Tutor GetTutor();
        public Usuario GetFirst();

        public void Anyadir(Usuario usuario);
        public Usuario GetUsuario(int id);

        public Usuario GetUsuario(string email);

        public void Eliminar(Usuario usuario);
    }
}
