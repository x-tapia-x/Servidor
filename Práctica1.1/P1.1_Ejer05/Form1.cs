using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1._1_Ejer05
{
    public partial class Form1 : Form
    {
        double[] notas = new double[5];

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bttOrdenar_Click(object sender, EventArgs e)
        {
            Array.Sort(notas);
            lstNotas.Items.Clear();
            agregarNotas();
        }

        private void bttInvertir_Click(object sender, EventArgs e)
        {
            Array.Reverse(notas);
            lstNotas.Items.Clear();
            agregarNotas();
        }

        private void bttBuscar_Click(object sender, EventArgs e)
        {
            double notaBuscar = Convert.ToDouble(txtNotaBuscar.Text);
            int pos = Array.IndexOf(notas, notaBuscar);
            if (pos >= 0)
            {
                lblInfo.Text = $"Nota {notaBuscar} encontrada en la posicion: {pos}";

            }
            else
            {
                lblInfo.Text = "Nota no encontrada";
            }
        }

        private void bttLimpiar_Click(object sender, EventArgs e)
        {
            Array.Clear(notas, 0, notas.Length);
            lstNotas.Items.Clear();
            txtNotas.Text = "";
        }

        private void bttExtraerNotas_Click(object sender, EventArgs e)
        {
            if (lstNotas.Items.Count == 5) return;

            string[] partes = txtNotas.Text.Split(',');
            for (int i = 0; i < 5; i++)
            {
                notas[i] = Convert.ToDouble(partes[i].Trim());
                
            }
            agregarNotas();
        }

        private void agregarNotas() {
            foreach (double i in notas)
            {
                lstNotas.Items.Add(i);
            }
        }
    }
}
