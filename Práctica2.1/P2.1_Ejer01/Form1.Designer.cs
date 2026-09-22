namespace P2._1_Ejer01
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtDNI = new System.Windows.Forms.TextBox();
            this.bttIntroducir = new System.Windows.Forms.Button();
            this.bttVisualizar = new System.Windows.Forms.Button();
            this.txtPersonas = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(54, 48);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(54, 96);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Apellidos:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(54, 146);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Edad:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(54, 194);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "DNI:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(190, 42);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(6);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(338, 31);
            this.txtNombre.TabIndex = 4;
            // 
            // txtApellidos
            // 
            this.txtApellidos.Location = new System.Drawing.Point(190, 90);
            this.txtApellidos.Margin = new System.Windows.Forms.Padding(6);
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(456, 31);
            this.txtApellidos.TabIndex = 5;
            // 
            // txtEdad
            // 
            this.txtEdad.Location = new System.Drawing.Point(190, 140);
            this.txtEdad.Margin = new System.Windows.Forms.Padding(6);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(78, 31);
            this.txtEdad.TabIndex = 6;
            // 
            // txtDNI
            // 
            this.txtDNI.Location = new System.Drawing.Point(190, 188);
            this.txtDNI.Margin = new System.Windows.Forms.Padding(6);
            this.txtDNI.Name = "txtDNI";
            this.txtDNI.Size = new System.Drawing.Size(196, 31);
            this.txtDNI.TabIndex = 7;
            // 
            // bttIntroducir
            // 
            this.bttIntroducir.Location = new System.Drawing.Point(158, 258);
            this.bttIntroducir.Margin = new System.Windows.Forms.Padding(6);
            this.bttIntroducir.Name = "bttIntroducir";
            this.bttIntroducir.Size = new System.Drawing.Size(150, 44);
            this.bttIntroducir.TabIndex = 8;
            this.bttIntroducir.Text = "Introducir";
            this.bttIntroducir.UseVisualStyleBackColor = true;
            this.bttIntroducir.Click += new System.EventHandler(this.bttIntroducir_Click);
            // 
            // bttVisualizar
            // 
            this.bttVisualizar.Location = new System.Drawing.Point(382, 258);
            this.bttVisualizar.Margin = new System.Windows.Forms.Padding(6);
            this.bttVisualizar.Name = "bttVisualizar";
            this.bttVisualizar.Size = new System.Drawing.Size(150, 44);
            this.bttVisualizar.TabIndex = 9;
            this.bttVisualizar.Text = "Visualizar";
            this.bttVisualizar.UseVisualStyleBackColor = true;
            this.bttVisualizar.Click += new System.EventHandler(this.bttVisualizar_Click);
            // 
            // txtPersonas
            // 
            this.txtPersonas.Location = new System.Drawing.Point(240, 335);
            this.txtPersonas.Margin = new System.Windows.Forms.Padding(6);
            this.txtPersonas.Name = "txtPersonas";
            this.txtPersonas.Size = new System.Drawing.Size(196, 31);
            this.txtPersonas.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 744);
            this.Controls.Add(this.txtPersonas);
            this.Controls.Add(this.bttVisualizar);
            this.Controls.Add(this.bttIntroducir);
            this.Controls.Add(this.txtDNI);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtApellidos);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtDNI;
        private System.Windows.Forms.Button bttIntroducir;
        private System.Windows.Forms.Button bttVisualizar;
        private System.Windows.Forms.TextBox txtPersonas;
    }
}

