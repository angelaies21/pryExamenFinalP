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

        clsSocios socio = new clsSocios();

        private void frnConsultaSocio_Load(object sender, EventArgs e)
        {
            
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtdni.Text == "")
            {
                MessageBox.Show("Ingrese un DNI");
                return;
            }

            socio.Buscar(Convert.ToInt32(txtdni.Text));

            if (socio.DNI == 0)
            {
                MessageBox.Show("El socio no existe");

                lblDNI.Text = "";
                lblNom.Text = "";
                lblDom.Text = "";
                lblbarrioo.Text = "";
                lblact.Text = "";
                lblDeu.Text = "";

                return;
            }

            lblDNI.Text = socio.DNI.ToString();
            lblNom.Text = socio.Nombre;
            lblDom.Text = socio.Domicilio;
            lblbarrioo.Text = socio.BuscarBarrio(socio.IdBarrio);
            lblact.Text = socio.BuscarActividad(socio.IdActividad);
            lblDeu.Text = socio.Deuda.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtdni.Clear();

            lblDNI.Text = "";
            lblNom.Text = "";
            lblDom.Text = "";
            lblbarrioo.Text = "";
            lblact.Text = "";
            lblDeu.Text = "";

            txtdni.Focus();
        }
    }
}
