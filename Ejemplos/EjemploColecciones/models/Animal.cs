using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjemploColecciones.models
{
    internal class Animal
    {
        string nombre;
        int edad;

        public Animal(string nombre)
        {
            this.Nombre = nombre;
        }
        public Animal(string nombre, int edad)
        {
            this.Nombre = nombre;
            this.Edad = edad;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public int Edad { get => edad; set => edad = value; }

        public override bool Equals(object obj)
        {
            return obj is Animal animal &&
                   nombre == animal.nombre;
        }

    }
}
