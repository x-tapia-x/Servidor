using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1._1_Ejer04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bttMinusculas_Click(object sender, EventArgs e)
        {
            string frase = txtFrase.Text.ToLower();
            txtFrase.Text = frase;
        }

        private void bttMayusculas_Click(object sender, EventArgs e)
        {
            string frase = txtFrase.Text.ToUpper();
            txtFrase.Text = frase;
        }

        private void bttLimpiar_Click(object sender, EventArgs e)
        {
            string frase = txtFrase.Text.Trim();
            txtFrase.Text = frase;
        }

        private void bttSeparar_Click(object sender, EventArgs e)
        {
            string[] separado = txtFrase.Text.Split(' ');

        }
    }
}
