using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryExamenFinalP
{
    public partial class frmDeudores : Form
    {
        public frmDeudores()
        {
            InitializeComponent();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            clsSocios x = new clsSocios();

            x.ListarDeudores(dgvDeudores);

            txtMayor.Text = x.MayorDeuda.ToString();
            txtMenor.Text = x.MenorDeuda.ToString();
            txtPromedio.Text = x.PromedioDeuda.ToString("0.00");
            txtTotalDeuda.Text = x.TotalDeuda.ToString();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            clsSocios x = new clsSocios();
            x.ImprimirDeudores(e);
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            printDocument1.Print();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            sfdExportar.FileName = "ListadoDeudores.csv";

            if (sfdExportar.ShowDialog() == DialogResult.OK)
            {
                clsSocios x = new clsSocios();
                x.ReporteDeudores(sfdExportar.FileName);
            }
        }

      


    }
}
