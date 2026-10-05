using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaDeQuesos.Models
{
    internal class Importación : Queso
    {
        string procedencia;

        public Importación(string marca, string fabricante, int lote, double peso, DateTime fecha, string origen, string procedencia) : base(marca, fabricante, lote, peso, fecha, origen, procedencia)
        {
            this.procedencia = procedencia;
        }

        public string Procedencia1 { get => procedencia; set => procedencia = value; }
    }
}
