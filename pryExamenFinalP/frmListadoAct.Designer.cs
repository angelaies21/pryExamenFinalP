namespace pryExamenFinalP
{
    partial class frmListadoAct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListadoAct));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.grbAct = new System.Windows.Forms.GroupBox();
            this.txtTotalDeuda = new System.Windows.Forms.TextBox();
            this.lblTotDeu = new System.Windows.Forms.Label();
            this.txtPromedio = new System.Windows.Forms.TextBox();
            this.lblPromDeu = new System.Windows.Forms.Label();
            this.txtMenor = new System.Windows.Forms.TextBox();
            this.lblMenDeu = new System.Windows.Forms.Label();
            this.txtMayor = new System.Windows.Forms.TextBox();
            this.lblMayDeu = new System.Windows.Forms.Label();
            this.btnListar = new System.Windows.Forms.Button();
            this.dgvActividad = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblActividad = new System.Windows.Forms.Label();
            this.cmbAct = new System.Windows.Forms.ComboBox();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.sfdExportar = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grbAct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActividad)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-3, -5);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(488, 557);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnImprimir
            // 
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.Location = new System.Drawing.Point(182, 492);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(121, 32);
            this.btnImprimir.TabIndex = 10;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportar.Location = new System.Drawing.Point(21, 492);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(121, 32);
            this.btnExportar.TabIndex = 9;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click_1);
            // 
            // grbAct
            // 
            this.grbAct.BackColor = System.Drawing.Color.LightSteelBlue;
            this.grbAct.Controls.Add(this.txtTotalDeuda);
            this.grbAct.Controls.Add(this.lblTotDeu);
            this.grbAct.Controls.Add(this.txtPromedio);
            this.grbAct.Controls.Add(this.lblPromDeu);
            this.grbAct.Controls.Add(this.txtMenor);
            this.grbAct.Controls.Add(this.lblMenDeu);
            this.grbAct.Controls.Add(this.txtMayor);
            this.grbAct.Controls.Add(this.lblMayDeu);
            this.grbAct.Location = new System.Drawing.Point(102, 303);
            this.grbAct.Name = "grbAct";
            this.grbAct.Size = new System.Drawing.Size(284, 159);
            this.grbAct.TabIndex = 8;
            this.grbAct.TabStop = false;
            this.grbAct.Text = "Total de actividades";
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
            // btnListar
            // 
            this.btnListar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListar.Location = new System.Drawing.Point(336, 492);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(121, 32);
            this.btnListar.TabIndex = 7;
            this.btnListar.Text = "Listar";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // dgvActividad
            // 
            this.dgvActividad.BackgroundColor = System.Drawing.SystemColors.ScrollBar;
            this.dgvActividad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActividad.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column6});
            this.dgvActividad.Location = new System.Drawing.Point(21, 78);
            this.dgvActividad.Name = "dgvActividad";
            this.dgvActividad.RowHeadersWidth = 51;
            this.dgvActividad.Size = new System.Drawing.Size(447, 203);
            this.dgvActividad.TabIndex = 6;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "DNI";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Nombre";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Deuda";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 125;
            // 
            // lblActividad
            // 
            this.lblActividad.AutoSize = true;
            this.lblActividad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActividad.Location = new System.Drawing.Point(92, 28);
            this.lblActividad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblActividad.Name = "lblActividad";
            this.lblActividad.Size = new System.Drawing.Size(82, 20);
            this.lblActividad.TabIndex = 11;
            this.lblActividad.Text = "Actividad";
            // 
            // cmbAct
            // 
            this.cmbAct.FormattingEnabled = true;
            this.cmbAct.Location = new System.Drawing.Point(206, 27);
            this.cmbAct.Margin = new System.Windows.Forms.Padding(2);
            this.cmbAct.Name = "cmbAct";
            this.cmbAct.Size = new System.Drawing.Size(180, 21);
            this.cmbAct.TabIndex = 12;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // frmListadoAct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 552);
            this.Controls.Add(this.cmbAct);
            this.Controls.Add(this.lblActividad);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.grbAct);
            this.Controls.Add(this.btnListar);
            this.Controls.Add(this.dgvActividad);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmListadoAct";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Listado de actividades";
            this.Load += new System.EventHandler(this.frmListadoAct_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grbAct.ResumeLayout(false);
            this.grbAct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActividad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.GroupBox grbAct;
        private System.Windows.Forms.TextBox txtTotalDeuda;
        private System.Windows.Forms.Label lblTotDeu;
        private System.Windows.Forms.TextBox txtPromedio;
        private System.Windows.Forms.Label lblPromDeu;
        private System.Windows.Forms.TextBox txtMenor;
        private System.Windows.Forms.Label lblMenDeu;
        private System.Windows.Forms.TextBox txtMayor;
        private System.Windows.Forms.Label lblMayDeu;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.DataGridView dgvActividad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.Label lblActividad;
        private System.Windows.Forms.ComboBox cmbAct;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.SaveFileDialog sfdExportar;
    }
}