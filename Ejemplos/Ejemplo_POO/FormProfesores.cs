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
    public partial class FormProfesores: Form
    {

        public FormProfesores()
        {
            InitializeComponent();
        }

        private void FormSegundo_Load(object sender, EventArgs e)
        {
            //Formprofes ventanaProfe = new Formprofes;
        }

        private void bttAnadir_Click(object sender, EventArgs e)
        {
            if (rdbTutor.Checked == false){
                Program.profes[Program.totalProfes] = new Profesor(txtNombre.Text, txtEmail.Text, txtEspecialidad.Text);

            } else {
                Program.profes[Program.totalProfes] = new Tutor(txtNombre.Text, txtEmail.Text, txtEspecialidad.Text, txtCurso.Text);
            }
            Program.totalProfes++;

            txtNombre.Text = "";
            txtEmail.Text = "";
            txtEspecialidad.Text = "";
            txtCurso.Text = "";
        }

        private void MsgBox(string v)
        {
            throw new NotImplementedException();
        }

        private void rdbTutor_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbTutor.Checked == false) return;
            txtCurso.Enabled = true;
        }
    }
}
