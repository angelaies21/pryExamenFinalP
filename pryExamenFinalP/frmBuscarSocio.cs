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
    public partial class frmBuscarSocio : Form
    {
        public frmBuscarSocio()
        {
            InitializeComponent();
        }


       
        private void frmBuscarSocio_Load(object sender, EventArgs e)
        {
            clsSocios ad = new clsSocios();

            ad.CargarBarrios(cmbBarrio);
            ad.CargarActividades(cmbAct);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            clsSocios socio = new clsSocios();

            if (txtDNI.Text == "")
            {
                MessageBox.Show("Ingrese un DNI");
                return;
            }

            string resultado = socio.Buscar(Convert.ToInt32(txtDNI.Text));

            if (resultado != "")
            {
                txtNombre.Text = socio.Nombre;
                txtDomicilio.Text = socio.Domicilio;
                txtDeuda.Text = socio.Deuda.ToString();

                cmbBarrio.SelectedValue = socio.IdBarrio;
                cmbAct.SelectedValue = socio.IdActividad;
            }
            else
            {
                MessageBox.Show("No se encontró el socio");
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            clsSocios ad = new clsSocios();

            ad.Eliminar(Convert.ToInt32(txtDNI.Text));

            txtDNI.Text = "";
            txtNombre.Text = "";
            txtDomicilio.Text = "";
            txtDeuda.Text = "";

            cmbBarrio.Text = "";
            cmbAct.Text = "";
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            clsSocios ad = new clsSocios();

            ad.Nombre = txtNombre.Text;
            ad.Domicilio = txtDomicilio.Text;
            ad.IdBarrio = Convert.ToInt32(cmbBarrio.SelectedValue);
            ad.IdActividad = Convert.ToInt32(cmbAct.SelectedValue);
            ad.Deuda = Convert.ToDecimal(txtDeuda.Text);

            ad.Modificar(Convert.ToInt32(txtDNI.Text));

            MessageBox.Show("Datos modificados correctamente");
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            txtDNI.Clear();
            txtNombre.Clear();
            txtDomicilio.Clear();
            txtDeuda.Clear();

            cmbBarrio.SelectedIndex = 0;
            cmbAct.SelectedIndex = 0;
        }
    }
}
