using EjemploWeb4_ServiciosValidaciones.Models;

namespace EjemploWeb4_ServiciosValidaciones.Interfaces
{
    public interface IRepositorioUsu
    {
        public List<Usuario> GetUsuarios();
        public Tutor GetTutor();
        public Usuario GetFirst();
    }
}
