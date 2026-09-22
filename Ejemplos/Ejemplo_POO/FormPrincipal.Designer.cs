namespace Ejemplo_POO
{
    partial class FormPrincipal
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
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.bttAñadirTutor = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTutor = new System.Windows.Forms.TextBox();
            this.bttEliminar = new System.Windows.Forms.Button();
            this.bttAnadir = new System.Windows.Forms.Button();
            this.txtCurso = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCiclo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lstAlumnos = new System.Windows.Forms.ListBox();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.profesoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lstProfesores = new System.Windows.Forms.ListBox();
            this.bttQuitarTutor = new System.Windows.Forms.Button();
            this.grpDatos.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.bttQuitarTutor);
            this.grpDatos.Controls.Add(this.bttAñadirTutor);
            this.grpDatos.Controls.Add(this.label5);
            this.grpDatos.Controls.Add(this.txtTutor);
            this.grpDatos.Controls.Add(this.bttEliminar);
            this.grpDatos.Controls.Add(this.bttAnadir);
            this.grpDatos.Controls.Add(this.txtCurso);
            this.grpDatos.Controls.Add(this.label4);
            this.grpDatos.Controls.Add(this.txtCiclo);
            this.grpDatos.Controls.Add(this.label3);
            this.grpDatos.Controls.Add(this.txtEmail);
            this.grpDatos.Controls.Add(this.label2);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.label1);
            this.grpDatos.Location = new System.Drawing.Point(56, 46);
            this.grpDatos.Margin = new System.Windows.Forms.Padding(2);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Padding = new System.Windows.Forms.Padding(2);
            this.grpDatos.Size = new System.Drawing.Size(224, 260);
            this.grpDatos.TabIndex = 1;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos Alumno";
            // 
            // bttAñadirTutor
            // 
            this.bttAñadirTutor.Location = new System.Drawing.Point(17, 219);
            this.bttAñadirTutor.Name = "bttAñadirTutor";
            this.bttAñadirTutor.Size = new System.Drawing.Size(95, 23);
            this.bttAñadirTutor.TabIndex = 13;
            this.bttAñadirTutor.Text = "Añadir Tutor";
            this.bttAñadirTutor.UseVisualStyleBackColor = true;
            this.bttAñadirTutor.Click += new System.EventHandler(this.bttAñadirTutor_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 184);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Tutor:";
            // 
            // txtTutor
            // 
            this.txtTutor.Location = new System.Drawing.Point(76, 181);
            this.txtTutor.Margin = new System.Windows.Forms.Padding(2);
            this.txtTutor.Name = "txtTutor";
            this.txtTutor.Size = new System.Drawing.Size(127, 20);
            this.txtTutor.TabIndex = 11;
            // 
            // bttEliminar
            // 
            this.bttEliminar.Location = new System.Drawing.Point(102, 139);
            this.bttEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.bttEliminar.Name = "bttEliminar";
            this.bttEliminar.Size = new System.Drawing.Size(54, 20);
            this.bttEliminar.TabIndex = 10;
            this.bttEliminar.Text = "Eliminar";
            this.bttEliminar.UseVisualStyleBackColor = true;
            this.bttEliminar.Click += new System.EventHandler(this.bttEliminar_Click);
            // 
            // bttAnadir
            // 
            this.bttAnadir.Location = new System.Drawing.Point(26, 139);
            this.bttAnadir.Margin = new System.Windows.Forms.Padding(2);
            this.bttAnadir.Name = "bttAnadir";
            this.bttAnadir.Size = new System.Drawing.Size(54, 20);
            this.bttAnadir.TabIndex = 9;
            this.bttAnadir.Text = "Añadir";
            this.bttAnadir.UseVisualStyleBackColor = true;
            this.bttAnadir.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtCurso
            // 
            this.txtCurso.Location = new System.Drawing.Point(76, 111);
            this.txtCurso.Margin = new System.Windows.Forms.Padding(2);
            this.txtCurso.Name = "txtCurso";
            this.txtCurso.Size = new System.Drawing.Size(43, 20);
            this.txtCurso.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 111);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Curso:";
            // 
            // txtCiclo
            // 
            this.txtCiclo.Location = new System.Drawing.Point(76, 84);
            this.txtCiclo.Margin = new System.Windows.Forms.Padding(2);
            this.txtCiclo.Name = "txtCiclo";
            this.txtCiclo.Size = new System.Drawing.Size(127, 20);
            this.txtCiclo.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 84);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Ciclo:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(76, 57);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2);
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
            this.txtNombre.Location = new System.Drawing.Point(76, 31);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(2);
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
            // lstAlumnos
            // 
            this.lstAlumnos.FormattingEnabled = true;
            this.lstAlumnos.Location = new System.Drawing.Point(362, 46);
            this.lstAlumnos.Margin = new System.Windows.Forms.Padding(2);
            this.lstAlumnos.Name = "lstAlumnos";
            this.lstAlumnos.Size = new System.Drawing.Size(194, 186);
            this.lstAlumnos.TabIndex = 2;
            this.lstAlumnos.Click += new System.EventHandler(this.lstAlumnos_Click);
            this.lstAlumnos.SelectedIndexChanged += new System.EventHandler(this.lstAlumnos_SelectedIndexChanged);
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.profesoresToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Padding = new System.Windows.Forms.Padding(3, 1, 0, 1);
            this.menuStrip2.Size = new System.Drawing.Size(991, 24);
            this.menuStrip2.TabIndex = 5;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // profesoresToolStripMenuItem
            // 
            this.profesoresToolStripMenuItem.Name = "profesoresToolStripMenuItem";
            this.profesoresToolStripMenuItem.Size = new System.Drawing.Size(74, 22);
            this.profesoresToolStripMenuItem.Text = "Profesores";
            this.profesoresToolStripMenuItem.Click += new System.EventHandler(this.profesoresToolStripMenuItem_Click);
            // 
            // lstProfesores
            // 
            this.lstProfesores.FormattingEnabled = true;
            this.lstProfesores.Location = new System.Drawing.Point(637, 46);
            this.lstProfesores.Margin = new System.Windows.Forms.Padding(2);
            this.lstProfesores.Name = "lstProfesores";
            this.lstProfesores.Size = new System.Drawing.Size(194, 186);
            this.lstProfesores.TabIndex = 6;
            // 
            // bttQuitarTutor
            // 
            this.bttQuitarTutor.Location = new System.Drawing.Point(118, 219);
            this.bttQuitarTutor.Name = "bttQuitarTutor";
            this.bttQuitarTutor.Size = new System.Drawing.Size(95, 23);
            this.bttQuitarTutor.TabIndex = 14;
            this.bttQuitarTutor.Text = "Quitar Tutor";
            this.bttQuitarTutor.UseVisualStyleBackColor = true;
            this.bttQuitarTutor.Click += new System.EventHandler(this.bttQuitarTutor_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(991, 334);
            this.Controls.Add(this.lstProfesores);
            this.Controls.Add(this.menuStrip2);
            this.Controls.Add(this.lstAlumnos);
            this.Controls.Add(this.grpDatos);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormPrincipal";
            this.Text = "Alumno";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Button bttAnadir;
        private System.Windows.Forms.TextBox txtCurso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCiclo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bttEliminar;
        private System.Windows.Forms.ListBox lstAlumnos;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem profesoresToolStripMenuItem;
        private System.Windows.Forms.Button bttAñadirTutor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTutor;
        private System.Windows.Forms.ListBox lstProfesores;
        private System.Windows.Forms.Button bttQuitarTutor;
    }
}

