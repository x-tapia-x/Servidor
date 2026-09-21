namespace Ejemplo_POO
{
    partial class FormProfesores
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
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.bttEliminar = new System.Windows.Forms.Button();
            this.rdbTutor = new System.Windows.Forms.RadioButton();
            this.bttAnadir = new System.Windows.Forms.Button();
            this.txtCurso = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtEspecialidad = new System.Windows.Forms.TextBox();
            this.lblEspecialidad = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.bttEliminar);
            this.grpDatos.Controls.Add(this.rdbTutor);
            this.grpDatos.Controls.Add(this.bttAnadir);
            this.grpDatos.Controls.Add(this.txtCurso);
            this.grpDatos.Controls.Add(this.label4);
            this.grpDatos.Controls.Add(this.txtEspecialidad);
            this.grpDatos.Controls.Add(this.lblEspecialidad);
            this.grpDatos.Controls.Add(this.txtEmail);
            this.grpDatos.Controls.Add(this.label2);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.label1);
            this.grpDatos.Location = new System.Drawing.Point(60, 49);
            this.grpDatos.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.grpDatos.Size = new System.Drawing.Size(315, 183);
            this.grpDatos.TabIndex = 3;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos Profesores";
            // 
            // bttEliminar
            // 
            this.bttEliminar.Location = new System.Drawing.Point(238, 84);
            this.bttEliminar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.bttEliminar.Name = "bttEliminar";
            this.bttEliminar.Size = new System.Drawing.Size(59, 35);
            this.bttEliminar.TabIndex = 10;
            this.bttEliminar.Text = "Eliminar";
            this.bttEliminar.UseVisualStyleBackColor = true;
            // 
            // rdbTutor
            // 
            this.rdbTutor.AutoSize = true;
            this.rdbTutor.Location = new System.Drawing.Point(114, 120);
            this.rdbTutor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rdbTutor.Name = "rdbTutor";
            this.rdbTutor.Size = new System.Drawing.Size(50, 17);
            this.rdbTutor.TabIndex = 11;
            this.rdbTutor.TabStop = true;
            this.rdbTutor.Text = "Tutor";
            this.rdbTutor.UseVisualStyleBackColor = true;
            this.rdbTutor.CheckedChanged += new System.EventHandler(this.rdbTutor_CheckedChanged);
            // 
            // bttAnadir
            // 
            this.bttAnadir.Location = new System.Drawing.Point(238, 36);
            this.bttAnadir.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.bttAnadir.Name = "bttAnadir";
            this.bttAnadir.Size = new System.Drawing.Size(59, 37);
            this.bttAnadir.TabIndex = 9;
            this.bttAnadir.Text = "Añadir";
            this.bttAnadir.UseVisualStyleBackColor = true;
            this.bttAnadir.Click += new System.EventHandler(this.bttAnadir_Click);
            // 
            // txtCurso
            // 
            this.txtCurso.Location = new System.Drawing.Point(85, 147);
            this.txtCurso.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCurso.Name = "txtCurso";
            this.txtCurso.Size = new System.Drawing.Size(127, 20);
            this.txtCurso.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 150);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Curso:";
            // 
            // txtEspecialidad
            // 
            this.txtEspecialidad.Location = new System.Drawing.Point(85, 84);
            this.txtEspecialidad.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEspecialidad.Name = "txtEspecialidad";
            this.txtEspecialidad.Size = new System.Drawing.Size(127, 20);
            this.txtEspecialidad.TabIndex = 6;
            // 
            // lblEspecialidad
            // 
            this.lblEspecialidad.AutoSize = true;
            this.lblEspecialidad.Location = new System.Drawing.Point(14, 84);
            this.lblEspecialidad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEspecialidad.Name = "lblEspecialidad";
            this.lblEspecialidad.Size = new System.Drawing.Size(73, 13);
            this.lblEspecialidad.TabIndex = 5;
            this.lblEspecialidad.Text = "Especialidad: ";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(85, 57);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(127, 20);
            this.txtEmail.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Email:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(85, 31);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(127, 20);
            this.txtNombre.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre: ";
            // 
            // FormProfesores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 494);
            this.Controls.Add(this.grpDatos);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormProfesores";
            this.Text = "Profesores";
            this.Load += new System.EventHandler(this.FormSegundo_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Button bttEliminar;
        private System.Windows.Forms.Button bttAnadir;
        private System.Windows.Forms.TextBox txtCurso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtEspecialidad;
        private System.Windows.Forms.Label lblEspecialidad;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdbTutor;
    }
}