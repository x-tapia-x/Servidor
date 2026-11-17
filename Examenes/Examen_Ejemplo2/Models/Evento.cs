namespace Examen_Ejemplo2.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public Dictionary<string, int>? StockRestante { get; set; }

        public Dictionary<string, int>? StockInicial{ get; set; }

        public Dictionary<string, double>? Precios { get; set; }

        public DateTime Fecha { get; set; }
    }
}
