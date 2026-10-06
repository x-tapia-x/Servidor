using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaDeQuesos.Models
{
    public abstract class Queso
    {
        string marca;
        string fabricante;
        int lote;
        double peso;
        DateTime fecha;

        protected Queso(string marca, string fabricante, int lote, double peso, DateTime fecha, string origen, string procedencia)
        {
            this.Marca = marca;
            this.Fabricante = fabricante;
            this.Lote = lote;
            this.Peso = peso;
            this.Fecha = fecha;
        }

        public string Marca { get => marca; set => marca = value; }
        public string Fabricante { get => fabricante; set => fabricante = value; }
        public int Lote { get => lote; set => lote = value; }
        public double Peso { get => peso; set => peso = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
    }
}
