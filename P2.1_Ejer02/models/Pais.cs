using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2._1_Ejer02.models
{
    internal class Pais
    {
        string nombre;
        string saludo;

        public Pais(string nombre, string saludo)
        {
            this.Nombre = nombre;
            this.Saludo = saludo;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public string Saludo { get => saludo; set => saludo = value; }
    }
}
