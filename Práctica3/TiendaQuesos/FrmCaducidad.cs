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
    public partial class FrmCaducidad : Form
    {
        public FrmCaducidad()
        {
            InitializeComponent();
        }

        private void FrmCaducidad_Load(object sender, EventArgs e)
        {
            for (int i=0;i<Program.Tienda.Count;i++)
            {
                if (Program.Tienda[i].FechaCaducidad < DateTime.Today)
                    lstTienda.Items.Add(Program.Tienda[i].Marca + " - "  + Program.Tienda[i].FechaCaducidad.Date.ToShortDateString());
            }
            grpData.Enabled = false;
            grpType.Enabled = false;
            grpOthers.Enabled = false;
        }

        private void lstTienda_SelectedIndexChanged(object sender, EventArgs e)
        {
            WriteData(Program.Tienda[lstTienda.SelectedIndex]);
        }


        private void WriteData(Queso q)
        {
            txtFabricante.Text = q.Fabricante;
            txtMarca.Text = q.Marca;
            txtLote.Text = Convert.ToString(q.Lote);
            txtPeso.Text = Convert.ToString(q.Peso);
            if (q.GetType().Name == "Queso") { 
                rdbNormal.Checked = true;
                txtPais.Clear();
                txtOrigen.Clear();
            }
            else if (q.GetType().Name == "QArtesano") {
                rdbArtesano.Checked = true;
                txtOrigen.Text = ((QArtesano)q).DenominaciónOrigen;
                txtPais.Clear();
            }
            else
            {
                rdbImportacion.Checked = true;
                txtPais.Text = ((QImportancion)q).Procedencia;
                txtOrigen.Clear();
            }
            try
            {
                pctFoto.Image = Image.FromFile("../../resources/" + q.Imagen);
            }
            catch (System.IO.FileNotFoundException e) {
                return;
            }

        }

        private void bttEliminar_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < Program.Tienda.Count; i++)
            {
                if (Program.Tienda[i].FechaCaducidad < DateTime.Today)
                {
                    Program.Tienda.RemoveAt(i);
                    i--;
                }
            }
            lstTienda.Items.Clear();
            MessageBox.Show("Quesos eliminados", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
