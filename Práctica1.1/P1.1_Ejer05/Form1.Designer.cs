namespace P1._1_Ejer05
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtNotas = new System.Windows.Forms.TextBox();
            this.bttOrdenar = new System.Windows.Forms.Button();
            this.bttInvertir = new System.Windows.Forms.Button();
            this.bttBuscar = new System.Windows.Forms.Button();
            this.bttLimpiar = new System.Windows.Forms.Button();
            this.lstNotas = new System.Windows.Forms.ListBox();
            this.bttExtraerNotas = new System.Windows.Forms.Button();
            this.txtNotaBuscar = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Notas(5, separadas por \',\'): ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtNotas
            // 
            this.txtNotas.Location = new System.Drawing.Point(169, 21);
            this.txtNotas.Name = "txtNotas";
            this.txtNotas.Size = new System.Drawing.Size(142, 20);
            this.txtNotas.TabIndex = 1;
            // 
            // bttOrdenar
            // 
            this.bttOrdenar.Location = new System.Drawing.Point(69, 53);
            this.bttOrdenar.Name = "bttOrdenar";
            this.bttOrdenar.Size = new System.Drawing.Size(75, 23);
            this.bttOrdenar.TabIndex = 2;
            this.bttOrdenar.Text = "Ordenar";
            this.bttOrdenar.UseVisualStyleBackColor = true;
            this.bttOrdenar.Click += new System.EventHandler(this.bttOrdenar_Click);
            // 
            // bttInvertir
            // 
            this.bttInvertir.Location = new System.Drawing.Point(169, 53);
            this.bttInvertir.Name = "bttInvertir";
            this.bttInvertir.Size = new System.Drawing.Size(75, 23);
            this.bttInvertir.TabIndex = 3;
            this.bttInvertir.Text = "Invertir";
            this.bttInvertir.UseVisualStyleBackColor = true;
            this.bttInvertir.Click += new System.EventHandler(this.bttInvertir_Click);
            // 
            // bttBuscar
            // 
            this.bttBuscar.Location = new System.Drawing.Point(686, 18);
            this.bttBuscar.Name = "bttBuscar";
            this.bttBuscar.Size = new System.Drawing.Size(75, 23);
            this.bttBuscar.TabIndex = 4;
            this.bttBuscar.Text = "Buscar";
            this.bttBuscar.UseVisualStyleBackColor = true;
            this.bttBuscar.Click += new System.EventHandler(this.bttBuscar_Click);
            // 
            // bttLimpiar
            // 
            this.bttLimpiar.Location = new System.Drawing.Point(169, 84);
            this.bttLimpiar.Name = "bttLimpiar";
            this.bttLimpiar.Size = new System.Drawing.Size(75, 23);
            this.bttLimpiar.TabIndex = 5;
            this.bttLimpiar.Text = "Limpiar";
            this.bttLimpiar.UseVisualStyleBackColor = true;
            this.bttLimpiar.Click += new System.EventHandler(this.bttLimpiar_Click);
            // 
            // lstNotas
            // 
            this.lstNotas.FormattingEnabled = true;
            this.lstNotas.Location = new System.Drawing.Point(404, 21);
            this.lstNotas.Name = "lstNotas";
            this.lstNotas.Size = new System.Drawing.Size(120, 95);
            this.lstNotas.TabIndex = 6;
            // 
            // bttExtraerNotas
            // 
            this.bttExtraerNotas.Location = new System.Drawing.Point(283, 66);
            this.bttExtraerNotas.Name = "bttExtraerNotas";
            this.bttExtraerNotas.Size = new System.Drawing.Size(94, 23);
            this.bttExtraerNotas.TabIndex = 7;
            this.bttExtraerNotas.Text = "Extraer Notas";
            this.bttExtraerNotas.UseVisualStyleBackColor = true;
            this.bttExtraerNotas.Click += new System.EventHandler(this.bttExtraerNotas_Click);
            // 
            // txtNotaBuscar
            // 
            this.txtNotaBuscar.Location = new System.Drawing.Point(632, 21);
            this.txtNotaBuscar.Name = "txtNotaBuscar";
            this.txtNotaBuscar.Size = new System.Drawing.Size(36, 20);
            this.txtNotaBuscar.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(545, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Nota a Buscar: ";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(550, 53);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(0, 13);
            this.lblInfo.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNotaBuscar);
            this.Controls.Add(this.bttExtraerNotas);
            this.Controls.Add(this.lstNotas);
            this.Controls.Add(this.bttLimpiar);
            this.Controls.Add(this.bttBuscar);
            this.Controls.Add(this.bttInvertir);
            this.Controls.Add(this.bttOrdenar);
            this.Controls.Add(this.txtNotas);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNotas;
        private System.Windows.Forms.Button bttOrdenar;
        private System.Windows.Forms.Button bttInvertir;
        private System.Windows.Forms.Button bttBuscar;
        private System.Windows.Forms.Button bttLimpiar;
        private System.Windows.Forms.ListBox lstNotas;
        private System.Windows.Forms.Button bttExtraerNotas;
        private System.Windows.Forms.TextBox txtNotaBuscar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblInfo;
    }
}

