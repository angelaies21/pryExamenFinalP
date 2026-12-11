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
    public partial class frmListadoAct : Form
    {
        public frmListadoAct()
        {
            InitializeComponent();
        }

        private void frmListadoAct_Load(object sender, EventArgs e)
        {
            clsSocios x = new clsSocios();
            x.CargarAct(cmbAct);
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            clsSocios x = new clsSocios();

            x.ListarActividad(dgvActividad, cmbAct.Text);

            txtMayor.Text = x.MayorDeuda.ToString();
            txtMenor.Text = x.MenorDeuda.ToString();
            txtPromedio.Text = x.PromedioDeuda.ToString("0.00");
            txtTotalDeuda.Text = x.TotalDeuda.ToString();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            clsSocios x = new clsSocios();
            x.ImprimirActividad(e, cmbAct.Text);
        }


        private void btnImprimir_Click(object sender, EventArgs e)
        {
            printDocument1.Print();
        }

        private void btnExportar_Click_1(object sender, EventArgs e)
        {

            sfdExportar.FileName = "ListadoActividad.csv";

            if (sfdExportar.ShowDialog() == DialogResult.OK)
            {
                clsSocios x = new clsSocios();
                x.ReporteActividad(sfdExportar.FileName, cmbAct.Text);
            }
        }
    }
}
