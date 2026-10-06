using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaQuesos.models;

namespace TiendaQuesos
{
    public partial class FrmTienda : Form
    {
        private int x;
        private int y;

        public FrmTienda()
        {
            InitializeComponent();
            this.Show();
            x  = this.Location.X + 10;
            y = this.Location.Y + 60;
        }

        private void pedidoToolStripMenuItem_Click(object sender, EventArgs e)
        {                  
            FrmNuevaPartida nuevaPartida = new FrmNuevaPartida(x,y);            
            nuevaPartida.Show();
        }

        private void revisarCaducidadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCaducidad revisarCaducidad = new FrmCaducidad();
            revisarCaducidad.Location = new Point(x, y);
            revisarCaducidad.ShowDialog();
            FullShop();
        }


        private void FullShop() { 
            for (int i=Program.Tienda.Count;i<Program.LIMITSHOP;i++)
            {
                try
                {
                    Queso q = Program.Almacen.Dequeue();
                    Program.Tienda.Add(q);
                }
                catch (InvalidOperationException e)
                {
                    return;
                }
            }
           
        }

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmStockTienda st = new FrmStockTienda();
            st.Location = new Point(x, y);
            st.ShowDialog();
        }

        private void tiendaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
