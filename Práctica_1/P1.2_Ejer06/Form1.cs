using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P1._2_Ejer06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bttCalcularPuntos_Click(object sender, EventArgs e)
        {
            String nombre;
            int respuestas, correctas, incorrectas, blancos;
            double puntos;
            nombre = txtNombre.Text;
            if (!int.TryParse(txtRespuestas.Text, out respuestas))
            {
                lblInfo.Text = $"Caracteres no permitidos: {txtCorrectas.Text}";
                return;
            }
            if (!int.TryParse(txtCorrectas.Text, out correctas)) {
                lblInfo.Text = $"Caracteres no permitidos: {txtCorrectas.Text}";
                return;
            }
            if (!int.TryParse(txtIncorrectas.Text, out incorrectas))
            {
                lblInfo.Text = $"Caracteres no permitidos: {txtIncorrectas.Text}";
                return;
            }
            if (!int.TryParse(txtBlanco.Text, out blancos))
            {
                lblInfo.Text = $"Caracteres no permitidos: {txtBlanco.Text}";
                return;
            }

            if (respuestas != correctas + incorrectas + blancos) {
                lblInfo.Text = $"Número total de respuestas no coinciden: {txtRespuestas.Text} - {correctas + incorrectas + blancos}";
            }
            else
            {
                puntos = ((correctas * 4) - (incorrectas * 1.5) - (blancos * 0.5));
                lblPuntuaciones.Text = $"{lblPuntuaciones.Text}\n{nombre}: {puntos}";
                lblInfo.Text = "";
                txtRespuestas.Text = "";
                txtCorrectas.Text = "";
                txtIncorrectas.Text = "";
                txtBlanco.Text = "";
                txtNombre.Text = "";
            }

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
