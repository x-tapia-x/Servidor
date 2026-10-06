using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaQuesos.models
{
   public class Queso
    {
        private string marca;
        private string fabricante;
        private int lote;
        private double peso;
        protected double precio;
        private string imagen;
        private DateTime fechaCaducidad;

        public string Marca { get => marca; set => marca = value; }
        public string Fabricante { get => fabricante; set => fabricante = value; }
        public int Lote { get => lote; set => lote = value; }
        public double Peso { get => peso; set => peso = value; }
        public double Precio { get => precio; set => precio = value; }
        public string Imagen { get => imagen; set => imagen = value; }
        public DateTime FechaCaducidad { get => fechaCaducidad; set => fechaCaducidad = value; }

        public Queso(string marca, string fabricante, int lote, double peso, string imagen, DateTime fechaCaducidad)
        {
            this.marca = marca;
            this.fabricante = fabricante;
            this.lote = lote;
            this.peso = peso;
            this.imagen = imagen;
            this.fechaCaducidad = fechaCaducidad;
            this.precio = 6;
        }

        
    }
}
