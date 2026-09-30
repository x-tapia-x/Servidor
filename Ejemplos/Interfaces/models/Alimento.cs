using Interfaces.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.models
{
    internal class Alimento : ICaducable
    {
        private DateTime f_caducidad;

        public bool esta_Caducado()
        {
            return false;
        }
    }
}
