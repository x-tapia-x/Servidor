namespace P1._2_Ejer06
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
            this.txtRespuestas = new System.Windows.Forms.TextBox();
            this.txtBlanco = new System.Windows.Forms.TextBox();
            this.txtCorrectas = new System.Windows.Forms.TextBox();
            this.txtIncorrectas = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.bttCalcularPuntos = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblPuntuaciones = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "TOTAL RESPUESTAS:";
            // 
            // txtRespuestas
            // 
            this.txtRespuestas.Location = new System.Drawing.Point(184, 60);
            this.txtRespuestas.Name = "txtRespuestas";
            this.txtRespuestas.Size = new System.Drawing.Size(100, 20);
            this.txtRespuestas.TabIndex = 1;
            // 
            // txtBlanco
            // 
            this.txtBlanco.Location = new System.Drawing.Point(184, 138);
            this.txtBlanco.Name = "txtBlanco";
            this.txtBlanco.Size = new System.Drawing.Size(100, 20);
            this.txtBlanco.TabIndex = 2;
            // 
            // txtCorrectas
            // 
            this.txtCorrectas.Location = new System.Drawing.Point(184, 86);
            this.txtCorrectas.Name = "txtCorrectas";
            this.txtCorrectas.Size = new System.Drawing.Size(100, 20);
            this.txtCorrectas.TabIndex = 3;
            // 
            // txtIncorrectas
            // 
            this.txtIncorrectas.Location = new System.Drawing.Point(184, 112);
            this.txtIncorrectas.Name = "txtIncorrectas";
            this.txtIncorrectas.Size = new System.Drawing.Size(100, 20);
            this.txtIncorrectas.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(59, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Respuestas Correctas:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(59, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Respuestas Incorrectas:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(59, 141);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Respuestas en Blanco:";
            // 
            // bttCalcularPuntos
            // 
            this.bttCalcularPuntos.Location = new System.Drawing.Point(62, 178);
            this.bttCalcularPuntos.Name = "bttCalcularPuntos";
            this.bttCalcularPuntos.Size = new System.Drawing.Size(222, 23);
            this.bttCalcularPuntos.TabIndex = 8;
            this.bttCalcularPuntos.Text = "Calcular Puntuación";
            this.bttCalcularPuntos.UseVisualStyleBackColor = true;
            this.bttCalcularPuntos.Click += new System.EventHandler(this.bttCalcularPuntos_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(60, 228);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(0, 13);
            this.lblInfo.TabIndex = 9;
            // 
            // lblPuntuaciones
            // 
            this.lblPuntuaciones.AutoSize = true;
            this.lblPuntuaciones.Location = new System.Drawing.Point(403, 61);
            this.lblPuntuaciones.Name = "lblPuntuaciones";
            this.lblPuntuaciones.Size = new System.Drawing.Size(0, 13);
            this.lblPuntuaciones.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(61, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "NOMBRE:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(124, 31);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(160, 20);
            this.txtNombre.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblPuntuaciones);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.bttCalcularPuntos);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtIncorrectas);
            this.Controls.Add(this.txtCorrectas);
            this.Controls.Add(this.txtBlanco);
            this.Controls.Add(this.txtRespuestas);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRespuestas;
        private System.Windows.Forms.TextBox txtBlanco;
        private System.Windows.Forms.TextBox txtCorrectas;
        private System.Windows.Forms.TextBox txtIncorrectas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button bttCalcularPuntos;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblPuntuaciones;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtNombre;
    }
}

