using P2._1_Ejer01.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P2._1_Ejer01
{
    public partial class Form1 : Form
    {
        Persona[] personas = new Persona[5];
        int totalPersonas;
        int posVisualizar=0;

        public Form1()
        {
            InitializeComponent();
        }

        private void bttIntroducir_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellidos = txtApellidos.Text;
            int edad = Convert.ToInt32(txtEdad.Text);
            string dni = (txtDNI.Text).ToUpper();

            if (nombre == "") {
                MessageBox.Show("Nombre obligatorio");
                return;
            }


            if (apellidos == "")
            {
                MessageBox.Show("Apellido obligatorio");
                return;
            }

            if (edad < 0 || edad > 71) {
                MessageBox.Show("Edad incorrecta");
                return;
            }

            string formatoDNI = @"^\d{8}[A-Z]$";
            if (!Regex.IsMatch(dni, formatoDNI)){
                MessageBox.Show("DNI Incorrecto");
            }

            personas[totalPersonas++] = new Persona(nombre, apellidos, edad, dni);
            clean_TextBox();
        }

        private void visualizar(int pos) { 

        }

        private void bttVisualizar_Click(object sender, EventArgs e)
        {
            
            txtNombre.Text = personas[posVisualizar].Nombre;
            txtApellidos.Text = personas[posVisualizar].Apellidos;
            txtDNI.Text = personas[posVisualizar].Dni;
            txtEdad.Text = $"{personas[posVisualizar].Edad}";
            
            posVisualizar++;
            bttVisualizar.Text = "Siguiente";
            txtPersonas.Text = $"{posVisualizar}/{totalPersonas}";
            if (posVisualizar == totalPersonas)
            {
                posVisualizar = 0;
                bttVisualizar.Text = "Visualizar";
            }
        }

        private void clean_TextBox()
        {
            foreach (Control c in this.Controls)
            {
                if (c.GetType().Name == "TextBox")
                {
                    c.Text = "";
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            personas[totalPersonas++] = new Persona("Geison", "Tapia", 22, "12345678G");
            personas[totalPersonas++] = new Persona("Gio", "Siradze", 22, "87654321G");
            personas[totalPersonas++] = new Persona("Alicia", "Diego", 22, "12341234A");
            personas[totalPersonas++] = new Persona("Aarón ", "Morales", 22, "12121212A");
        }
    }
}
