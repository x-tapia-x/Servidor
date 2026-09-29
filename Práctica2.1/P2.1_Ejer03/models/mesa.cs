using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2._1_Ejer03.models
{
    internal class Mesa
    {
        int numero;
        Pedido pedido;

        public Mesa(int numero, Pedido pedido)
        {
            this.Numero = numero;
            this.Pedido = pedido;
        }

        public int Numero { get => numero; set => numero = value; }
        internal Pedido Pedido { get => pedido; set => pedido = value; }
    }
}
