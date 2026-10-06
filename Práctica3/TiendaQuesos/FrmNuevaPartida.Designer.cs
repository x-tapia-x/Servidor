namespace TiendaQuesos
{
    partial class FrmNuevaPartida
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
            this.grpType = new System.Windows.Forms.GroupBox();
            this.rdbImportacion = new System.Windows.Forms.RadioButton();
            this.rdbArtesano = new System.Windows.Forms.RadioButton();
            this.rdbNormal = new System.Windows.Forms.RadioButton();
            this.grpData = new System.Windows.Forms.GroupBox();
            this.dtFechaCaducidad = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPeso = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLote = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFabricante = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpOthers = new System.Windows.Forms.GroupBox();
            this.txtPais = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtOrigen = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.pctFoto = new System.Windows.Forms.PictureBox();
            this.bttAdd = new System.Windows.Forms.Button();
            this.grpType.SuspendLayout();
            this.grpData.SuspendLayout();
            this.grpOthers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctFoto)).BeginInit();
            this.SuspendLayout();
            // 
            // grpType
            // 
            this.grpType.Controls.Add(this.rdbImportacion);
            this.grpType.Controls.Add(this.rdbArtesano);
            this.grpType.Controls.Add(this.rdbNormal);
            this.grpType.Location = new System.Drawing.Point(12, 12);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(130, 107);
            this.grpType.TabIndex = 0;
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
            this.rdbImportacion.CheckedChanged += new System.EventHandler(this.rdbImportacion_CheckedChanged);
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
            this.rdbArtesano.CheckedChanged += new System.EventHandler(this.rdbArtesano_CheckedChanged);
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
            this.rdbNormal.CheckedChanged += new System.EventHandler(this.rdbNormal_CheckedChanged);
            // 
            // grpData
            // 
            this.grpData.Controls.Add(this.dtFechaCaducidad);
            this.grpData.Controls.Add(this.label5);
            this.grpData.Controls.Add(this.txtPeso);
            this.grpData.Controls.Add(this.label4);
            this.grpData.Controls.Add(this.txtLote);
            this.grpData.Controls.Add(this.label3);
            this.grpData.Controls.Add(this.txtFabricante);
            this.grpData.Controls.Add(this.label2);
            this.grpData.Controls.Add(this.txtMarca);
            this.grpData.Controls.Add(this.label1);
            this.grpData.Location = new System.Drawing.Point(151, 12);
            this.grpData.Name = "grpData";
            this.grpData.Size = new System.Drawing.Size(301, 166);
            this.grpData.TabIndex = 1;
            this.grpData.TabStop = false;
            this.grpData.Text = "Datos";
            // 
            // dtFechaCaducidad
            // 
            this.dtFechaCaducidad.Location = new System.Drawing.Point(74, 132);
            this.dtFechaCaducidad.Name = "dtFechaCaducidad";
            this.dtFechaCaducidad.Size = new System.Drawing.Size(169, 20);
            this.dtFechaCaducidad.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(6, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 18);
            this.label5.TabIndex = 8;
            this.label5.Text = "Caducidad";
            // 
            // txtPeso
            // 
            this.txtPeso.Location = new System.Drawing.Point(74, 106);
            this.txtPeso.Name = "txtPeso";
            this.txtPeso.Size = new System.Drawing.Size(170, 20);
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
            this.txtLote.Size = new System.Drawing.Size(170, 20);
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
            this.txtFabricante.Size = new System.Drawing.Size(170, 20);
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
            this.txtMarca.Size = new System.Drawing.Size(170, 20);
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
            // grpOthers
            // 
            this.grpOthers.Controls.Add(this.txtPais);
            this.grpOthers.Controls.Add(this.label7);
            this.grpOthers.Controls.Add(this.txtOrigen);
            this.grpOthers.Controls.Add(this.label6);
            this.grpOthers.Location = new System.Drawing.Point(151, 184);
            this.grpOthers.Name = "grpOthers";
            this.grpOthers.Size = new System.Drawing.Size(301, 75);
            this.grpOthers.TabIndex = 2;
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
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(3, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 18);
            this.label6.TabIndex = 2;
            this.label6.Text = "Denominación Origen";
            // 
            // pctFoto
            // 
            this.pctFoto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pctFoto.Location = new System.Drawing.Point(12, 125);
            this.pctFoto.Name = "pctFoto";
            this.pctFoto.Size = new System.Drawing.Size(130, 134);
            this.pctFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctFoto.TabIndex = 3;
            this.pctFoto.TabStop = false;
            this.pctFoto.Click += new System.EventHandler(this.pctFoto_Click);
            // 
            // bttAdd
            // 
            this.bttAdd.Location = new System.Drawing.Point(160, 275);
            this.bttAdd.Name = "bttAdd";
            this.bttAdd.Size = new System.Drawing.Size(89, 30);
            this.bttAdd.TabIndex = 4;
            this.bttAdd.Text = "Aceptar";
            this.bttAdd.UseVisualStyleBackColor = true;
            this.bttAdd.Click += new System.EventHandler(this.bttAdd_Click);
            // 
            // FrmNuevaPartida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(469, 317);
            this.Controls.Add(this.bttAdd);
            this.Controls.Add(this.pctFoto);
            this.Controls.Add(this.grpOthers);
            this.Controls.Add(this.grpData);
            this.Controls.Add(this.grpType);
            this.Name = "FrmNuevaPartida";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Alta quesos partida nueva";
            this.Load += new System.EventHandler(this.FrmNuevaPartida_Load);
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.grpData.ResumeLayout(false);
            this.grpData.PerformLayout();
            this.grpOthers.ResumeLayout(false);
            this.grpOthers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctFoto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.RadioButton rdbImportacion;
        private System.Windows.Forms.RadioButton rdbArtesano;
        private System.Windows.Forms.RadioButton rdbNormal;
        private System.Windows.Forms.GroupBox grpData;
        private System.Windows.Forms.DateTimePicker dtFechaCaducidad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLote;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFabricante;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpOthers;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtOrigen;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pctFoto;
        private System.Windows.Forms.Button bttAdd;
    }
}