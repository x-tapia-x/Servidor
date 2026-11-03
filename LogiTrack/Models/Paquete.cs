namespace LogiTrack.Models
{
    public class Paquete
    {
        // Id, Descripcion, PesoKg, VolumenM3, EsFragil (bool).
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public double PesoKg { get; set; }
        public double VolumenM3 { get; set; }
        public bool EsFragil { get; set; }
    }
}
