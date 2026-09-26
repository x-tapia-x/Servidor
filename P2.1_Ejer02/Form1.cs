using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using P2._1_Ejer02.models;

namespace P2._1_Ejer02
{
    public partial class Form1 : Form
    {
        Pais[] paises = new Pais[10];
        Pais[] paisesLetra = new Pais[10];
        int ttlPaises=0;
        int ttlPaisesLetra = 0;

        public Form1()
        {

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            paises[ttlPaises++] = new Pais("España", "Hola!");
            paises[ttlPaises++] = new Pais("Italia", "Ciao");
            paises[ttlPaises++] = new Pais("Fancia", "Salut");
            paises[ttlPaises++] = new Pais("China", "Nǐ hǎo");
            paises[ttlPaises++] = new Pais("Reino Unido", "Hello!");
            paises[ttlPaises++] = new Pais("India", "Namaste");

            for (int i = 0; i < ttlPaises; i++)
            {
                lstPaises.Items.Add(paises[i].Nombre);
            }
        }

        private void bttNuevoPais_Click(object sender, EventArgs e)
        {
            string nombre = txtPais.Text;
            string saludo = txtSaludo.Text;
            paises[ttlPaises] = new Pais(nombre, saludo);
            lstPaises.Items.Add(paises[ttlPaises].Nombre);
            ttlPaises++;
            clean_TextBox_GrpInfoPais();

        }

        private void bttBuscar_Click(object sender, EventArgs e)
        {
            lstPaisesPorLetra.Items.Clear();
            paisesLetra = new Pais[10];
            ttlPaisesLetra = 0;
            string letraPais = txtLetraPais.Text.ToUpper();
            foreach (Pais p in paises)
            {
                if (p != null && p.Nombre.ToUpper().StartsWith(letraPais))
                {
                    lstPaisesPorLetra.Items.Add(p.Nombre);
                    paisesLetra[ttlPaisesLetra++] = p;
                }
            }
        }

        private void lstPaises_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pos = lstPaises.SelectedIndex;
            if (pos >= 0 && pos < ttlPaises)
            {
                txtPais.Text = paises[pos].Nombre;
                txtSaludo.Text = paises[pos].Saludo;
            }
            else
            {
                MessageBox.Show("Seleccione un país de la lista");
            }
        }

        private void lstPaisesPorLetra_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pos = lstPaisesPorLetra.SelectedIndex;
            if (pos >= 0 && pos < ttlPaisesLetra)
            {
                txtPais.Text = paisesLetra[pos].Nombre;
                txtSaludo.Text = paisesLetra[pos].Saludo;
            }
            else
            {
                MessageBox.Show("Seleccione un país de la lista");
            }
        }


        

        private void clean_TextBox_GrpInfoPais()
        {
            foreach (Control c in grpInfoPais.Controls)
            {
                if (c.GetType().Name == "TextBox")
                {
                    c.Text = "";
                }
            }
        }
    }
}
