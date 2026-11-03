namespace LogiTrack.Models
{
    public class Cliente
    {
        // Id, Nombre, Email, Direccion (Objeto Ubicacion).
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public Ubicacion Direccion { get; set; }
    }
}
