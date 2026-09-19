namespace P1._1_Ejer04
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
            this.txtFrase = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lstPalabras = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bttLimpiar = new System.Windows.Forms.Button();
            this.bttMayusculas = new System.Windows.Forms.Button();
            this.bttSeparar = new System.Windows.Forms.Button();
            this.bttMinusculas = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtFrase
            // 
            this.txtFrase.Location = new System.Drawing.Point(91, 48);
            this.txtFrase.Multiline = true;
            this.txtFrase.Name = "txtFrase";
            this.txtFrase.Size = new System.Drawing.Size(140, 70);
            this.txtFrase.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Frase:";
            // 
            // lstPalabras
            // 
            this.lstPalabras.FormattingEnabled = true;
            this.lstPalabras.Location = new System.Drawing.Point(353, 48);
            this.lstPalabras.Name = "lstPalabras";
            this.lstPalabras.Size = new System.Drawing.Size(140, 147);
            this.lstPalabras.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(257, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Lista de palabras:";
            // 
            // bttLimpiar
            // 
            this.bttLimpiar.Location = new System.Drawing.Point(91, 140);
            this.bttLimpiar.Name = "bttLimpiar";
            this.bttLimpiar.Size = new System.Drawing.Size(114, 23);
            this.bttLimpiar.TabIndex = 4;
            this.bttLimpiar.Text = "Limpiar Espacios";
            this.bttLimpiar.UseVisualStyleBackColor = true;
            this.bttLimpiar.Click += new System.EventHandler(this.bttLimpiar_Click);
            // 
            // bttMayusculas
            // 
            this.bttMayusculas.Location = new System.Drawing.Point(214, 140);
            this.bttMayusculas.Name = "bttMayusculas";
            this.bttMayusculas.Size = new System.Drawing.Size(114, 23);
            this.bttMayusculas.TabIndex = 5;
            this.bttMayusculas.Text = "Mayusculas";
            this.bttMayusculas.UseVisualStyleBackColor = true;
            this.bttMayusculas.Click += new System.EventHandler(this.bttMayusculas_Click);
            // 
            // bttSeparar
            // 
            this.bttSeparar.Location = new System.Drawing.Point(91, 171);
            this.bttSeparar.Name = "bttSeparar";
            this.bttSeparar.Size = new System.Drawing.Size(114, 23);
            this.bttSeparar.TabIndex = 6;
            this.bttSeparar.Text = "Separar";
            this.bttSeparar.UseVisualStyleBackColor = true;
            this.bttSeparar.Click += new System.EventHandler(this.bttSeparar_Click);
            // 
            // bttMinusculas
            // 
            this.bttMinusculas.Location = new System.Drawing.Point(214, 171);
            this.bttMinusculas.Name = "bttMinusculas";
            this.bttMinusculas.Size = new System.Drawing.Size(114, 23);
            this.bttMinusculas.TabIndex = 7;
            this.bttMinusculas.Text = "Minusculas";
            this.bttMinusculas.UseVisualStyleBackColor = true;
            this.bttMinusculas.Click += new System.EventHandler(this.bttMinusculas_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bttMinusculas);
            this.Controls.Add(this.bttSeparar);
            this.Controls.Add(this.bttMayusculas);
            this.Controls.Add(this.bttLimpiar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lstPalabras);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFrase);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFrase;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstPalabras;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bttLimpiar;
        private System.Windows.Forms.Button bttMayusculas;
        private System.Windows.Forms.Button bttSeparar;
        private System.Windows.Forms.Button bttMinusculas;
    }
}

