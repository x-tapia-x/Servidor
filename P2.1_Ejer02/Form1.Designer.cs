namespace P2._1_Ejer02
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
            this.grpInfoPais = new System.Windows.Forms.GroupBox();
            this.lstPaisesPorLetra = new System.Windows.Forms.ListBox();
            this.lstPaises = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPais = new System.Windows.Forms.TextBox();
            this.txtSaludo = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtLetraPais = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.bttBuscar = new System.Windows.Forms.Button();
            this.bttNuevoPais = new System.Windows.Forms.Button();
            this.grpInfoPais.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInfoPais
            // 
            this.grpInfoPais.Controls.Add(this.txtSaludo);
            this.grpInfoPais.Controls.Add(this.txtPais);
            this.grpInfoPais.Controls.Add(this.label2);
            this.grpInfoPais.Controls.Add(this.label1);
            this.grpInfoPais.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInfoPais.Location = new System.Drawing.Point(179, 13);
            this.grpInfoPais.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpInfoPais.Name = "grpInfoPais";
            this.grpInfoPais.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpInfoPais.Size = new System.Drawing.Size(177, 90);
            this.grpInfoPais.TabIndex = 1;
            this.grpInfoPais.TabStop = false;
            this.grpInfoPais.Text = "País";
            // 
            // lstPaisesPorLetra
            // 
            this.lstPaisesPorLetra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstPaisesPorLetra.FormattingEnabled = true;
            this.lstPaisesPorLetra.Location = new System.Drawing.Point(382, 13);
            this.lstPaisesPorLetra.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lstPaisesPorLetra.Name = "lstPaisesPorLetra";
            this.lstPaisesPorLetra.Size = new System.Drawing.Size(134, 134);
            this.lstPaisesPorLetra.TabIndex = 3;
            this.lstPaisesPorLetra.SelectedIndexChanged += new System.EventHandler(this.lstPaisesPorLetra_SelectedIndexChanged);
            // 
            // lstPaises
            // 
            this.lstPaises.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstPaises.FormattingEnabled = true;
            this.lstPaises.Location = new System.Drawing.Point(13, 13);
            this.lstPaises.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lstPaises.Name = "lstPaises";
            this.lstPaises.Size = new System.Drawing.Size(134, 134);
            this.lstPaises.TabIndex = 4;
            this.lstPaises.SelectedIndexChanged += new System.EventHandler(this.lstPaises_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pais";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 52);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Saludo";
            // 
            // txtPais
            // 
            this.txtPais.Location = new System.Drawing.Point(60, 17);
            this.txtPais.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPais.Name = "txtPais";
            this.txtPais.Size = new System.Drawing.Size(97, 20);
            this.txtPais.TabIndex = 2;
            // 
            // txtSaludo
            // 
            this.txtSaludo.Location = new System.Drawing.Point(60, 49);
            this.txtSaludo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSaludo.Name = "txtSaludo";
            this.txtSaludo.Size = new System.Drawing.Size(97, 20);
            this.txtSaludo.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.bttBuscar);
            this.groupBox1.Controls.Add(this.txtLetraPais);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(179, 120);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(177, 66);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buscar";
            // 
            // txtLetraPais
            // 
            this.txtLetraPais.Location = new System.Drawing.Point(47, 28);
            this.txtLetraPais.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLetraPais.Name = "txtLetraPais";
            this.txtLetraPais.Size = new System.Drawing.Size(42, 20);
            this.txtLetraPais.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 31);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Letra";
            // 
            // bttBuscar
            // 
            this.bttBuscar.Location = new System.Drawing.Point(93, 28);
            this.bttBuscar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.bttBuscar.Name = "bttBuscar";
            this.bttBuscar.Size = new System.Drawing.Size(80, 22);
            this.bttBuscar.TabIndex = 3;
            this.bttBuscar.Text = "Buscar";
            this.bttBuscar.UseVisualStyleBackColor = true;
            this.bttBuscar.Click += new System.EventHandler(this.bttBuscar_Click);
            // 
            // bttNuevoPais
            // 
            this.bttNuevoPais.AccessibleRole = System.Windows.Forms.AccessibleRole.Animation;
            this.bttNuevoPais.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttNuevoPais.Location = new System.Drawing.Point(25, 151);
            this.bttNuevoPais.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.bttNuevoPais.Name = "bttNuevoPais";
            this.bttNuevoPais.Size = new System.Drawing.Size(106, 24);
            this.bttNuevoPais.TabIndex = 5;
            this.bttNuevoPais.Text = "Nuevo País";
            this.bttNuevoPais.UseVisualStyleBackColor = true;
            this.bttNuevoPais.Click += new System.EventHandler(this.bttNuevoPais_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(555, 372);
            this.Controls.Add(this.bttNuevoPais);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lstPaises);
            this.Controls.Add(this.lstPaisesPorLetra);
            this.Controls.Add(this.grpInfoPais);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Saludo en Varios Idiomas";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpInfoPais.ResumeLayout(false);
            this.grpInfoPais.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpInfoPais;
        private System.Windows.Forms.TextBox txtSaludo;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstPaisesPorLetra;
        private System.Windows.Forms.ListBox lstPaises;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button bttBuscar;
        private System.Windows.Forms.TextBox txtLetraPais;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button bttNuevoPais;
    }
}

