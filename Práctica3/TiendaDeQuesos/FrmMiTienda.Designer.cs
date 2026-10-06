namespace TiendaDeQuesos
{
    partial class frmMiTienda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMiTienda));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmiTienda = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAlmacen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiTienda,
            this.tsmiAlmacen});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsmiTienda
            // 
            this.tsmiTienda.Name = "tsmiTienda";
            this.tsmiTienda.Size = new System.Drawing.Size(55, 20);
            this.tsmiTienda.Text = "Tienda";
            this.tsmiTienda.Click += new System.EventHandler(this.tsmiTienda_Click);
            // 
            // tsmiAlmacen
            // 
            this.tsmiAlmacen.Name = "tsmiAlmacen";
            this.tsmiAlmacen.Size = new System.Drawing.Size(66, 20);
            this.tsmiAlmacen.Text = "Almacen";
            this.tsmiAlmacen.Click += new System.EventHandler(this.tsmiAlmacen_Click);
            // 
            // frmMiTienda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMiTienda";
            this.Text = "Mi Tienda";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiTienda;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlmacen;
    }
}