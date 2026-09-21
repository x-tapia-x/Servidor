using Ejemplo_POO.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_POO
{
    internal class Alumno
    {
        private string nombre;
        private string email;
        private string ciclo;
        private int curso;

        private Tutor tutor;

        public Alumno(string nombre, string email, string ciclo, int curso, Tutor tutor)
        {
            this.nombre = nombre;
            this.email = email;
            this.ciclo = ciclo;
            this.curso = curso;
            this.tutor = tutor;
        }

        public Alumno(string nombre, string email, string ciclo, int curso)
        {
            this.nombre = nombre;
            this.email = email;
            this.ciclo = ciclo;
            this.curso = curso;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public string Email { get => email; set => email = value; }
        public string Ciclo { get => ciclo; set => ciclo = value; }
        public int Curso { get => curso; set => curso = value; }
        public Tutor Tutor { get => tutor; set => tutor = value; }



        //private String apellidos;
        //public string Apellidos { get => apellidos; set => apellidos = value; }
        //public string NombreCompleto { get => nombre + apellidos; }

    }
}
