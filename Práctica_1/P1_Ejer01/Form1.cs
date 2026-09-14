using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1_Ejer01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void bttCalcular_Click(object sender, EventArgs e)
        {
            // 1. Convertir los textos de las cajas a números
            int horas = int.Parse(txtHorasTrabajadas.Text);
            double salarioPorHora = double.Parse(txtSalarioPorHora.Text);

            // 2. Calcular el total
            double salarioTotal = horas * salarioPorHora;

            // txtResultado.Text = salarioTotal.ToString("C2"); // S/ 50.00
            txtSalarioTotal.Text = salarioTotal.ToString(); // S/ 50.00

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
