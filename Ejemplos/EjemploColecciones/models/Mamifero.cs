using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjemploColecciones.models
{
    internal class Mamifero : Animal
    {
        private string especie;

        public Mamifero(string nombre, int edad, string especie) : base(nombre, edad)
        {
            this.especie = especie;
        }

        public string Especie { get => especie; set => especie = value; }
    }
}
