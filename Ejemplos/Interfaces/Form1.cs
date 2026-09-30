using Interfaces.interfaces;
using Interfaces.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<ICaducable> listado = new List<ICaducable>();
            listado.Add(new Medicamento());
            listado.Add(new Alimento());
            listado[0].esta_Caducado();
            listado[1].esta_Caducado();
        }
    }
}
