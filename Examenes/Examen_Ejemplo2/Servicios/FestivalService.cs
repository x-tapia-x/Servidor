using Examen_Ejemplo2.Excepciones;
using Examen_Ejemplo2.Interfaces;
using Examen_Ejemplo2.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Collections;
using System.Diagnostics;

namespace Examen_Ejemplo2.Servicios
{
    public class FestivalService : IFestivalService
    {
        public List<Dictionary<string, double>> ListaDePrecios { get; set; } = new()
{
    new Dictionary<string, double>
    {
        { "Normal", 50.0 },
        { "VIP", 120.0 },
        { "Backstage", 250.0 }
    },
    new Dictionary<string, double>
    {
        { "Normal", 35.0 },
        { "VIP", 85.0 },
        { "Backstage", 180.0 }
    },
    new Dictionary<string, double>
    {
        { "Normal", 70.0 },
        { "VIP", 150.0 },
        { "Backstage", 320.0 }
    }
};
        /*
        public Dictionary<string, double> precios { get; set; } = new Dictionary<string, double>
        {
            { "Normal", 50.0 },
            { "VIP", 120.0 },
            { "Backstage", 250.0 }
        };*/

        /*
        Dictionary<string, int> stockInicial = new Dictionary<string, int>
            {
                { "Normal", 100 },
                { "VIP", 30 },
                { "Backstage", 10 }
            };
        */
        Dictionary<string, int> stockInicial = new Dictionary<string, int>
            {
                { "Normal", 10 },
                { "VIP", 3 },
                { "Backstage", 2 }
            };


        List<string> nombreEventos = new List<String>()
        {
            "Neon Fest - Noche de Apertura",
            "Electric Glow Marathon",
            "Techno Underground Live"
        };

        public List<EventoViewModel> catalogo;
        public List<Entrada> asistentes;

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
                    disponible = stockInicial.Values.Sum() > 0,
                    Precios = ListaDePrecios[i]
                };

                catalogo.Add(evento);
            }

            asistentes = new List<Entrada>();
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

        public bool AgregarAsistente(Entrada entrada)
        {

            EventoViewModel evento = catalogo.FirstOrDefault(ev => ev.Id == entrada.IdEvento);
            if(evento == null)
            {
                throw new CompraEntradaException("El evento seleccionado no existe.");
            }
            if (asistentes.Any(a => a.DNI == entrada.DNI && a.IdEvento == entrada.IdEvento))
            {
                throw new CompraEntradaException("Este DNI ya tiene una entrada comprada para este evento.");
            }
            if (evento.stockRestante[entrada.TipoEntrada] <= 0)
            {
                throw new CompraEntradaException($"No quedan entradas disponibles de tipo {entrada.TipoEntrada}.");
            }
            asistentes.Add(entrada);
            evento.stockRestante[entrada.TipoEntrada]--;
            return true;
        }

        public List<Entrada> ObtenerAsistentes()
        {
            return asistentes;
        }

        public List<EntradaViewModel> ObtenerEntradasPorDNI(string dni)
        {
            var entradas = asistentes.Where(a => a.DNI == dni).ToList();
            var entradasViewModel = new List<EntradaViewModel>();

            foreach (var entrada in entradas)
            {
                var evento = catalogo.FirstOrDefault(e => e.Id == entrada.IdEvento);
                if (evento != null)
                {
                    entradasViewModel.Add(new EntradaViewModel
                    {
                        DNI = entrada.DNI,
                        IdEvento = entrada.IdEvento,
                        TipoEntrada = entrada.TipoEntrada,
                        NombreEvento = evento.Nombre
                    });
                }
            }

            return entradasViewModel;
        }

    }
}
