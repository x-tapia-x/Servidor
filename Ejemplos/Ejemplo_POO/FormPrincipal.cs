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

        Profesor[] profes = new Profesor[10];
        int totalAlumnos = 0;
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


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
            txtNombre.Text = miClase[pos].Nombre;
            txtEmail.Text = miClase[pos].Email;
            txtCiclo.Text = miClase[pos].Ciclo;
            txtCurso.Text = Convert.ToString(miClase[pos].Curso);
            
        }

        private void profesoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProfesores ventanaProfe = new FormProfesores();
            ventanaProfe.Show();
            // ventanaProfe.ShowDialog(); // no se puede usar otra ventana que no sea esta
        }
    }
}
