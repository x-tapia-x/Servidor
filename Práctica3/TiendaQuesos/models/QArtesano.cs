using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaQuesos.models
{
    public class QArtesano: Queso
    {
        private string denominaciónOrigen;

        public string DenominaciónOrigen { get => denominaciónOrigen; set => denominaciónOrigen = value; }

        public QArtesano(string marca,string fabricante, int lote,double peso,string imagen,DateTime fecha,string denominaciónOrigen)
            :base(marca,fabricante,lote,peso,imagen,fecha)
        {
            this.denominaciónOrigen = denominaciónOrigen;
            this.precio = 15;
        }
    }
}
