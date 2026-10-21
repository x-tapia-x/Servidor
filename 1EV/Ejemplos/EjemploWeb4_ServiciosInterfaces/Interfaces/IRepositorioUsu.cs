using EjemploWeb4_ServiciosInterfaces.Models;

namespace EjemploWeb4_ServiciosInterfaces.Interfaces
{
    public interface IRepositorioUsu
    {
        public List<Usuario> GetUsuarios();
        public Tutor GetTutor();
        public Usuario GetFirst();
    }
}
