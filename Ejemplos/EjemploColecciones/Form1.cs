using EjemploColecciones.models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjemploColecciones
{
    public partial class Form1 : Form
    {
        List<Animal> listado = new List<Animal>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listado.Add(new Animal("Lorito", 1));
            listado.Add(new Mamifero("Gatito", 5, "Gato"));
            string nombre = listado[0].Nombre;
            string especie = ((Mamifero)listado[1]).Especie;
            /* if(listado[1] is Mamifero)
            {
                especie = ((Mamifero)listado[1]).Especie;
            }*/
            listado.RemoveAt(0);

            /*
            ArrayList otraLista = new ArrayList();
            otraLista.Add(new Animal("pepe", 7));
            otraLista[0]. // salen propiedades de object, no de Animal por eso es mejor usar List<T>


            TAREA:
            Funcionar los metodos indexOF y remove de listas
            en listado quiero poder poner listado.indexOd("Lorito") y que me devuelva la posicion del objeto con nombre Lorito
            quiero tambien poder poner listado.remove("Lorito") y que me borre el objeto con nombre Lorito
            o tambien si Animal a = new Animal("Lorito");
            que seria lo mismo que listado.remove(a) y que me borre el objeto con nombre Lorito
            */
            Animal a= new Animal("Lorito");
            int pos= listado.IndexOf(a);
            listado.Remove(a);
            /*
             Refrezcar lo de interfaces
             */


            Hashtable midicc = new Hashtable();
            midicc.Add("Lucia", 8);
            midicc.Add("Pepe", 6);
            double nota = (double)midicc["Lucia"];
            midicc.Add("Animalito", a);

        }
    }
}
