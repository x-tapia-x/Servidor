using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1._2_Ejer07
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtResultado_ReadOnlyChanged(object sender, EventArgs e)
        {

        }

        private void txtFactor1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bttCalcular_Click(object sender, EventArgs e)
        {
            txtFactor1.Text = "";
            txtFactor2.Text = "";
            txtResultado.Text = "";
            rdbSuma.Checked = false;
            rdbResta.Checked = false;
            rdbProducto.Checked = false;
            rdbDivision.Checked = false;
        }

        private void rdbSuma_CheckedChanged(object sender, EventArgs e)
        {
            int factor1, factor2, resultado;

            if (!rdbSuma.Checked) return;

            if (!int.TryParse(txtFactor1.Text, out factor1))
            {
                lblInfo.Text = "Factor 1 no es un número";
                return;
            }
            if (!int.TryParse(txtFactor2.Text, out factor2))
            {
                lblInfo.Text = "Factor 2 no es un número";
                return;
            }
            if (rdbSuma.Checked)
            {
                resultado = factor1 + factor2;
                txtResultado.Text = $"{resultado}";
                return;
            }
        }

        private void rdbResta_CheckedChanged(object sender, EventArgs e)
        {
            int factor1, factor2, resultado;

            if (!rdbResta.Checked) return;

            if (!int.TryParse(txtFactor1.Text, out factor1))
            {
                lblInfo.Text = "Factor 1 no es un número";
                return;
            }
            if (!int.TryParse(txtFactor2.Text, out factor2))
            {
                lblInfo.Text = "Factor 2 no es un número";
                return;
            }
            if (rdbResta.Checked)
            {
                resultado = factor1 - factor2;
                txtResultado.Text = $"{resultado}";
                return;
            }
        }

        private void rdbProducto_CheckedChanged(object sender, EventArgs e)
        {
            int factor1, factor2, resultado;

            if (!rdbProducto.Checked) return;

            if (!int.TryParse(txtFactor1.Text, out factor1))
            {
                lblInfo.Text = "Factor 1 no es un número";
                return;
            }
            if (!int.TryParse(txtFactor2.Text, out factor2))
            {
                lblInfo.Text = "Factor 2 no es un número";
                return;
            }

            if (rdbProducto.Checked)
            {
                resultado = factor1 * factor2;
                txtResultado.Text = $"{resultado}";
                return;
            }
        }

        private void rdbDivision_CheckedChanged(object sender, EventArgs e)
        {
            if (!rdbDivision.Checked) return;

            int factor1, factor2, resultado;
            if (!int.TryParse(txtFactor1.Text, out factor1))
            {
                lblInfo.Text = "Factor 1 no es un número";
                return;
            }
            if (!int.TryParse(txtFactor2.Text, out factor2))
            {
                lblInfo.Text = "Factor 2 no es un número";
                return;
            }
            //

            if (rdbDivision.Checked)
            {
                resultado = factor1 / factor2;
                txtResultado.Text = $"{resultado}";
                return;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
