using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_POO
{
    public class Profesor
    {
        private string nombre;
        private string email;
        private string especialidad;

        public Profesor(string nombre, string email, string especialidad)
        {
            this.nombre = nombre;
            this.email = email;
            this.especialidad = especialidad;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public string Email { get => email; set => email = value; }
        public string Especialidad { get => especialidad; set => especialidad = value; }
    }
}
