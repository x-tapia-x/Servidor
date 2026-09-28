using P2._1_Ejer03.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P2._1_Ejer03
{
    public partial class Form1 : Form
    {
        Mesa[] mesas = new Mesa[10]; // Suponiendo que hay 10 mesas

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void bttNueva_Click(object sender, EventArgs e)
        {
            int numMesa = int.Parse(txtNumMesa.Text);
            string tipoMasa = "";
            string ensalada = cbbEnsalada.Text;
            string refreso = "";

            int ttlIngredientes = 0;
            //string[] ingredientes = new string[7];

            if(rdbNormal.Checked)
            {
                tipoMasa = "Normal";
            }
            else if (rdbFina.Checked)
            {
                tipoMasa = "Fina";
            }
            else if (rdbExtraGruesa.Checked)
            {
                tipoMasa = "Extra Gruesa";
            }

            if(rdbMediano.Checked)
            {
                refreso = "Mediano";
            }
            else if (rdbGrande.Checked)
            {
                refreso = "Grande";
            }

            foreach (Control c in grpIngredientes.Controls)
            {
                if (c.GetType().Name == "CheckBox")
                {
                    if(((CheckBox)c).Checked)
                    {
                        ttlIngredientes++;
                    }
                }
            }

        }

        private void bttServida_Click(object sender, EventArgs e)
        {

        }
    }
}
