using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ejemplo_Excepciones.Exceptions;

namespace Ejemplo_Excepciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bttPulsa_Click(object sender, EventArgs e)
        {
            try {
                is_valid(txtDato.Text);
                MessageBox.Show("CORRECTO", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDato.Text= "";
            }
            catch (MiEjemploException ex)
            {
                MessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Boolean is_valid(String texto)  {
            // throws MiEjemploException
            if (texto == null || texto.Length != 4) {
                throw new MiEjemploException("Texto formato incorrecto");
            }
            return true;
        }
    }
}
