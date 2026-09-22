using Ejemplo_POO.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejemplo_POO
{
    public partial class FormPrincipal : Form
    {
        Alumno[] miClase = new Alumno[10];



        int totalAlumnos = 0;

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            miClase[totalAlumnos++] = new Alumno("Geison", "geison@gmail.com", "DAW", 2);
            miClase[totalAlumnos++] = new Alumno("Gio", "gio@gmail.com", "DAW", 2);
            miClase[totalAlumnos++] = new Alumno("Alicia", "alicia@gmail.com", "DAW", 2);
            miClase[totalAlumnos++] = new Alumno("Aaron", "aaron@gmail.com", "DAW", 2);
            miClase[totalAlumnos++] = new Alumno("Pablo", "pablo@gmail.com", "DAW", 1);
            Program.profes[Program.totalProfes++] = new Profesor("Luis", "luis@gmail.com", "Sistemas");
            Program.profes[Program.totalProfes++] = new Profesor("Begoña", "begoña@gmail.com", "Programación");
            Program.profes[Program.totalProfes++] = new Tutor("Anabel", "anabel@gmail.com", "Redes","ASIR2");

            for (int i = 0; i < totalAlumnos; i++)
            {
                lstAlumnos.Items.Add(miClase[i].Nombre);
            }

            for (int i = 0; i < Program.totalProfes; i++)
            {
                lstProfesores.Items.Add(Program.profes[i].Nombre);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int curso = Convert.ToInt32(txtCurso.Text);
            miClase[totalAlumnos] = new Alumno(txtNombre.Text, txtEmail.Text, txtCiclo.Text, curso);
            lstAlumnos.Items.Add(miClase[totalAlumnos].Nombre);
            totalAlumnos++;

            clean_TextBox();
        }

        private void bttEliminar_Click(object sender, EventArgs e)
        {
            int pos = lstAlumnos.SelectedIndex;
            for (int i = pos; i <= totalAlumnos - 1; i++)
                miClase[i] = miClase[i + 1];
            miClase[totalAlumnos - 1] = null;
            totalAlumnos--;
            lstAlumnos.Items.RemoveAt(pos);
            clean_TextBox();
        }

        private void clean_TextBox()
        {
            foreach (Control c in grpDatos.Controls)
            {
                if (c.GetType().Name == "TextBox")
                {
                    c.Text = "";
                }
            }
        }

        private void lstAlumnos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstAlumnos_Click(object sender, EventArgs e)
        {
            int pos = lstAlumnos.SelectedIndex;
            if (pos < 0) return;
            txtNombre.Text = miClase[pos].Nombre;
            txtEmail.Text = miClase[pos].Email;
            txtCiclo.Text = miClase[pos].Ciclo;
            txtCurso.Text = Convert.ToString(miClase[pos].Curso);

            if (miClase[pos].Tutor != null)
            {
                txtTutor.Text = miClase[pos].Tutor.Nombre;
                bttQuitarTutor.Enabled = true;
            }
            else
            {
                txtTutor.Text = null;
                bttQuitarTutor.Enabled = false;
            }
        }

        private void profesoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProfesores ventanaProfe = new FormProfesores();
            // ventanaProfe.Show();
            ventanaProfe.ShowDialog(); // no se puede usar otra ventana que no sea esta
            if (Program.totalProfes == 0) return;
            lstProfesores.Items.Clear();
            for (int i = 0; i < Program.totalProfes; i++)
            {
                lstProfesores.Items.Add(Program.profes[i].Nombre);
            }

        }

        private void bttAñadirTutor_Click(object sender, EventArgs e)
        {
            int posAl = lstAlumnos.SelectedIndex;
            int posPr = lstProfesores.SelectedIndex;

            if (miClase[posAl].Tutor == null)
            {
                if (Program.profes[posPr] is Tutor)
                {
                    miClase[posAl].Tutor = (Tutor)Program.profes[posPr];
                    txtTutor.Text = miClase[posAl].Tutor.Nombre;
                    bttQuitarTutor.Enabled = true;
                }
                else {
                    MessageBox.Show($"Profesor: {Program.profes[posPr].Nombre} no es Tutor");
                }
            }
            else
            {
                MessageBox.Show($"{miClase[posAl].Nombre} ya tiene un tutor");
            }
            // clean_TextBox();
        }

        private void bttQuitarTutor_Click(object sender, EventArgs e)
        {
            int posAl = lstAlumnos.SelectedIndex;
            if (miClase[posAl].Tutor == null)
            {
                MessageBox.Show($"{miClase[posAl].Nombre} no tiene tutor");
            }
            else {
                miClase[posAl].Tutor = null;
                txtTutor.Text = "";
            }
        }
    }
}
