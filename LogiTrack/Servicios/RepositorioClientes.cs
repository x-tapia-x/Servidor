using LogiTrack.Models;

namespace LogiTrack.Servicios
{
    public class RepositorioClientes
    {
        private List<Cliente> clientes;
        public RepositorioClientes()
        {
            clientes = new List<Cliente>()
            {
                // --- MADRID ---
                new Cliente
                {
                    Id = 1,
                    Nombre = "Carlos Mendoza",
                    Email = "carlos.mendoza@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Av. Gran Vía 28", Ciudad = "Madrid", CoordenadaX = 40.4192, CoordenadaY = -3.7038 }
                },
                new Cliente
                {
                    Id = 2,
                    Nombre = "Elena Gómez",
                    Email = "elena.gomez@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Calle de Alcalá 42", Ciudad = "Madrid", CoordenadaX = 40.4189, CoordenadaY = -3.6964 }
                },
                new Cliente
                {
                    Id = 3,
                    Nombre = "Javier Fernández",
                    Email = "j.fernandez@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Paseo de la Castellana 110", Ciudad = "Madrid", CoordenadaX = 40.4449, CoordenadaY = -3.6908 }
                },
                new Cliente
                {
                    Id = 4,
                    Nombre = "Lucía Ramos",
                    Email = "lucia.ramos@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Calle de Serrano 55", Ciudad = "Madrid", CoordenadaX = 40.4287, CoordenadaY = -3.6874 }
                },

                // --- BARCELONA ---
                new Cliente
                {
                    Id = 5,
                    Nombre = "Marc Vila",
                    Email = "marc.vila@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Passeig de Gràcia 43", Ciudad = "Barcelona", CoordenadaX = 41.3917, CoordenadaY = 2.1649 }
                },
                new Cliente
                {
                    Id = 6,
                    Nombre = "Núria Pujol",
                    Email = "nuria.pujol@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "La Rambla 91", Ciudad = "Barcelona", CoordenadaX = 41.3817, CoordenadaY = 2.1716 }
                },
                new Cliente
                {
                    Id = 7,
                    Nombre = "Pol Serra",
                    Email = "pol.serra@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Avinguda Diagonal 514", Ciudad = "Barcelona", CoordenadaX = 41.3934, CoordenadaY = 2.1558 }
                },
                new Cliente
                {
                    Id = 8,
                    Nombre = "Laia Font",
                    Email = "laia.font@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Carrer de Mallorca 401", Ciudad = "Barcelona", CoordenadaX = 41.4036, CoordenadaY = 2.1744 }
                },

                // --- SEVILLA ---
                new Cliente
                {
                    Id = 9,
                    Nombre = "Antonio Romero",
                    Email = "antonio.romero@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Calle Sierpes 12", Ciudad = "Sevilla", CoordenadaX = 37.3891, CoordenadaY = -5.9953 }
                },
                new Cliente
                {
                    Id = 10,
                    Nombre = "Carmen Delgado",
                    Email = "carmen.delgado@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Avenida de la Constitución 3", Ciudad = "Sevilla", CoordenadaX = 37.3858, CoordenadaY = -5.9937 }
                },
                new Cliente
                {
                    Id = 11,
                    Nombre = "Manuel Navarro",
                    Email = "manuel.navarro@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Calle Asunción 25", Ciudad = "Sevilla", CoordenadaX = 37.3762, CoordenadaY = -5.9941 }
                },

                // --- VALENCIA ---
                new Cliente
                {
                    Id = 12,
                    Nombre = "Vicente Soriano",
                    Email = "vicente.soriano@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Plaza del Ayuntamiento 1", Ciudad = "Valencia", CoordenadaX = 39.4699, CoordenadaY = -0.3763 }
                },
                new Cliente
                {
                    Id = 13,
                    Nombre = "Amparo Martí",
                    Email = "amparo.marti@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Calle Colón 22", Ciudad = "Valencia", CoordenadaX = 39.4682, CoordenadaY = -0.3725 }
                },
                new Cliente
                {
                    Id = 14,
                    Nombre = "David Pastor",
                    Email = "david.pastor@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Avenida de Francia 15", Ciudad = "Valencia", CoordenadaX = 39.4589, CoordenadaY = -0.3541 }
                },

                // --- MÁLAGA ---
                new Cliente
                {
                    Id = 15,
                    Nombre = "Pablo Alarcón",
                    Email = "pablo.alarcon@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Calle Marqués de Larios 5", Ciudad = "Málaga", CoordenadaX = 36.7213, CoordenadaY = -4.4214 }
                },
                new Cliente
                {
                    Id = 16,
                    Nombre = "Rocío Benítez",
                    Email = "rocio.benitez@email.com",
                    Direccion = new Ubicacion { DireccionCalle = "Paseo del Parque 2", Ciudad = "Málaga", CoordenadaX = 36.7196, CoordenadaY = -4.4172 }
                }
            };
        }

        public List<Cliente> GetClientes()
        {
            return clientes;
        }

    }
}
