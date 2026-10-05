using Gestion_de_Vehiculos.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_de_Vehiculos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // InitializeComponent();


            List<Vehiculo> vehiculos = new List<Vehiculo>();
            vehiculos.Add(new Coche("Seat", "Leon", 50.0, 4));
            vehiculos.Add(new Moto("Moto1", "modelo", 100, true));
            vehiculos.Add(new Moto("Moto2", "modelo", 125, false));
            vehiculos.Add(new Coche("Iveco", "Daily", 75.0, 2));

            Random random = new Random();

            foreach (var item in vehiculos)
            {
                item.MostrarInformacion();

                int dias = random.Next(1, 11);
                System.Console.WriteLine("Precio alquiler de ("+dias+") dias: " + item.CalcularPrecioAlquilar(dias));
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
