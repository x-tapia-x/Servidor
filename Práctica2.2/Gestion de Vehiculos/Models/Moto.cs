using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_de_Vehiculos.Models
{
    internal class Moto : Vehiculo
    {
        private Boolean tieneCascoIncluido;

        public Moto(string marca, string modelo, double precioBase, Boolean tieneCascoIncluido) : base(marca, modelo, precioBase)
        {
            this.tieneCascoIncluido = tieneCascoIncluido;
        }

        public override double CalcularPrecioAlquilar(int dias) {
            double precio = PrecioBase;
            if (dias > 5) {
                precio = precio - (precio * 0.10);
            }
            return precio;
        }
    }
}
