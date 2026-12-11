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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void agregarNuevosSociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmAgregarSocio();
            formulario.Show();
        }

        private void buscarSocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmBuscarSocio();
            formulario.Show();
        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frnConsultaSocio();
            formulario.Show();
        }

        private void saliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void listadoDeTodosLosSociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmListadoSocios();
            formulario.Show();
        }

        private void listadoDeSociosDeudoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmDeudores();
            formulario.Show();
        }

        private void listadoDeSociosDeUnaActividadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmListadoAct();
            formulario.Show();
        }

        private void listadoDeSociosDeUnBarrioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new frmListadoBarrio();
            formulario.Show();
        }

        private void acercaDelDesarrollladorDlSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema de gestión de socios.", "Acerca del sistema");
        }


    }
}
