using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaDeQuesos.Models;

namespace TiendaDeQuesos
{
    public partial class frmStock : Form
    {
        List<Queso> quesos = new List<Queso>();

        public frmStock()
        {
            InitializeComponent();
        }

        private void Quesos_Load(object sender, EventArgs e)
        {
            // FormMiTienda miTienda = new FormMiTienda();
            // miTienda.Show();

        }

        private void bttAceptar_Click(object sender, EventArgs e)
        {
            string marca = txtMarca.Text;
            string fabricante = txtFabricante.Text;
            int lote = int.Parse(txtLote.Text);
            double peso = double.Parse(txtPeso.Text);
            DateTime fecha = dttFecha.Value;
            string origen = txtOrigen.Text;
            string procedencia = txtProcedencia.Text;

            if (rdbNormal.Checked)
            {
               /* quesos.Add(new Normal());*/
            }
            else {
                if (rdbArtesano.Checked)
                {
                    /* quesos.Add(new Artesano()); */
                }
                else
                {
                    if (rdbImportacion.Checked)
                    {
                        /* quesos.Add(new Importación()); */
                    }
                }

            }

            /* quesos.Add(new Normal()); */

        }

        private void frmStock_Load(object sender, EventArgs e)
        {

        }
    }
}
