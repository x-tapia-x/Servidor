using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaDeQuesos.Models
{
    internal class Artesano : Queso
    {
        string origen;

        public Artesano(string marca, string fabricante, int lote, double peso, DateTime fecha, string origen, string procedencia) : base(marca, fabricante, lote, peso, fecha, origen, procedencia)
        {
            this.origen = origen;
        }
    }
}
