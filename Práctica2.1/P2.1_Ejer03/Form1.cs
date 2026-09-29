using P2._1_Ejer03.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P2._1_Ejer03
{
    public partial class Form1 : Form
    {
        Mesa[] mesas = new Mesa[10]; // Suponiendo que hay 10 mesas
        int ttlMesas = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] ingredientes = new string[] { "Anchoas" , "Queso Extra", "Jamon"};
            mesas[ttlMesas] = new Mesa(1, new Pedido("Normal", "Tropical", "Mediano", ingredientes));
            lstPendienteServir.Items.Add(mesas[ttlMesas].Numero);
            ttlMesas++;
            ingredientes = new string[] { "Atún", "Aceitunas", "Jamon" };
            mesas[ttlMesas] = new Mesa(2, new Pedido("Fina", "Mixta", "Grande", ingredientes));
            lstPendienteServir.Items.Add(mesas[ttlMesas].Numero);
            ttlMesas++;
            ingredientes = new string[] { "Bacon" };
            mesas[ttlMesas] = new Mesa(3, new Pedido("Normal", "Ninguna", "Mediano", ingredientes));
            lstPendienteServir.Items.Add(mesas[ttlMesas].Numero);
            ttlMesas++;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void bttNueva_Click(object sender, EventArgs e)
        {
            if (txtNumMesa.Text == "") {
                MessageBox.Show("Obligatorio el número de mesa");
                return;
            }
            int numMesa = int.Parse(txtNumMesa.Text);
            string tipoMasa = "";
            string ensalada = cbbEnsalada.Text;
            string refresco = "";
            
            int ttlIngredientes = 0;
            //string[] ingredientes = new string[7];

           

            if (rdbNormal.Checked)
            {
                tipoMasa = "Normal";
            }
            else if (rdbFina.Checked)
            {
                tipoMasa = "Fina";
            }
            else if (rdbExtraGruesa.Checked)
            {
                tipoMasa = "Extra Gruesa";
            }
            if (tipoMasa == "") {
                MessageBox.Show("Por favor, seleccione un tipo de masa.");
                return;
            }

            if (ensalada == "")
            {
                MessageBox.Show("Por favor, seleccione una ensalada.");
                return;
            }

            if (rdbMediano.Checked)
            {
                refresco = "Mediano";
            }
            else if (rdbGrande.Checked)
            {
                refresco = "Grande";
            }
            if (refresco== "")
            {
                MessageBox.Show("Por favor, seleccione un refresco");
                return;
            }

            string textoIngredientes = "";
            foreach (Control c in grpIngredientes.Controls)
            {
                if (c.GetType().Name == "CheckBox")
                {
                    if(((CheckBox)c).Checked)
                    {
                        ttlIngredientes++;
                        textoIngredientes += ((CheckBox)c).Text + ",";
                    }
                }
            }

            textoIngredientes = textoIngredientes.TrimEnd(',');
            string[] ingredientes = textoIngredientes.Split(',');
            Pedido p = new Pedido(tipoMasa,ensalada,refresco, ingredientes);
            mesas[ttlMesas] = new Mesa(numMesa, p);
            lstPendienteServir.Items.Add(mesas[ttlMesas].Numero);
            ttlMesas++;
            


        }

        private void bttServida_Click(object sender, EventArgs e)
        {
            int pos = lstPendienteServir.SelectedIndex;
            if (pos >= 0)
            {
                for (int i = pos; i < ttlMesas - 1; i++)
                {
                    mesas[i] = mesas[i + 1];
                }
                mesas[ttlMesas - 1] = null;
                ttlMesas--;
                txtPedido.Text = "";
                lstPendienteServir.Items.RemoveAt(pos);
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una mesa pendiente de servir.");
            }
        }

        private void lstPendienteServir_SelectedIndexChanged(object sender, EventArgs e)
        {
            int pos = lstPendienteServir.SelectedIndex;
            txtPedido.Text = $"Tipo de masa: {mesas[pos].Pedido.TipoMasa}" +
                $"\nEnsalada: {mesas[pos].Pedido.Ensalada}" +
                $"\nRefresco: {mesas[pos].Pedido.Refresco}" +
                $"\nIngredientes: {string.Join(", ", mesas[pos].Pedido.Ingredientes)}";
        }

        
    }
}
