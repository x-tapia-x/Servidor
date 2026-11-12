namespace GestorDeTareasPersonales_PorAtributos.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public DateTime FechaApertura { get; set; }
        public DateTime FechaLimite { get; set; }
        public bool Completada { get; set; }
    }
}
