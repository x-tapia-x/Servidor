using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1._1_Ejer02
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

        private void bttAnalizarTexto_Click(object sender, EventArgs e)
        {
            String clave = txtClave.Text;
            int letras = 0, digitos = 0, controles = 0;
            foreach (char c in clave)
            {
                if (char.IsLetter(c))
                {
                    letras = letras + 1;
                }
                else if (char.IsNumber(c))
                {
                    digitos = digitos + 1;
                }
                else if (char.IsControl(c))
                {
                    controles = controles + 1;
                }
            }
            lblLetras.Text = $"Letras: {letras}";
            lblDigitos.Text = $"Digitos: {digitos}";
            lblControl.Text = $"Control: {controles}";
        }
    }
}
