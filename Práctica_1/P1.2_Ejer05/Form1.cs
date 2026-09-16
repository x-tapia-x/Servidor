using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace P1._2_Ejer05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bttLimpiar_Click(object sender, EventArgs e)
        {
            txtEuros.Text = "";
            txtPesetas.Text = "";
        }

        private void bttConvertir_Click(object sender, EventArgs e)
        {
            Double euros, pesetas;
            const Double cambio = 166.386;
            if (txtEuros.Text == "" && txtPesetas.Text == "")
            {
                lblInfo.Text = "No tiene Texto ninguno";
            }
            else {
                if (txtEuros.Text != "" && txtPesetas.Text != "")
                {
                    lblInfo.Text = "Ambos tienen valor";
                }
                else
                {
                    if (Double.TryParse(txtEuros.Text, out euros))
                    { 
                        pesetas = euros * cambio;
                        txtPesetas.Text = $"{pesetas:F3}";
                    }
                    else
                    {
                        if (txtEuros.Text != "")
                        {
                            lblInfo.Text = $"Texto no permitido {txtEuros.Text}";
                        }
                        else {
                            if (Double.TryParse(txtPesetas.Text, out pesetas))
                            {
                                euros = pesetas / cambio;
                                txtEuros.Text = $"{euros:F2}";
                            }
                            else
                            {
                                lblInfo.Text = $"Texto no permitido {txtPesetas.Text}";
                            }
                        }
                        
                    }
                }
            }
            
        }
    }
}
