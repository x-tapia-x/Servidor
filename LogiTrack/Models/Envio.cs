namespace LogiTrack.Models
{
    public class Envio
    {
        // Id (string/int), Remitente(Cliente), Destinatario(Cliente), Lista de Paquetes, o Estado(Enum: Pendiente, EnTransito, Asignado, Entregado),
        // FechaCreacion, RutaCalculada(RutaEfectiva), CosteTotal

        public string Id { get; set; }
        public Cliente Remitente { get; set; }
        public Cliente Destinatario { get; set; }
        public List<Paquete> Paquetes { get; set; }
        public EstadoEnvio Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public RutaEfectiva RutaCalculada { get; set; }
        public double CosteTotal { get; set; }
    }
}
