namespace pryExamenFinalP
{
    partial class frmListadoSocios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListadoSocios));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dgvSocios = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnListar = new System.Windows.Forms.Button();
            this.grbTotales = new System.Windows.Forms.GroupBox();
            this.txtTotalDeuda = new System.Windows.Forms.TextBox();
            this.lblTotDeu = new System.Windows.Forms.Label();
            this.txtPromedio = new System.Windows.Forms.TextBox();
            this.lblPromDeu = new System.Windows.Forms.Label();
            this.txtMenor = new System.Windows.Forms.TextBox();
            this.lblMenDeu = new System.Windows.Forms.Label();
            this.txtMayor = new System.Windows.Forms.TextBox();
            this.lblMayDeu = new System.Windows.Forms.Label();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.sfdExportar = new System.Windows.Forms.SaveFileDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSocios)).BeginInit();
            this.grbTotales.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(494, 511);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // dgvSocios
            // 
            this.dgvSocios.BackgroundColor = System.Drawing.SystemColors.ScrollBar;
            this.dgvSocios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSocios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column6});
            this.dgvSocios.Location = new System.Drawing.Point(16, 12);
            this.dgvSocios.Name = "dgvSocios";
            this.dgvSocios.Size = new System.Drawing.Size(467, 203);
            this.dgvSocios.TabIndex = 1;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "DNI";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Nombre";
            this.Column2.Name = "Column2";
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Deuda";
            this.Column6.Name = "Column6";
            // 
            // btnListar
            // 
            this.btnListar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListar.Location = new System.Drawing.Point(331, 435);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(121, 32);
            this.btnListar.TabIndex = 2;
            this.btnListar.Text = "Listar";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // grbTotales
            // 
            this.grbTotales.BackColor = System.Drawing.Color.LightSteelBlue;
            this.grbTotales.Controls.Add(this.txtTotalDeuda);
            this.grbTotales.Controls.Add(this.lblTotDeu);
            this.grbTotales.Controls.Add(this.txtPromedio);
            this.grbTotales.Controls.Add(this.lblPromDeu);
            this.grbTotales.Controls.Add(this.txtMenor);
            this.grbTotales.Controls.Add(this.lblMenDeu);
            this.grbTotales.Controls.Add(this.txtMayor);
            this.grbTotales.Controls.Add(this.lblMayDeu);
            this.grbTotales.Location = new System.Drawing.Point(97, 238);
            this.grbTotales.Name = "grbTotales";
            this.grbTotales.Size = new System.Drawing.Size(284, 159);
            this.grbTotales.TabIndex = 3;
            this.grbTotales.TabStop = false;
            this.grbTotales.Text = "Totales";
            // 
            // txtTotalDeuda
            // 
            this.txtTotalDeuda.Location = new System.Drawing.Point(128, 128);
            this.txtTotalDeuda.Name = "txtTotalDeuda";
            this.txtTotalDeuda.Size = new System.Drawing.Size(127, 20);
            this.txtTotalDeuda.TabIndex = 7;
            // 
            // lblTotDeu
            // 
            this.lblTotDeu.AutoSize = true;
            this.lblTotDeu.Location = new System.Drawing.Point(28, 131);
            this.lblTotDeu.Name = "lblTotDeu";
            this.lblTotDeu.Size = new System.Drawing.Size(64, 13);
            this.lblTotDeu.TabIndex = 6;
            this.lblTotDeu.Text = "Total deuda";
            // 
            // txtPromedio
            // 
            this.txtPromedio.Location = new System.Drawing.Point(128, 93);
            this.txtPromedio.Name = "txtPromedio";
            this.txtPromedio.Size = new System.Drawing.Size(127, 20);
            this.txtPromedio.TabIndex = 5;
            // 
            // lblPromDeu
            // 
            this.lblPromDeu.AutoSize = true;
            this.lblPromDeu.Location = new System.Drawing.Point(28, 100);
            this.lblPromDeu.Name = "lblPromDeu";
            this.lblPromDeu.Size = new System.Drawing.Size(84, 13);
            this.lblPromDeu.TabIndex = 4;
            this.lblPromDeu.Text = "Promedio deuda";
            // 
            // txtMenor
            // 
            this.txtMenor.Location = new System.Drawing.Point(128, 62);
            this.txtMenor.Name = "txtMenor";
            this.txtMenor.Size = new System.Drawing.Size(127, 20);
            this.txtMenor.TabIndex = 3;
            // 
            // lblMenDeu
            // 
            this.lblMenDeu.AutoSize = true;
            this.lblMenDeu.Location = new System.Drawing.Point(28, 69);
            this.lblMenDeu.Name = "lblMenDeu";
            this.lblMenDeu.Size = new System.Drawing.Size(72, 13);
            this.lblMenDeu.TabIndex = 2;
            this.lblMenDeu.Text = "Menor Deuda";
            // 
            // txtMayor
            // 
            this.txtMayor.Location = new System.Drawing.Point(128, 29);
            this.txtMayor.Name = "txtMayor";
            this.txtMayor.Size = new System.Drawing.Size(127, 20);
            this.txtMayor.TabIndex = 1;
            // 
            // lblMayDeu
            // 
            this.lblMayDeu.AutoSize = true;
            this.lblMayDeu.Location = new System.Drawing.Point(28, 32);
            this.lblMayDeu.Name = "lblMayDeu";
            this.lblMayDeu.Size = new System.Drawing.Size(69, 13);
            this.lblMayDeu.TabIndex = 0;
            this.lblMayDeu.Text = "Mayor deuda";
            // 
            // btnExportar
            // 
            this.btnExportar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportar.Location = new System.Drawing.Point(16, 435);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(121, 32);
            this.btnExportar.TabIndex = 4;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.Location = new System.Drawing.Point(176, 435);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(121, 32);
            this.btnImprimir.TabIndex = 5;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // frmListadoSocios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(495, 508);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.grbTotales);
            this.Controls.Add(this.btnListar);
            this.Controls.Add(this.dgvSocios);
            this.Controls.Add(this.pictureBox1);
            this.Name = "frmListadoSocios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Listado de todos los socios";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSocios)).EndInit();
            this.grbTotales.ResumeLayout(false);
            this.grbTotales.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dgvSocios;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.GroupBox grbTotales;
        private System.Windows.Forms.TextBox txtMayor;
        private System.Windows.Forms.Label lblMayDeu;
        private System.Windows.Forms.TextBox txtTotalDeuda;
        private System.Windows.Forms.Label lblTotDeu;
        private System.Windows.Forms.TextBox txtPromedio;
        private System.Windows.Forms.Label lblPromDeu;
        private System.Windows.Forms.TextBox txtMenor;
        private System.Windows.Forms.Label lblMenDeu;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.SaveFileDialog sfdExportar;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}