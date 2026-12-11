using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryExamenFinalP
{
    public partial class frmListadoBarrio : Form
    {
        public frmListadoBarrio()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void frmListadoBarrio_Load(object sender, EventArgs e)
        {
            clsSocios x = new clsSocios();
            x.CargarBarrio(cmbBarrio);
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            clsSocios x = new clsSocios();

            x.ListarBarrio(dgvBarrio, Convert.ToInt32(cmbBarrio.SelectedValue));

            txtCantidad.Text = x.Cantidad.ToString();
            txtTotalDeuda.Text = x.TotalDeuda.ToString();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            printDocument1.Print();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            clsSocios x = new clsSocios();
            x.ImprimirBarrio(e, Convert.ToInt32(cmbBarrio.SelectedValue));
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            SaveFileDialog objArchivo = new SaveFileDialog();

            objArchivo.Title = "Seleccione carpeta y escriba el nombre del archivo";
            objArchivo.RestoreDirectory = true;
            objArchivo.Filter = "Archivos separado por coma (*.csv)|*.csv|Archivos de texto (*.txt)|*.txt";

            if (objArchivo.ShowDialog() == DialogResult.OK)
            {
                clsSocios x = new clsSocios();
                x.ReporteBarrio(objArchivo.FileName, Convert.ToInt32(cmbBarrio.SelectedValue));
            }
        }
    }
}
