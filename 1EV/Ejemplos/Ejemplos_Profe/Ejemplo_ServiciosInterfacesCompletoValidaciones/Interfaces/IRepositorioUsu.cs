using Ejemplo_Servicios.Models;
namespace Ejemplo_Servicios.Interfaces
{
    public interface IRepositorioUsu
    {
        public List<Usuario> GetUsuarios();
        public Usuario GetFirst();
        public void Anyadir(Usuario usuario);
        public Usuario GetUsuario(int id);
        public Usuario GetUsuario(string email);
    }
}
