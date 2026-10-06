namespace TiendaQuesos
{
    partial class FrmCaducidad
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lstTienda = new System.Windows.Forms.ListBox();
            this.bttEliminar = new System.Windows.Forms.Button();
            this.pctFoto = new System.Windows.Forms.PictureBox();
            this.grpData = new System.Windows.Forms.GroupBox();
            this.txtPeso = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLote = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFabricante = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.rdbImportacion = new System.Windows.Forms.RadioButton();
            this.rdbArtesano = new System.Windows.Forms.RadioButton();
            this.rdbNormal = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.grpOthers = new System.Windows.Forms.GroupBox();
            this.txtPais = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtOrigen = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctFoto)).BeginInit();
            this.grpData.SuspendLayout();
            this.grpType.SuspendLayout();
            this.grpOthers.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstTienda);
            this.groupBox1.Controls.Add(this.bttEliminar);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(201, 247);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Quesos caducados en tienda";
            // 
            // lstTienda
            // 
            this.lstTienda.FormattingEnabled = true;
            this.lstTienda.Location = new System.Drawing.Point(6, 22);
            this.lstTienda.Name = "lstTienda";
            this.lstTienda.Size = new System.Drawing.Size(180, 173);
            this.lstTienda.TabIndex = 0;
            this.lstTienda.SelectedIndexChanged += new System.EventHandler(this.lstTienda_SelectedIndexChanged);
            // 
            // bttEliminar
            // 
            this.bttEliminar.Location = new System.Drawing.Point(42, 203);
            this.bttEliminar.Name = "bttEliminar";
            this.bttEliminar.Size = new System.Drawing.Size(82, 32);
            this.bttEliminar.TabIndex = 2;
            this.bttEliminar.Text = "Eliminar";
            this.bttEliminar.UseVisualStyleBackColor = true;
            this.bttEliminar.Click += new System.EventHandler(this.bttEliminar_Click);
            // 
            // pctFoto
            // 
            this.pctFoto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pctFoto.Location = new System.Drawing.Point(219, 125);
            this.pctFoto.Name = "pctFoto";
            this.pctFoto.Size = new System.Drawing.Size(130, 134);
            this.pctFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctFoto.TabIndex = 7;
            this.pctFoto.TabStop = false;
            // 
            // grpData
            // 
            this.grpData.Controls.Add(this.txtPeso);
            this.grpData.Controls.Add(this.label4);
            this.grpData.Controls.Add(this.txtLote);
            this.grpData.Controls.Add(this.label3);
            this.grpData.Controls.Add(this.txtFabricante);
            this.grpData.Controls.Add(this.label2);
            this.grpData.Controls.Add(this.txtMarca);
            this.grpData.Controls.Add(this.label1);
            this.grpData.Location = new System.Drawing.Point(355, 12);
            this.grpData.Name = "grpData";
            this.grpData.Size = new System.Drawing.Size(301, 145);
            this.grpData.TabIndex = 5;
            this.grpData.TabStop = false;
            this.grpData.Text = "Datos";
            // 
            // txtPeso
            // 
            this.txtPeso.Location = new System.Drawing.Point(74, 106);
            this.txtPeso.Name = "txtPeso";
            this.txtPeso.Size = new System.Drawing.Size(216, 20);
            this.txtPeso.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(6, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 18);
            this.label4.TabIndex = 6;
            this.label4.Text = "Peso";
            // 
            // txtLote
            // 
            this.txtLote.Location = new System.Drawing.Point(74, 80);
            this.txtLote.Name = "txtLote";
            this.txtLote.Size = new System.Drawing.Size(216, 20);
            this.txtLote.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(6, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 4;
            this.label3.Text = "Lote";
            // 
            // txtFabricante
            // 
            this.txtFabricante.Location = new System.Drawing.Point(74, 51);
            this.txtFabricante.Name = "txtFabricante";
            this.txtFabricante.Size = new System.Drawing.Size(216, 20);
            this.txtFabricante.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(6, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Fabricante";
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(74, 25);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(216, 20);
            this.txtMarca.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(6, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Marca";
            // 
            // grpType
            // 
            this.grpType.Controls.Add(this.rdbImportacion);
            this.grpType.Controls.Add(this.rdbArtesano);
            this.grpType.Controls.Add(this.rdbNormal);
            this.grpType.Location = new System.Drawing.Point(219, 12);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(130, 107);
            this.grpType.TabIndex = 4;
            this.grpType.TabStop = false;
            this.grpType.Text = "Tipo de queso";
            // 
            // rdbImportacion
            // 
            this.rdbImportacion.AutoSize = true;
            this.rdbImportacion.Location = new System.Drawing.Point(19, 74);
            this.rdbImportacion.Name = "rdbImportacion";
            this.rdbImportacion.Size = new System.Drawing.Size(80, 17);
            this.rdbImportacion.TabIndex = 2;
            this.rdbImportacion.TabStop = true;
            this.rdbImportacion.Text = "Importación";
            this.rdbImportacion.UseVisualStyleBackColor = true;
            // 
            // rdbArtesano
            // 
            this.rdbArtesano.AutoSize = true;
            this.rdbArtesano.Location = new System.Drawing.Point(19, 51);
            this.rdbArtesano.Name = "rdbArtesano";
            this.rdbArtesano.Size = new System.Drawing.Size(67, 17);
            this.rdbArtesano.TabIndex = 1;
            this.rdbArtesano.TabStop = true;
            this.rdbArtesano.Text = "Artesano";
            this.rdbArtesano.UseVisualStyleBackColor = true;
            // 
            // rdbNormal
            // 
            this.rdbNormal.AutoSize = true;
            this.rdbNormal.Location = new System.Drawing.Point(19, 28);
            this.rdbNormal.Name = "rdbNormal";
            this.rdbNormal.Size = new System.Drawing.Size(58, 17);
            this.rdbNormal.TabIndex = 0;
            this.rdbNormal.TabStop = true;
            this.rdbNormal.Text = "Normal";
            this.rdbNormal.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(3, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 18);
            this.label6.TabIndex = 2;
            this.label6.Text = "Denominación Origen";
            // 
            // grpOthers
            // 
            this.grpOthers.Controls.Add(this.txtPais);
            this.grpOthers.Controls.Add(this.label7);
            this.grpOthers.Controls.Add(this.txtOrigen);
            this.grpOthers.Controls.Add(this.label6);
            this.grpOthers.Location = new System.Drawing.Point(355, 173);
            this.grpOthers.Name = "grpOthers";
            this.grpOthers.Size = new System.Drawing.Size(301, 86);
            this.grpOthers.TabIndex = 6;
            this.grpOthers.TabStop = false;
            // 
            // txtPais
            // 
            this.txtPais.Location = new System.Drawing.Point(120, 39);
            this.txtPais.Name = "txtPais";
            this.txtPais.Size = new System.Drawing.Size(170, 20);
            this.txtPais.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(3, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 18);
            this.label7.TabIndex = 4;
            this.label7.Text = "Procedencia";
            // 
            // txtOrigen
            // 
            this.txtOrigen.Location = new System.Drawing.Point(120, 13);
            this.txtOrigen.Name = "txtOrigen";
            this.txtOrigen.Size = new System.Drawing.Size(170, 20);
            this.txtOrigen.TabIndex = 3;
            // 
            // FrmCaducidad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(666, 272);
            this.Controls.Add(this.pctFoto);
            this.Controls.Add(this.grpData);
            this.Controls.Add(this.grpType);
            this.Controls.Add(this.grpOthers);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmCaducidad";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Revisar quesos caducados";
            this.Load += new System.EventHandler(this.FrmCaducidad_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pctFoto)).EndInit();
            this.grpData.ResumeLayout(false);
            this.grpData.PerformLayout();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.grpOthers.ResumeLayout(false);
            this.grpOthers.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lstTienda;
        private System.Windows.Forms.Button bttEliminar;
        private System.Windows.Forms.PictureBox pctFoto;
        private System.Windows.Forms.GroupBox grpData;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLote;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFabricante;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.RadioButton rdbImportacion;
        private System.Windows.Forms.RadioButton rdbArtesano;
        private System.Windows.Forms.RadioButton rdbNormal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox grpOthers;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtOrigen;
    }
}