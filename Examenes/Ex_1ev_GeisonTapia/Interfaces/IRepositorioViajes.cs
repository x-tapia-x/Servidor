using Ex_1ev_GeisonTapia.Models;

namespace Ex_1ev_GeisonTapia.Interfaces
{
    public interface IRepositorioViajes
    {
        public List<ViajeViewModel> ObtenerViajes();
        public bool agregarReserva(ReservaViajeViewModel Reserva);

        public List<ViajeViewModel> BuscarViajes(string origen, string destino);
    }
}
