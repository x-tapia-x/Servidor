using EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Models;

namespace EjemploWeb4_ServiciosInterfacesCompleto_BBDD2.Interfaces
{
    public interface IRepositorioUsu
    {
        public Task<List<Usuario>> GetUsuarios();
        public Tutor GetTutor();

        public void Anyadir(Usuario usuario);
        public Usuario GetUsuario(int id);

        public Usuario GetUsuario(string email);
        public Usuario EditarNickname(string email, string nuevoNickname);

        public void Eliminar(Usuario usuario);
    }
}
