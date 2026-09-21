using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_POO.models
{
    public class Tutor : Profesor
    {
        private string curso;
        public Tutor(string nombre, string email, string especialidad, string curso) : base(nombre, email, especialidad)
        {
            this.Curso = curso;
        }

        public string Curso { get => curso; set => curso = value; }
    }
}
