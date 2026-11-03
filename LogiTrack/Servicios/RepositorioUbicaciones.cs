using LogiTrack.Models;

namespace LogiTrack.Servicios
{
    public class RepositorioUbicaciones
    {
        private List<Ubicacion> ubicaciones;
        public RepositorioUbicaciones()
        {
            ubicaciones = new List<Ubicacion>()
            {
                // --- MADRID ---
                new Ubicacion { DireccionCalle = "Av. Gran Vía 28", Ciudad = "Madrid", CoordenadaX = 40.4192, CoordenadaY = -3.7038 },
                new Ubicacion { DireccionCalle = "Calle de Alcalá 42", Ciudad = "Madrid", CoordenadaX = 40.4189, CoordenadaY = -3.6964 },
                new Ubicacion { DireccionCalle = "Paseo de la Castellana 110", Ciudad = "Madrid", CoordenadaX = 40.4449, CoordenadaY = -3.6908 },
                new Ubicacion { DireccionCalle = "Calle de Serrano 55", Ciudad = "Madrid", CoordenadaX = 40.4287, CoordenadaY = -3.6874 },
                new Ubicacion { DireccionCalle = "Plaza Mayor 1", Ciudad = "Madrid", CoordenadaX = 40.4155, CoordenadaY = -3.7074 },

                // --- BARCELONA ---
                new Ubicacion { DireccionCalle = "Passeig de Gràcia 43", Ciudad = "Barcelona", CoordenadaX = 41.3917, CoordenadaY = 2.1649 },
                new Ubicacion { DireccionCalle = "La Rambla 91", Ciudad = "Barcelona", CoordenadaX = 41.3817, CoordenadaY = 2.1716 },
                new Ubicacion { DireccionCalle = "Avinguda Diagonal 514", Ciudad = "Barcelona", CoordenadaX = 41.3934, CoordenadaY = 2.1558 },
                new Ubicacion { DireccionCalle = "Carrer de Mallorca 401", Ciudad = "Barcelona", CoordenadaX = 41.4036, CoordenadaY = 2.1744 },
                new Ubicacion { DireccionCalle = "Carrer de Sants 105", Ciudad = "Barcelona", CoordenadaX = 41.3751, CoordenadaY = 2.1342 },

                // --- SEVILLA ---
                new Ubicacion { DireccionCalle = "Calle Sierpes 12", Ciudad = "Sevilla", CoordenadaX = 37.3891, CoordenadaY = -5.9953 },
                new Ubicacion { DireccionCalle = "Avenida de la Constitución 3", Ciudad = "Sevilla", CoordenadaX = 37.3858, CoordenadaY = -5.9937 },
                new Ubicacion { DireccionCalle = "Calle Asunción 25", Ciudad = "Sevilla", CoordenadaX = 37.3762, CoordenadaY = -5.9941 },
                new Ubicacion { DireccionCalle = "Calle Tetuán 8", Ciudad = "Sevilla", CoordenadaX = 37.3899, CoordenadaY = -5.9961 },
                new Ubicacion { DireccionCalle = "Paseo de Cristóbal Colón 12", Ciudad = "Sevilla", CoordenadaX = 37.3842, CoordenadaY = -5.9998 },

                // --- VALENCIA ---
                new Ubicacion { DireccionCalle = "Plaza del Ayuntamiento 1", Ciudad = "Valencia", CoordenadaX = 39.4699, CoordenadaY = -0.3763 },
                new Ubicacion { DireccionCalle = "Calle Colón 22", Ciudad = "Valencia", CoordenadaX = 39.4682, CoordenadaY = -0.3725 },
                new Ubicacion { DireccionCalle = "Avenida de Francia 15", Ciudad = "Valencia", CoordenadaX = 39.4589, CoordenadaY = -0.3541 },

                // --- MÁLAGA ---
                new Ubicacion { DireccionCalle = "Calle Marqués de Larios 5", Ciudad = "Málaga", CoordenadaX = 36.7213, CoordenadaY = -4.4214 },
                new Ubicacion { DireccionCalle = "Paseo del Parque 2", Ciudad = "Málaga", CoordenadaX = 36.7196, CoordenadaY = -4.4172 },
                new Ubicacion { DireccionCalle = "Avenida de Andalucía 10", Ciudad = "Málaga", CoordenadaX = 36.7188, CoordenadaY = -4.4285 }
            };
        }
        public List<Ubicacion> GetUbicaciones()
        {
            return ubicaciones;
        }
    }
}
