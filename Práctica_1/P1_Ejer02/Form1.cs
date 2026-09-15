using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1_Ejer02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bttCalcularPuntos_Click(object sender, EventArgs e)
        {
            String equipo = txtEquipo.Text;
            int ganadas = int.Parse(txtGanadas.Text);
            int empatadas = int.Parse(txtEmpadas.Text);

            if (ganadas + empatadas > 5)
            {
                lblNotis.Text = "Numero incorrecto de ganadas y empatadas";
            }
            else {
                // lblPuntuaciones = equipo + ": ganadas(" + ganadas.ToString + ") empatadas("+empatadas.ToString+")";
                lblPuntuaciones.Text = $"{lblPuntuaciones.Text} {equipo}: ganadas({ganadas}) empatadas({empatadas})\n";
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
