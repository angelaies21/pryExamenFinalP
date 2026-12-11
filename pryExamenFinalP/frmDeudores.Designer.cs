namespace pryExamenFinalP
{
    partial class frmDeudores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDeudores));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.grbTotalDeu = new System.Windows.Forms.GroupBox();
            this.txtTotalDeuda = new System.Windows.Forms.TextBox();
            this.lblTotDeu = new System.Windows.Forms.Label();
            this.txtPromedio = new System.Windows.Forms.TextBox();
            this.lblPromDeu = new System.Windows.Forms.Label();
            this.txtMenor = new System.Windows.Forms.TextBox();
            this.lblMenDeu = new System.Windows.Forms.Label();
            this.txtMayor = new System.Windows.Forms.TextBox();
            this.lblMayDeu = new System.Windows.Forms.Label();
            this.btnListar = new System.Windows.Forms.Button();
            this.dgvDeudores = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.sfdExportar = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grbTotalDeu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeudores)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(2, 3);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(689, 651);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnImprimir
            // 
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.Location = new System.Drawing.Point(250, 554);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(4);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(161, 39);
            this.btnImprimir.TabIndex = 17;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportar.Location = new System.Drawing.Point(36, 554);
            this.btnExportar.Margin = new System.Windows.Forms.Padding(4);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(161, 39);
            this.btnExportar.TabIndex = 16;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // grbTotalDeu
            // 
            this.grbTotalDeu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.grbTotalDeu.Controls.Add(this.txtTotalDeuda);
            this.grbTotalDeu.Controls.Add(this.lblTotDeu);
            this.grbTotalDeu.Controls.Add(this.txtPromedio);
            this.grbTotalDeu.Controls.Add(this.lblPromDeu);
            this.grbTotalDeu.Controls.Add(this.txtMenor);
            this.grbTotalDeu.Controls.Add(this.lblMenDeu);
            this.grbTotalDeu.Controls.Add(this.txtMayor);
            this.grbTotalDeu.Controls.Add(this.lblMayDeu);
            this.grbTotalDeu.Location = new System.Drawing.Point(144, 312);
            this.grbTotalDeu.Margin = new System.Windows.Forms.Padding(4);
            this.grbTotalDeu.Name = "grbTotalDeu";
            this.grbTotalDeu.Padding = new System.Windows.Forms.Padding(4);
            this.grbTotalDeu.Size = new System.Drawing.Size(379, 196);
            this.grbTotalDeu.TabIndex = 15;
            this.grbTotalDeu.TabStop = false;
            this.grbTotalDeu.Text = "Totales de deudas";
            // 
            // txtTotalDeuda
            // 
            this.txtTotalDeuda.Location = new System.Drawing.Point(171, 155);
            this.txtTotalDeuda.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalDeuda.Name = "txtTotalDeuda";
            this.txtTotalDeuda.Size = new System.Drawing.Size(168, 22);
            this.txtTotalDeuda.TabIndex = 7;
            // 
            // lblTotDeu
            // 
            this.lblTotDeu.AutoSize = true;
            this.lblTotDeu.Location = new System.Drawing.Point(37, 161);
            this.lblTotDeu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotDeu.Name = "lblTotDeu";
            this.lblTotDeu.Size = new System.Drawing.Size(80, 16);
            this.lblTotDeu.TabIndex = 6;
            this.lblTotDeu.Text = "Total deuda";
            // 
            // txtPromedio
            // 
            this.txtPromedio.Location = new System.Drawing.Point(171, 114);
            this.txtPromedio.Margin = new System.Windows.Forms.Padding(4);
            this.txtPromedio.Name = "txtPromedio";
            this.txtPromedio.Size = new System.Drawing.Size(168, 22);
            this.txtPromedio.TabIndex = 5;
            // 
            // lblPromDeu
            // 
            this.lblPromDeu.AutoSize = true;
            this.lblPromDeu.Location = new System.Drawing.Point(37, 123);
            this.lblPromDeu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPromDeu.Name = "lblPromDeu";
            this.lblPromDeu.Size = new System.Drawing.Size(108, 16);
            this.lblPromDeu.TabIndex = 4;
            this.lblPromDeu.Text = "Promedio deuda";
            // 
            // txtMenor
            // 
            this.txtMenor.Location = new System.Drawing.Point(171, 76);
            this.txtMenor.Margin = new System.Windows.Forms.Padding(4);
            this.txtMenor.Name = "txtMenor";
            this.txtMenor.Size = new System.Drawing.Size(168, 22);
            this.txtMenor.TabIndex = 3;
            // 
            // lblMenDeu
            // 
            this.lblMenDeu.AutoSize = true;
            this.lblMenDeu.Location = new System.Drawing.Point(37, 85);
            this.lblMenDeu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMenDeu.Name = "lblMenDeu";
            this.lblMenDeu.Size = new System.Drawing.Size(89, 16);
            this.lblMenDeu.TabIndex = 2;
            this.lblMenDeu.Text = "Menor Deuda";
            // 
            // txtMayor
            // 
            this.txtMayor.Location = new System.Drawing.Point(171, 36);
            this.txtMayor.Margin = new System.Windows.Forms.Padding(4);
            this.txtMayor.Name = "txtMayor";
            this.txtMayor.Size = new System.Drawing.Size(168, 22);
            this.txtMayor.TabIndex = 1;
            // 
            // lblMayDeu
            // 
            this.lblMayDeu.AutoSize = true;
            this.lblMayDeu.Location = new System.Drawing.Point(37, 39);
            this.lblMayDeu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMayDeu.Name = "lblMayDeu";
            this.lblMayDeu.Size = new System.Drawing.Size(87, 16);
            this.lblMayDeu.TabIndex = 0;
            this.lblMayDeu.Text = "Mayor deuda";
            // 
            // btnListar
            // 
            this.btnListar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListar.Location = new System.Drawing.Point(456, 554);
            this.btnListar.Margin = new System.Windows.Forms.Padding(4);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(161, 39);
            this.btnListar.TabIndex = 14;
            this.btnListar.Text = "Listar";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // dgvDeudores
            // 
            this.dgvDeudores.BackgroundColor = System.Drawing.SystemColors.ScrollBar;
            this.dgvDeudores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeudores.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column6});
            this.dgvDeudores.Location = new System.Drawing.Point(36, 34);
            this.dgvDeudores.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDeudores.Name = "dgvDeudores";
            this.dgvDeudores.RowHeadersWidth = 51;
            this.dgvDeudores.Size = new System.Drawing.Size(623, 250);
            this.dgvDeudores.TabIndex = 13;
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
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // frmDeudores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(689, 652);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.grbTotalDeu);
            this.Controls.Add(this.btnListar);
            this.Controls.Add(this.dgvDeudores);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmDeudores";
            this.Text = "Socios deudores";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grbTotalDeu.ResumeLayout(false);
            this.grbTotalDeu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeudores)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.GroupBox grbTotalDeu;
        private System.Windows.Forms.TextBox txtTotalDeuda;
        private System.Windows.Forms.Label lblTotDeu;
        private System.Windows.Forms.TextBox txtPromedio;
        private System.Windows.Forms.Label lblPromDeu;
        private System.Windows.Forms.TextBox txtMenor;
        private System.Windows.Forms.Label lblMenDeu;
        private System.Windows.Forms.TextBox txtMayor;
        private System.Windows.Forms.Label lblMayDeu;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.DataGridView dgvDeudores;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.SaveFileDialog sfdExportar;
    }
}