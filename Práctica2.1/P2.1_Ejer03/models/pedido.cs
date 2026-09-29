using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P2._1_Ejer03.models
{
    internal class Pedido
    {
        string tipoMasa;
        string ensalada;
        string refresco;
        string[] ingredientes;

        public Pedido(string tipoMasa, string ensalada, string refresco, string[] ingredientes)
        {
            this.TipoMasa = tipoMasa;
            this.Ensalada = ensalada;
            this.Refresco = refresco;
            this.Ingredientes = ingredientes;
        }

        public string TipoMasa { get => tipoMasa; set => tipoMasa = value; }
        public string Ensalada { get => ensalada; set => ensalada = value; }
        public string Refresco { get => refresco; set => refresco = value; }
        public string[] Ingredientes { get => ingredientes; set => ingredientes = value; }
    }
}
