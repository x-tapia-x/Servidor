using EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Models;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD.Interfaces
{
    public interface IRepositorioUsu
    {
        public List<Usuario> GetUsuarios();
        public Tutor GetTutor();
        public Usuario GetFirst();
    }
}
