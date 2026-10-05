using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_de_Vehiculos.Models
{
    public abstract class Vehiculo
    {
        private string marca;
        private string modelo;
        private double precioBase;

        public Vehiculo(string marca, string modelo, double precioBase)
        {
            this.Marca = marca;
            this.Modelo = modelo;
            this.PrecioBase = precioBase;
        }

        public string Marca { get => marca; set => marca = value; }
        public string Modelo { get => modelo; set => modelo = value; }
        public double PrecioBase { get => precioBase; set => precioBase = value; }

        public abstract double CalcularPrecioAlquilar(int dias);

        public virtual void MostrarInformacion()
        {
            System.Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}, Precio Base: {PrecioBase:C}");
        }
    }
}
