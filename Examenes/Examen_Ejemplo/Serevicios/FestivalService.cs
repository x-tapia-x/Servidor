using Examen_Ejemplo.Interfaces;
using Examen_Ejemplo.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Collections;
using System.Diagnostics;

namespace Examen_Ejemplo.Serevicios
{
    public class FestivalService : IFestivalService
    {
        public Dictionary<string, double> precios = new Dictionary<string, double>
        {
            { "Normal", 50 },
            { "VIP", 120 },
            { "Backstage", 200 }
        };

        Dictionary<string, int> stockInicial = new Dictionary<string, int>
            {
                { "Normal", 100 },
                { "VIP", 30 },
                { "Backstage", 10 }
            };
        List<string> nombreEventos = new List<String>()
        {
            "Neon Fest - Noche de Apertura",
            "Electric Glow Marathon",
            "Techno Underground Live"
        };

        public List<EventoViewModel> catalogo;

        public FestivalService()
        {
            catalogo = new List<EventoViewModel>();

            for (int i = 0; i < nombreEventos.Count; i++)
            {
                EventoViewModel evento = new EventoViewModel()
                {
                    Id = i + 1,
                    Nombre = nombreEventos[i],
                    stockRestante = new Dictionary<string, int>(stockInicial),
                    totalEntradasDisponibles = stockInicial.Values.Sum(),
                    disponible = stockInicial.Values.Sum() > 0
                };

                catalogo.Add(evento);
            }
        }

        public List<EventoViewModel> ObtenerCatalogo()
        {
            return catalogo;
        }

        public int getEntradasDisponibles(Evento e)
        {
            // Usa LINQ sobre el diccionario para sumar las cantidades restantes
            return e.stockRestante.Sum(x => x.Value);
        }

    }
}
