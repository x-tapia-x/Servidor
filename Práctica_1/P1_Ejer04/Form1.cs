using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1_Ejer04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void bttConvertirAC_Click(object sender, EventArgs e)
        {
            double f;
            if (double.TryParse(txtF.Text, out f)) {
                double resultado = (f * 9 / 5) + 32;
                txtC.Text = $"{resultado} ªF";
            }
            else {
                lblInfo.Text = "Error ªF vacio";
            }
        }

        private void bttConvertirAF_Click(object sender, EventArgs e)
        {
            double c;
            if (double.TryParse(txtC.Text, out c))
            {
                double resultado = (c - 32) * 5 / 9;
                txtC.Text = $"{resultado} ªF";
            }
            else
            {
                lblInfo.Text = "Error ºC vacio ";

            }
        }
    }
}
