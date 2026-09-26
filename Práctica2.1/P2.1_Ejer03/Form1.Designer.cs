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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lstPendienteServir = new System.Windows.Forms.ListBox();
            this.lstPedido = new System.Windows.Forms.ListBox();
            this.bttNueva = new System.Windows.Forms.Button();
            this.bttServida = new System.Windows.Forms.Button();
            this.grpTipoMesa = new System.Windows.Forms.GroupBox();
            this.grpEnsalada = new System.Windows.Forms.GroupBox();
            this.grpRefresco = new System.Windows.Forms.GroupBox();
            this.rdbMediano = new System.Windows.Forms.RadioButton();
            this.rdbGrande = new System.Windows.Forms.RadioButton();
            this.cbbEnsalada = new System.Windows.Forms.ComboBox();
            this.rdbFina = new System.Windows.Forms.RadioButton();
            this.rdbNormal = new System.Windows.Forms.RadioButton();
            this.rdbExtraGruesa = new System.Windows.Forms.RadioButton();
            this.grpIngredientes = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.grpMesa = new System.Windows.Forms.GroupBox();
            this.lblNumMesa = new System.Windows.Forms.Label();
            this.txtNumMesa = new System.Windows.Forms.TextBox();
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
            this.grpMesas.Controls.Add(this.bttServida);
            this.grpMesas.Controls.Add(this.bttNueva);
            this.grpMesas.Controls.Add(this.lstPedido);
            this.grpMesas.Controls.Add(this.lstPendienteServir);
            this.grpMesas.Controls.Add(this.label2);
            this.grpMesas.Controls.Add(this.label1);
            this.grpMesas.Location = new System.Drawing.Point(12, 13);
            this.grpMesas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpMesas.Name = "grpMesas";
            this.grpMesas.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpMesas.Size = new System.Drawing.Size(266, 294);
            this.grpMesas.TabIndex = 0;
            this.grpMesas.TabStop = false;
            this.grpMesas.Text = "Mesas";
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(137, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pedido";
            // 
            // lstPendienteServir
            // 
            this.lstPendienteServir.FormattingEnabled = true;
            this.lstPendienteServir.Location = new System.Drawing.Point(7, 35);
            this.lstPendienteServir.Name = "lstPendienteServir";
            this.lstPendienteServir.Size = new System.Drawing.Size(120, 199);
            this.lstPendienteServir.TabIndex = 4;
            // 
            // lstPedido
            // 
            this.lstPedido.FormattingEnabled = true;
            this.lstPedido.Location = new System.Drawing.Point(140, 35);
            this.lstPedido.Name = "lstPedido";
            this.lstPedido.Size = new System.Drawing.Size(120, 199);
            this.lstPedido.TabIndex = 5;
            // 
            // bttNueva
            // 
            this.bttNueva.Location = new System.Drawing.Point(24, 250);
            this.bttNueva.Name = "bttNueva";
            this.bttNueva.Size = new System.Drawing.Size(75, 23);
            this.bttNueva.TabIndex = 6;
            this.bttNueva.Text = "Nueva";
            this.bttNueva.UseVisualStyleBackColor = true;
            // 
            // bttServida
            // 
            this.bttServida.Location = new System.Drawing.Point(162, 250);
            this.bttServida.Name = "bttServida";
            this.bttServida.Size = new System.Drawing.Size(75, 23);
            this.bttServida.TabIndex = 7;
            this.bttServida.Text = "Servida";
            this.bttServida.UseVisualStyleBackColor = true;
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
            // grpIngredientes
            // 
            this.grpIngredientes.Controls.Add(this.checkBox7);
            this.grpIngredientes.Controls.Add(this.checkBox4);
            this.grpIngredientes.Controls.Add(this.checkBox5);
            this.grpIngredientes.Controls.Add(this.checkBox6);
            this.grpIngredientes.Controls.Add(this.checkBox3);
            this.grpIngredientes.Controls.Add(this.checkBox2);
            this.grpIngredientes.Controls.Add(this.checkBox1);
            this.grpIngredientes.Location = new System.Drawing.Point(295, 159);
            this.grpIngredientes.Name = "grpIngredientes";
            this.grpIngredientes.Size = new System.Drawing.Size(266, 96);
            this.grpIngredientes.TabIndex = 4;
            this.grpIngredientes.TabStop = false;
            this.grpIngredientes.Text = "Ingredientes";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(7, 20);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(68, 17);
            this.checkBox1.TabIndex = 0;
            this.checkBox1.Text = "Anchoas";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(99, 20);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(83, 17);
            this.checkBox2.TabIndex = 1;
            this.checkBox2.Text = "Queso extra";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(190, 20);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(57, 17);
            this.checkBox3.TabIndex = 2;
            this.checkBox3.Text = "Jamón";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(190, 45);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(73, 17);
            this.checkBox4.TabIndex = 5;
            this.checkBox4.Text = "Aceitunas";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(99, 45);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(48, 17);
            this.checkBox5.TabIndex = 4;
            this.checkBox5.Text = "Atún";
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(7, 45);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(90, 17);
            this.checkBox6.TabIndex = 3;
            this.checkBox6.Text = "Champiñones";
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(7, 70);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(57, 17);
            this.checkBox7.TabIndex = 6;
            this.checkBox7.Text = "Bacon";
            this.checkBox7.UseVisualStyleBackColor = true;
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
            // lblNumMesa
            // 
            this.lblNumMesa.AutoSize = true;
            this.lblNumMesa.Location = new System.Drawing.Point(33, 21);
            this.lblNumMesa.Name = "lblNumMesa";
            this.lblNumMesa.Size = new System.Drawing.Size(88, 13);
            this.lblNumMesa.TabIndex = 0;
            this.lblNumMesa.Text = "Número de Mesa";
            // 
            // txtNumMesa
            // 
            this.txtNumMesa.Location = new System.Drawing.Point(142, 18);
            this.txtNumMesa.Name = "txtNumMesa";
            this.txtNumMesa.Size = new System.Drawing.Size(100, 20);
            this.txtNumMesa.TabIndex = 1;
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
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
        private System.Windows.Forms.ListBox lstPedido;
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
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.GroupBox grpMesa;
        private System.Windows.Forms.Label lblNumMesa;
        private System.Windows.Forms.TextBox txtNumMesa;
    }
}

