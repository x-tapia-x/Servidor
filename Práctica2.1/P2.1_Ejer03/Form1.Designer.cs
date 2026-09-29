namespace P2._1_Ejer03
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpMesas = new System.Windows.Forms.GroupBox();
            this.bttServida = new System.Windows.Forms.Button();
            this.bttNueva = new System.Windows.Forms.Button();
            this.lstPendienteServir = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpTipoMesa = new System.Windows.Forms.GroupBox();
            this.rdbExtraGruesa = new System.Windows.Forms.RadioButton();
            this.rdbFina = new System.Windows.Forms.RadioButton();
            this.rdbNormal = new System.Windows.Forms.RadioButton();
            this.grpEnsalada = new System.Windows.Forms.GroupBox();
            this.cbbEnsalada = new System.Windows.Forms.ComboBox();
            this.grpRefresco = new System.Windows.Forms.GroupBox();
            this.rdbGrande = new System.Windows.Forms.RadioButton();
            this.rdbMediano = new System.Windows.Forms.RadioButton();
            this.grpIngredientes = new System.Windows.Forms.GroupBox();
            this.chkIngredientes7 = new System.Windows.Forms.CheckBox();
            this.chkIngredientes6 = new System.Windows.Forms.CheckBox();
            this.chkIngredientes5 = new System.Windows.Forms.CheckBox();
            this.chkIngredientes4 = new System.Windows.Forms.CheckBox();
            this.chkIngredientes3 = new System.Windows.Forms.CheckBox();
            this.chkIngredientes2 = new System.Windows.Forms.CheckBox();
            this.chkIngredientes1 = new System.Windows.Forms.CheckBox();
            this.grpMesa = new System.Windows.Forms.GroupBox();
            this.txtNumMesa = new System.Windows.Forms.TextBox();
            this.lblNumMesa = new System.Windows.Forms.Label();
            this.txtPedido = new System.Windows.Forms.TextBox();
            this.grpMesas.SuspendLayout();
            this.grpTipoMesa.SuspendLayout();
            this.grpEnsalada.SuspendLayout();
            this.grpRefresco.SuspendLayout();
            this.grpIngredientes.SuspendLayout();
            this.grpMesa.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMesas
            // 
            this.grpMesas.Controls.Add(this.txtPedido);
            this.grpMesas.Controls.Add(this.bttServida);
            this.grpMesas.Controls.Add(this.bttNueva);
            this.grpMesas.Controls.Add(this.lstPendienteServir);
            this.grpMesas.Controls.Add(this.label2);
            this.grpMesas.Controls.Add(this.label1);
            this.grpMesas.Location = new System.Drawing.Point(12, 13);
            this.grpMesas.Margin = new System.Windows.Forms.Padding(2);
            this.grpMesas.Name = "grpMesas";
            this.grpMesas.Padding = new System.Windows.Forms.Padding(2);
            this.grpMesas.Size = new System.Drawing.Size(266, 294);
            this.grpMesas.TabIndex = 0;
            this.grpMesas.TabStop = false;
            this.grpMesas.Text = "Mesas";
            // 
            // bttServida
            // 
            this.bttServida.Location = new System.Drawing.Point(162, 250);
            this.bttServida.Name = "bttServida";
            this.bttServida.Size = new System.Drawing.Size(75, 23);
            this.bttServida.TabIndex = 7;
            this.bttServida.Text = "Servida";
            this.bttServida.UseVisualStyleBackColor = true;
            this.bttServida.Click += new System.EventHandler(this.bttServida_Click);
            // 
            // bttNueva
            // 
            this.bttNueva.Location = new System.Drawing.Point(24, 250);
            this.bttNueva.Name = "bttNueva";
            this.bttNueva.Size = new System.Drawing.Size(75, 23);
            this.bttNueva.TabIndex = 6;
            this.bttNueva.Text = "Nueva";
            this.bttNueva.UseVisualStyleBackColor = true;
            this.bttNueva.Click += new System.EventHandler(this.bttNueva_Click);
            // 
            // lstPendienteServir
            // 
            this.lstPendienteServir.FormattingEnabled = true;
            this.lstPendienteServir.Location = new System.Drawing.Point(7, 35);
            this.lstPendienteServir.Name = "lstPendienteServir";
            this.lstPendienteServir.Size = new System.Drawing.Size(120, 199);
            this.lstPendienteServir.TabIndex = 4;
            this.lstPendienteServir.SelectedIndexChanged += new System.EventHandler(this.lstPendienteServir_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(137, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pedido";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pendientes Servir";
            // 
            // grpTipoMesa
            // 
            this.grpTipoMesa.Controls.Add(this.rdbExtraGruesa);
            this.grpTipoMesa.Controls.Add(this.rdbFina);
            this.grpTipoMesa.Controls.Add(this.rdbNormal);
            this.grpTipoMesa.Location = new System.Drawing.Point(295, 13);
            this.grpTipoMesa.Name = "grpTipoMesa";
            this.grpTipoMesa.Size = new System.Drawing.Size(130, 140);
            this.grpTipoMesa.TabIndex = 1;
            this.grpTipoMesa.TabStop = false;
            this.grpTipoMesa.Text = "Tipo de Masa";
            // 
            // rdbExtraGruesa
            // 
            this.rdbExtraGruesa.AutoSize = true;
            this.rdbExtraGruesa.Location = new System.Drawing.Point(6, 100);
            this.rdbExtraGruesa.Name = "rdbExtraGruesa";
            this.rdbExtraGruesa.Size = new System.Drawing.Size(86, 17);
            this.rdbExtraGruesa.TabIndex = 4;
            this.rdbExtraGruesa.TabStop = true;
            this.rdbExtraGruesa.Text = "Extra Gruesa";
            this.rdbExtraGruesa.UseVisualStyleBackColor = true;
            // 
            // rdbFina
            // 
            this.rdbFina.AutoSize = true;
            this.rdbFina.Location = new System.Drawing.Point(6, 65);
            this.rdbFina.Name = "rdbFina";
            this.rdbFina.Size = new System.Drawing.Size(45, 17);
            this.rdbFina.TabIndex = 3;
            this.rdbFina.TabStop = true;
            this.rdbFina.Text = "Fina";
            this.rdbFina.UseVisualStyleBackColor = true;
            // 
            // rdbNormal
            // 
            this.rdbNormal.AutoSize = true;
            this.rdbNormal.Location = new System.Drawing.Point(6, 30);
            this.rdbNormal.Name = "rdbNormal";
            this.rdbNormal.Size = new System.Drawing.Size(58, 17);
            this.rdbNormal.TabIndex = 2;
            this.rdbNormal.TabStop = true;
            this.rdbNormal.Text = "Normal";
            this.rdbNormal.UseVisualStyleBackColor = true;
            // 
            // grpEnsalada
            // 
            this.grpEnsalada.Controls.Add(this.cbbEnsalada);
            this.grpEnsalada.Location = new System.Drawing.Point(431, 13);
            this.grpEnsalada.Name = "grpEnsalada";
            this.grpEnsalada.Size = new System.Drawing.Size(130, 63);
            this.grpEnsalada.TabIndex = 2;
            this.grpEnsalada.TabStop = false;
            this.grpEnsalada.Text = "Ensalada";
            // 
            // cbbEnsalada
            // 
            this.cbbEnsalada.FormattingEnabled = true;
            this.cbbEnsalada.Items.AddRange(new object[] {
            "Tropical",
            "César",
            "Mixta",
            "Campera",
            "Ninguna"});
            this.cbbEnsalada.Location = new System.Drawing.Point(6, 23);
            this.cbbEnsalada.Name = "cbbEnsalada";
            this.cbbEnsalada.Size = new System.Drawing.Size(116, 21);
            this.cbbEnsalada.TabIndex = 4;
            // 
            // grpRefresco
            // 
            this.grpRefresco.Controls.Add(this.rdbGrande);
            this.grpRefresco.Controls.Add(this.rdbMediano);
            this.grpRefresco.Location = new System.Drawing.Point(431, 82);
            this.grpRefresco.Name = "grpRefresco";
            this.grpRefresco.Size = new System.Drawing.Size(130, 71);
            this.grpRefresco.TabIndex = 3;
            this.grpRefresco.TabStop = false;
            this.grpRefresco.Text = "Refresco";
            // 
            // rdbGrande
            // 
            this.rdbGrande.AutoSize = true;
            this.rdbGrande.Location = new System.Drawing.Point(6, 44);
            this.rdbGrande.Name = "rdbGrande";
            this.rdbGrande.Size = new System.Drawing.Size(60, 17);
            this.rdbGrande.TabIndex = 1;
            this.rdbGrande.TabStop = true;
            this.rdbGrande.Text = "Grande";
            this.rdbGrande.UseVisualStyleBackColor = true;
            // 
            // rdbMediano
            // 
            this.rdbMediano.AutoSize = true;
            this.rdbMediano.Location = new System.Drawing.Point(6, 19);
            this.rdbMediano.Name = "rdbMediano";
            this.rdbMediano.Size = new System.Drawing.Size(66, 17);
            this.rdbMediano.TabIndex = 0;
            this.rdbMediano.TabStop = true;
            this.rdbMediano.Text = "Mediano";
            this.rdbMediano.UseVisualStyleBackColor = true;
            // 
            // grpIngredientes
            // 
            this.grpIngredientes.Controls.Add(this.chkIngredientes7);
            this.grpIngredientes.Controls.Add(this.chkIngredientes6);
            this.grpIngredientes.Controls.Add(this.chkIngredientes5);
            this.grpIngredientes.Controls.Add(this.chkIngredientes4);
            this.grpIngredientes.Controls.Add(this.chkIngredientes3);
            this.grpIngredientes.Controls.Add(this.chkIngredientes2);
            this.grpIngredientes.Controls.Add(this.chkIngredientes1);
            this.grpIngredientes.Location = new System.Drawing.Point(295, 159);
            this.grpIngredientes.Name = "grpIngredientes";
            this.grpIngredientes.Size = new System.Drawing.Size(266, 96);
            this.grpIngredientes.TabIndex = 4;
            this.grpIngredientes.TabStop = false;
            this.grpIngredientes.Text = "Ingredientes";
            // 
            // chkIngredientes7
            // 
            this.chkIngredientes7.AutoSize = true;
            this.chkIngredientes7.Location = new System.Drawing.Point(7, 70);
            this.chkIngredientes7.Name = "chkIngredientes7";
            this.chkIngredientes7.Size = new System.Drawing.Size(57, 17);
            this.chkIngredientes7.TabIndex = 6;
            this.chkIngredientes7.Text = "Bacon";
            this.chkIngredientes7.UseVisualStyleBackColor = true;
            // 
            // chkIngredientes6
            // 
            this.chkIngredientes6.AutoSize = true;
            this.chkIngredientes6.Location = new System.Drawing.Point(190, 45);
            this.chkIngredientes6.Name = "chkIngredientes6";
            this.chkIngredientes6.Size = new System.Drawing.Size(73, 17);
            this.chkIngredientes6.TabIndex = 5;
            this.chkIngredientes6.Text = "Aceitunas";
            this.chkIngredientes6.UseVisualStyleBackColor = true;
            // 
            // chkIngredientes5
            // 
            this.chkIngredientes5.AutoSize = true;
            this.chkIngredientes5.Location = new System.Drawing.Point(99, 45);
            this.chkIngredientes5.Name = "chkIngredientes5";
            this.chkIngredientes5.Size = new System.Drawing.Size(48, 17);
            this.chkIngredientes5.TabIndex = 4;
            this.chkIngredientes5.Text = "Atún";
            this.chkIngredientes5.UseVisualStyleBackColor = true;
            // 
            // chkIngredientes4
            // 
            this.chkIngredientes4.AutoSize = true;
            this.chkIngredientes4.Location = new System.Drawing.Point(7, 45);
            this.chkIngredientes4.Name = "chkIngredientes4";
            this.chkIngredientes4.Size = new System.Drawing.Size(90, 17);
            this.chkIngredientes4.TabIndex = 3;
            this.chkIngredientes4.Text = "Champiñones";
            this.chkIngredientes4.UseVisualStyleBackColor = true;
            // 
            // chkIngredientes3
            // 
            this.chkIngredientes3.AutoSize = true;
            this.chkIngredientes3.Location = new System.Drawing.Point(190, 20);
            this.chkIngredientes3.Name = "chkIngredientes3";
            this.chkIngredientes3.Size = new System.Drawing.Size(57, 17);
            this.chkIngredientes3.TabIndex = 2;
            this.chkIngredientes3.Text = "Jamón";
            this.chkIngredientes3.UseVisualStyleBackColor = true;
            // 
            // chkIngredientes2
            // 
            this.chkIngredientes2.AutoSize = true;
            this.chkIngredientes2.Location = new System.Drawing.Point(99, 20);
            this.chkIngredientes2.Name = "chkIngredientes2";
            this.chkIngredientes2.Size = new System.Drawing.Size(83, 17);
            this.chkIngredientes2.TabIndex = 1;
            this.chkIngredientes2.Text = "Queso extra";
            this.chkIngredientes2.UseVisualStyleBackColor = true;
            // 
            // chkIngredientes1
            // 
            this.chkIngredientes1.AutoSize = true;
            this.chkIngredientes1.Location = new System.Drawing.Point(7, 20);
            this.chkIngredientes1.Name = "chkIngredientes1";
            this.chkIngredientes1.Size = new System.Drawing.Size(68, 17);
            this.chkIngredientes1.TabIndex = 0;
            this.chkIngredientes1.Text = "Anchoas";
            this.chkIngredientes1.UseVisualStyleBackColor = true;
            // 
            // grpMesa
            // 
            this.grpMesa.Controls.Add(this.txtNumMesa);
            this.grpMesa.Controls.Add(this.lblNumMesa);
            this.grpMesa.Location = new System.Drawing.Point(295, 262);
            this.grpMesa.Name = "grpMesa";
            this.grpMesa.Size = new System.Drawing.Size(266, 45);
            this.grpMesa.TabIndex = 5;
            this.grpMesa.TabStop = false;
            this.grpMesa.Text = "Mesa";
            // 
            // txtNumMesa
            // 
            this.txtNumMesa.Location = new System.Drawing.Point(142, 18);
            this.txtNumMesa.Name = "txtNumMesa";
            this.txtNumMesa.Size = new System.Drawing.Size(100, 20);
            this.txtNumMesa.TabIndex = 1;
            // 
            // lblNumMesa
            // 
            this.lblNumMesa.AutoSize = true;
            this.lblNumMesa.Location = new System.Drawing.Point(33, 21);
            this.lblNumMesa.Name = "lblNumMesa";
            this.lblNumMesa.Size = new System.Drawing.Size(88, 13);
            this.lblNumMesa.TabIndex = 0;
            this.lblNumMesa.Text = "Número de Mesa";
            // 
            // txtPedido
            // 
            this.txtPedido.Location = new System.Drawing.Point(140, 35);
            this.txtPedido.Multiline = true;
            this.txtPedido.Name = "txtPedido";
            this.txtPedido.Size = new System.Drawing.Size(121, 198);
            this.txtPedido.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 403);
            this.Controls.Add(this.grpMesa);
            this.Controls.Add(this.grpIngredientes);
            this.Controls.Add(this.grpRefresco);
            this.Controls.Add(this.grpEnsalada);
            this.Controls.Add(this.grpTipoMesa);
            this.Controls.Add(this.grpMesas);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Pizzeria DAW";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpMesas.ResumeLayout(false);
            this.grpMesas.PerformLayout();
            this.grpTipoMesa.ResumeLayout(false);
            this.grpTipoMesa.PerformLayout();
            this.grpEnsalada.ResumeLayout(false);
            this.grpRefresco.ResumeLayout(false);
            this.grpRefresco.PerformLayout();
            this.grpIngredientes.ResumeLayout(false);
            this.grpIngredientes.PerformLayout();
            this.grpMesa.ResumeLayout(false);
            this.grpMesa.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMesas;
        private System.Windows.Forms.Button bttServida;
        private System.Windows.Forms.Button bttNueva;
        private System.Windows.Forms.ListBox lstPendienteServir;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpTipoMesa;
        private System.Windows.Forms.GroupBox grpEnsalada;
        private System.Windows.Forms.GroupBox grpRefresco;
        private System.Windows.Forms.RadioButton rdbGrande;
        private System.Windows.Forms.RadioButton rdbMediano;
        private System.Windows.Forms.RadioButton rdbExtraGruesa;
        private System.Windows.Forms.RadioButton rdbFina;
        private System.Windows.Forms.RadioButton rdbNormal;
        private System.Windows.Forms.ComboBox cbbEnsalada;
        private System.Windows.Forms.GroupBox grpIngredientes;
        private System.Windows.Forms.CheckBox chkIngredientes7;
        private System.Windows.Forms.CheckBox chkIngredientes6;
        private System.Windows.Forms.CheckBox chkIngredientes5;
        private System.Windows.Forms.CheckBox chkIngredientes4;
        private System.Windows.Forms.CheckBox chkIngredientes3;
        private System.Windows.Forms.CheckBox chkIngredientes2;
        private System.Windows.Forms.CheckBox chkIngredientes1;
        private System.Windows.Forms.GroupBox grpMesa;
        private System.Windows.Forms.Label lblNumMesa;
        private System.Windows.Forms.TextBox txtNumMesa;
        private System.Windows.Forms.TextBox txtPedido;
    }
}

