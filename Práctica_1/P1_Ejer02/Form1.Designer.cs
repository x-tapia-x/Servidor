namespace P1_Ejer02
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtGanadas = new System.Windows.Forms.TextBox();
            this.txtEmpadas = new System.Windows.Forms.TextBox();
            this.bttCalcularPuntos = new System.Windows.Forms.Button();
            this.lblPuntuaciones = new System.Windows.Forms.Label();
            this.txtEquipo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblNotis = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblNotis);
            this.groupBox1.Controls.Add(this.txtEquipo);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblPuntuaciones);
            this.groupBox1.Controls.Add(this.bttCalcularPuntos);
            this.groupBox1.Controls.Add(this.txtEmpadas);
            this.groupBox1.Controls.Add(this.txtGanadas);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(47, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(255, 348);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Puntuaciones";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ganadas:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Empatadas: ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtGanadas
            // 
            this.txtGanadas.Location = new System.Drawing.Point(115, 56);
            this.txtGanadas.Name = "txtGanadas";
            this.txtGanadas.Size = new System.Drawing.Size(100, 20);
            this.txtGanadas.TabIndex = 2;
            // 
            // txtEmpadas
            // 
            this.txtEmpadas.Location = new System.Drawing.Point(115, 86);
            this.txtEmpadas.Name = "txtEmpadas";
            this.txtEmpadas.Size = new System.Drawing.Size(100, 20);
            this.txtEmpadas.TabIndex = 3;
            // 
            // bttCalcularPuntos
            // 
            this.bttCalcularPuntos.Location = new System.Drawing.Point(96, 142);
            this.bttCalcularPuntos.Name = "bttCalcularPuntos";
            this.bttCalcularPuntos.Size = new System.Drawing.Size(119, 24);
            this.bttCalcularPuntos.TabIndex = 4;
            this.bttCalcularPuntos.Text = "Calcular puntuación";
            this.bttCalcularPuntos.UseVisualStyleBackColor = true;
            this.bttCalcularPuntos.Click += new System.EventHandler(this.bttCalcularPuntos_Click);
            // 
            // lblPuntuaciones
            // 
            this.lblPuntuaciones.AutoSize = true;
            this.lblPuntuaciones.Location = new System.Drawing.Point(26, 180);
            this.lblPuntuaciones.Name = "lblPuntuaciones";
            this.lblPuntuaciones.Size = new System.Drawing.Size(0, 13);
            this.lblPuntuaciones.TabIndex = 5;
            // 
            // txtEquipo
            // 
            this.txtEquipo.Location = new System.Drawing.Point(115, 30);
            this.txtEquipo.Name = "txtEquipo";
            this.txtEquipo.Size = new System.Drawing.Size(100, 20);
            this.txtEquipo.TabIndex = 7;
            this.txtEquipo.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Equipo:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblNotis
            // 
            this.lblNotis.AutoSize = true;
            this.lblNotis.Location = new System.Drawing.Point(18, 118);
            this.lblNotis.Name = "lblNotis";
            this.lblNotis.Size = new System.Drawing.Size(0, 13);
            this.lblNotis.TabIndex = 8;
            this.lblNotis.Click += new System.EventHandler(this.label3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bttCalcularPuntos;
        private System.Windows.Forms.TextBox txtEmpadas;
        private System.Windows.Forms.TextBox txtGanadas;
        private System.Windows.Forms.TextBox txtEquipo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPuntuaciones;
        private System.Windows.Forms.Label lblNotis;
    }
}

