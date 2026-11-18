using Ex_1ev_GeisonTapia.Exceptions;
using Ex_1ev_GeisonTapia.Interfaces;
using Ex_1ev_GeisonTapia.Models;

namespace Ex_1ev_GeisonTapia.Servicios
{
    public class ViajesRepository : IRepositorioViajes
    {
        List<ViajeViewModel> viajes;

        public ViajesRepository(){
            viajes = new List<ViajeViewModel>()
            {
                new ViajeViewModel
                {
                    Id = 1,
                    Origen = "Madrid",
                    Destino = "Barcelona",
                    FechaSalida = DateTime.Now.AddDays(2).Date.AddHours(9),
                    ConductorDni = "12345678Z",
                    ConductorNombre = "Carlos Mendoza",
                    PrecioPorPlaza = 32.50m,
                    PlazasTotales = 4,
                    PlazasDisponibles = 2,
                    Pasajeros = new List<Reserva>
                    {
                        new Reserva { Dni = "87654321X", Nombre = "Laura Gómez", PlazasReservadas = 2, ImporteTotal = 65.00m }
                    }
                },
                new ViajeViewModel
                {
                    Id = 2,
                    Origen = "Madrid",
                    Destino = "Valencia",
                    FechaSalida = DateTime.Now.AddDays(1).Date.AddHours(16).AddMinutes(30),
                    ConductorDni = "23456789D",
                    ConductorNombre = "Elena Navarro",
                    PrecioPorPlaza = 18.00m,
                    PlazasTotales = 3,
                    PlazasDisponibles = 3,
                    Pasajeros = new List<Reserva>()
                },
                new ViajeViewModel
                {
                    Id = 3,
                    Origen = "Sevilla",
                    Destino = "Málaga",
                    FechaSalida = DateTime.Now.AddDays(3).Date.AddHours(10),
                    ConductorDni = "34567890F",
                    ConductorNombre = "Javier Ruiz",
                    PrecioPorPlaza = 12.50m,
                    PlazasTotales = 4,
                    PlazasDisponibles = 0, // Viaje completo para probar el estado "Completo"
                    Pasajeros = new List<Reserva>
                    {
                        new Reserva { Dni = "44556677M", Nombre = "Sofía Martín", PlazasReservadas = 1, ImporteTotal = 12.50m },
                        new Reserva { Dni = "55667788P", Nombre = "Diego Torres", PlazasReservadas = 3, ImporteTotal = 37.50m }
                    }
                },
                new ViajeViewModel
                {
                    Id = 4,
                    Origen = "Bilbao",
                    Destino = "Madrid",
                    FechaSalida = DateTime.Now.AddDays(4).Date.AddHours(8),
                    ConductorDni = "45678901G",
                    ConductorNombre = "Ane Etxebarria",
                    PrecioPorPlaza = 24.00m,
                    PlazasTotales = 4,
                    PlazasDisponibles = 3,
                    Pasajeros = new List<Reserva>
                    {
                        new Reserva { Dni = "66778899R", Nombre = "Iker Zubizarreta", PlazasReservadas = 1, ImporteTotal = 24.00m }
                    }
                },
                new ViajeViewModel
                {
                    Id = 5,
                    Origen = "Valencia",
                    Destino = "Barcelona",
                    FechaSalida = DateTime.Now.AddDays(5).Date.AddHours(11).AddMinutes(15),
                    ConductorDni = "56789012H",
                    ConductorNombre = "Marc Puig",
                    PrecioPorPlaza = 21.00m,
                    PlazasTotales = 3,
                    PlazasDisponibles = 3,
                    Pasajeros = new List<Reserva>()
                },
                new ViajeViewModel
                {
                    Id = 6,
                    Origen = "Madrid",
                    Destino = "Sevilla",
                    FechaSalida = DateTime.Now.AddDays(6).Date.AddHours(17),
                    ConductorDni = "67890123J",
                    ConductorNombre = "Lucía Morales",
                    PrecioPorPlaza = 28.00m,
                    PlazasTotales = 4,
                    PlazasDisponibles = 2,
                    Pasajeros = new List<Reserva>
                    {
                        new Reserva { Dni = "77889900S", Nombre = "Pablo Ortega", PlazasReservadas = 2, ImporteTotal = 56.00m }
                    },
                    
                }
            };
        }

        public List<ViajeViewModel> ObtenerViajes()
        {
            foreach (var v in viajes)
            {
                v.PorcentajePlazasOcupadas = (v.PlazasTotales - v.PlazasDisponibles) * 100 / v.PlazasTotales;
            }
            return viajes;
        }

        public bool agregarReserva(ReservaViajeViewModel reserva)
        {
            ViajeViewModel v = viajes.FirstOrDefault(v => v.Id == reserva.Id);
            if(v== null)
            {
                throw new ViajeNoExisteException("El viaje no existe, que pena");
            }
            int quedarian = v.PlazasDisponibles - reserva.PlazasReservadas;
            if (quedarian < 0) {
                throw new NoHaySuficientesPlazasException("No hay suficientes plazas, lo sentimos!");
            }
            reserva.ImporteTotal = reserva.PlazasReservadas * v.PrecioPorPlaza;
            v.PlazasDisponibles = quedarian ;
            v.Pasajeros.Add(reserva);
            return true;
        }

        public List<ViajeViewModel> BuscarViajes(string origen, string destino)
        {
            DateTime hoy = DateTime.Today;
            List<ViajeViewModel> viajesEncontrados = viajes.FindAll(v => v.Origen == origen && v.Destino == destino && v.FechaSalida > hoy);
            return viajesEncontrados;
        }
    }
}
