using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaQuesos.exceptions;
using TiendaQuesos.models;

namespace TiendaQuesos
{
    public partial class FrmNuevaPartida : Form
    {
        string foto="";

        public FrmNuevaPartida(int x, int y)
        {
            InitializeComponent();
            this.Location = new System.Drawing.Point(x, y);
        }

        private void bttAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double peso=0;
                int lote=0;
                Queso q = null;
                ValidatingData();
                int typeCheese = ValidatingTypeCheese();
                try {                
                     peso = Convert.ToDouble(txtPeso.Text);
                }
                catch (FormatException er)
                {
                    MessageBox.Show("Peso es dato numérico", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPeso.Clear();
                    txtPeso.Focus();
                    return;
                }
                try
                {
                    lote = Convert.ToInt16(txtLote.Text);
                }
                catch (FormatException er)
                {
                    MessageBox.Show("Lote es dato numérico", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtLote.Clear();
                    txtLote.Focus();
                    return;
                }
                              
                switch (typeCheese)
                {
                    case 1:
                         q = new Queso(txtMarca.Text,txtFabricante.Text,lote,peso,foto,dtFechaCaducidad.Value);

                        break;
                    case 2:

                         q = new QArtesano(txtMarca.Text, txtFabricante.Text, lote, peso, foto, dtFechaCaducidad.Value, txtOrigen.Text);
                        break;
                    case 3:
                        q=new QImportancion(txtMarca.Text, txtFabricante.Text, lote, peso, foto, dtFechaCaducidad.Value, txtPais.Text);
                        break;
                    
                }
                if (Program.Tienda.Count==Program.LIMITSHOP)
                {
                    MessageBox.Show("Tienda llena, quesos al almacén");
                    Program.Almacen.Enqueue(q);
                }
                else
                    Program.Tienda.Add(q);
                foto = null;
                pctFoto.Image = null;
                CleanData(grpData);
                CleanData(grpOthers);
            }
            catch (ValidatingErrorException er)
            {
                MessageBox.Show("Los datos son de entrada obligatoria", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }


        
        private void pctFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.InitialDirectory = "../../resources";
            op.ShowDialog();
            foto = op.SafeFileName;
            pctFoto.Image = Image.FromFile("../../resources/"+foto);
                        
        }

        private void FrmNuevaPartida_Load(object sender, EventArgs e)
        {
            txtOrigen.Enabled = false;
            txtPais.Enabled = false;
            
        }

        private void rdbNormal_CheckedChanged(object sender, EventArgs e)
        {
            txtPais.Enabled = false;
            txtPais.Clear();
            txtOrigen.Enabled = false;
            txtOrigen.Clear();
        }

        private void rdbArtesano_CheckedChanged(object sender, EventArgs e)
        {
            txtPais.Enabled = false;
            txtOrigen.Enabled = true;
            txtPais.Clear();
            txtOrigen.Clear();
        }

        private void rdbImportacion_CheckedChanged(object sender, EventArgs e)
        {
            txtPais.Enabled = true;
            txtOrigen.Enabled = false;
            txtPais.Clear();
            txtOrigen.Clear();
        }






        private void ValidatingData()
        {
            foreach (Control box in grpData.Controls)
                if (box is TextBox)
                    if (box.Text=="")
                        throw new ValidatingErrorException("Datos obligatorios");


        }

        private int ValidatingTypeCheese()
        {
            if (rdbNormal.Checked)
                return 1;
            if (rdbArtesano.Checked) 
                if (txtOrigen.Text != "")
                    return 2;
                else
                    throw new ValidatingErrorException("Orgien del queso es dato obligatorio");
            if (rdbImportacion.Checked)
                if(txtPais.Text!="")
                    return 3;
                else
                    throw new ValidatingErrorException("País de procedencia del queso es dato obligatorio");
            throw new ValidatingErrorException("Tipo de queso es dato obligatorio");
        }
       
        private void CleanData(GroupBox grp)
        {
            foreach (Control box in grp.Controls)
                if (box is TextBox)
                    box.Text = "";
        }
    }
}
