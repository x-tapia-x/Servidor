using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaQuesos.models
{
    public class QImportancion: Queso
    {
        private string procedencia;
        public string Procedencia { get => procedencia; set => procedencia = value; }

        public QImportancion(string marca, string fabricante, int lote, double peso, string imagen, DateTime fechaCaducidad,string procedencia) 
            : base(marca, fabricante, lote, peso, imagen, fechaCaducidad)
        {
            this.procedencia = procedencia;
            this.precio = 9;
        }

       
    }
}
