namespace Examen_Ejemplo.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public Dictionary<string, int>? stockRestante { get; set; }
    }
}
