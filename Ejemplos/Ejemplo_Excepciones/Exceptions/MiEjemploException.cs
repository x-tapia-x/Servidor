using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_Excepciones.Exceptions
{
    public class MiEjemploException : Exception
    {
        public MiEjemploException(string message) : base(message)
        {

        }
    }
}
