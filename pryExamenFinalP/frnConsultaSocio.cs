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
    public partial class frnConsultaSocio : Form
    {
        public frnConsultaSocio()
        {
            InitializeComponent();
        }

        private void frnConsultaSocio_Load(object sender, EventArgs e)
        {
            clsSocios ad = new clsSocios();
            ad.CargarNombres(cmbNombre);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            clsSocios ad = new clsSocios();

            ad.BuscarNombre(cmbNombre.Text);

            txtDNII.Text = ad.DNI.ToString();
            txtDomicilio.Text = ad.Domicilio;
            txtBarrio.Text = ad.IdBarrio.ToString();
            txtActividad.Text = ad.IdActividad.ToString();
            txtDeuda.Text = ad.Deuda.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbNombre.Text = "";
            txtDNII.Clear();
            txtDomicilio.Clear();
            txtBarrio.Clear();
            txtActividad.Clear();
            txtDeuda.Clear();
        }
    }
}
