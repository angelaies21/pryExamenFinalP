namespace pryExamenFinalP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.sistemaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acercaDelDesarrollladorDlSistemaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saliToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sociosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarNuevosSociosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarSocioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoDeTodosLosSociosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoDeSociosDeudoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoDeSociosDeUnaActividadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoDeSociosDeUnBarrioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 22);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(635, 348);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sistemaToolStripMenuItem,
            this.sociosToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(636, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            this.sistemaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.acercaDelDesarrollladorDlSistemaToolStripMenuItem,
            this.saliToolStripMenuItem});
            this.sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            this.sistemaToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // acercaDelDesarrollladorDlSistemaToolStripMenuItem
            // 
            this.acercaDelDesarrollladorDlSistemaToolStripMenuItem.Name = "acercaDelDesarrollladorDlSistemaToolStripMenuItem";
            this.acercaDelDesarrollladorDlSistemaToolStripMenuItem.Size = new System.Drawing.Size(266, 22);
            this.acercaDelDesarrollladorDlSistemaToolStripMenuItem.Text = "Acerca del desarrolllador dl sistema..";
            this.acercaDelDesarrollladorDlSistemaToolStripMenuItem.Click += new System.EventHandler(this.acercaDelDesarrollladorDlSistemaToolStripMenuItem_Click);
            // 
            // saliToolStripMenuItem
            // 
            this.saliToolStripMenuItem.Name = "saliToolStripMenuItem";
            this.saliToolStripMenuItem.Size = new System.Drawing.Size(266, 22);
            this.saliToolStripMenuItem.Text = "Salir";
            this.saliToolStripMenuItem.Click += new System.EventHandler(this.saliToolStripMenuItem_Click);
            // 
            // sociosToolStripMenuItem
            // 
            this.sociosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarNuevosSociosToolStripMenuItem,
            this.buscarSocioToolStripMenuItem,
            this.consultaToolStripMenuItem,
            this.listadoDeTodosLosSociosToolStripMenuItem,
            this.listadoDeSociosDeudoresToolStripMenuItem,
            this.listadoDeSociosDeUnaActividadToolStripMenuItem,
            this.listadoDeSociosDeUnBarrioToolStripMenuItem});
            this.sociosToolStripMenuItem.Name = "sociosToolStripMenuItem";
            this.sociosToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.sociosToolStripMenuItem.Text = "Socios";
            // 
            // agregarNuevosSociosToolStripMenuItem
            // 
            this.agregarNuevosSociosToolStripMenuItem.Name = "agregarNuevosSociosToolStripMenuItem";
            this.agregarNuevosSociosToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.agregarNuevosSociosToolStripMenuItem.Text = "Agregar nuevos socios";
            this.agregarNuevosSociosToolStripMenuItem.Click += new System.EventHandler(this.agregarNuevosSociosToolStripMenuItem_Click);
            // 
            // buscarSocioToolStripMenuItem
            // 
            this.buscarSocioToolStripMenuItem.Name = "buscarSocioToolStripMenuItem";
            this.buscarSocioToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.buscarSocioToolStripMenuItem.Text = "Buscar socio";
            this.buscarSocioToolStripMenuItem.Click += new System.EventHandler(this.buscarSocioToolStripMenuItem_Click);
            // 
            // consultaToolStripMenuItem
            // 
            this.consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            this.consultaToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.consultaToolStripMenuItem.Text = "Consulta de un socio";
            this.consultaToolStripMenuItem.Click += new System.EventHandler(this.consultaToolStripMenuItem_Click);
            // 
            // listadoDeTodosLosSociosToolStripMenuItem
            // 
            this.listadoDeTodosLosSociosToolStripMenuItem.Name = "listadoDeTodosLosSociosToolStripMenuItem";
            this.listadoDeTodosLosSociosToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.listadoDeTodosLosSociosToolStripMenuItem.Text = "Listado de todos los socios";
            this.listadoDeTodosLosSociosToolStripMenuItem.Click += new System.EventHandler(this.listadoDeTodosLosSociosToolStripMenuItem_Click);
            // 
            // listadoDeSociosDeudoresToolStripMenuItem
            // 
            this.listadoDeSociosDeudoresToolStripMenuItem.Name = "listadoDeSociosDeudoresToolStripMenuItem";
            this.listadoDeSociosDeudoresToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.listadoDeSociosDeudoresToolStripMenuItem.Text = "Listado de socios deudores";
            this.listadoDeSociosDeudoresToolStripMenuItem.Click += new System.EventHandler(this.listadoDeSociosDeudoresToolStripMenuItem_Click);
            // 
            // listadoDeSociosDeUnaActividadToolStripMenuItem
            // 
            this.listadoDeSociosDeUnaActividadToolStripMenuItem.Name = "listadoDeSociosDeUnaActividadToolStripMenuItem";
            this.listadoDeSociosDeUnaActividadToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.listadoDeSociosDeUnaActividadToolStripMenuItem.Text = "Listado de socios de una actividad";
            this.listadoDeSociosDeUnaActividadToolStripMenuItem.Click += new System.EventHandler(this.listadoDeSociosDeUnaActividadToolStripMenuItem_Click);
            // 
            // listadoDeSociosDeUnBarrioToolStripMenuItem
            // 
            this.listadoDeSociosDeUnBarrioToolStripMenuItem.Name = "listadoDeSociosDeUnBarrioToolStripMenuItem";
            this.listadoDeSociosDeUnBarrioToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.listadoDeSociosDeUnBarrioToolStripMenuItem.Text = "Listado de socios de un barrio";
            this.listadoDeSociosDeUnBarrioToolStripMenuItem.Click += new System.EventHandler(this.listadoDeSociosDeUnBarrioToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(636, 372);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem sistemaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acercaDelDesarrollladorDlSistemaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saliToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sociosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarNuevosSociosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarSocioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoDeTodosLosSociosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoDeSociosDeudoresToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoDeSociosDeUnaActividadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoDeSociosDeUnBarrioToolStripMenuItem;
    }
}

