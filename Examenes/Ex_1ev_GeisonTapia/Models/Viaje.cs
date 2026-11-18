namespace Ex_1ev_GeisonTapia.Models
{
    public class Viaje
    {
        public int Id { get; set; }
        public string? Origen { get; set; }
        public string? Destino { get; set; }

        public DateTime FechaSalida { get; set; }

        public string? ConductorDni { get; set; }
        public string? ConductorNombre { get; set; }

        public decimal PrecioPorPlaza { get; set; }
        public int PlazasTotales { get; set; }

        public int PlazasDisponibles{ get; set; }

        public List<Reserva>? Pasajeros { get; set; }


    }
}
