using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaDeQuesos.Models
{
    internal class Normal : Queso
    {
        static double precio = 6;

        public Normal(string marca, string fabricante, int lote, double peso, DateTime fecha, string origen, string procedencia) : base(marca, fabricante, lote, peso, fecha, origen, procedencia)
        {
        }
    }
}
