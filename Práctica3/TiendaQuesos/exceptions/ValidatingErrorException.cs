using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaQuesos.exceptions
{
    public class ValidatingErrorException: Exception
    {
        public ValidatingErrorException(String message) : base(message) { }
    }
}
