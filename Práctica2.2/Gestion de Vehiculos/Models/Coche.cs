using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_de_Vehiculos.Models
{
    internal class Coche: Vehiculo
    {
        int numPuertas;

        public Coche(string marca, string modelo, double precioBase, int numPuertas) : base(marca, modelo, precioBase)
        {
            this.numPuertas = numPuertas;
        }

        public override double CalcularPrecioAlquilar(int dias)
        {
            double cargo =2.3;
            double precio = PrecioBase + (dias * cargo);
           
            return precio;
        }
    }
}
