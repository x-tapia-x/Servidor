using Interfaces.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.models
{
    internal class Medicamento: ICaducable
    {
        private DateTime fecha_Caducidad;

        public bool esta_Caducado() {
            return true;
        }
    }
}
