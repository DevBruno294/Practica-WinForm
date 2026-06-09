using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formulario1Clean
{
    public partial class frDatosPersonales : Form
    {
        public frDatosPersonales()
        {
            InitializeComponent();
        }



        private void btnAceptar_Click(object sender, EventArgs e)
        {
            txtResultado.Text =
                "Nombre y Apellido : " + txtNombre.Text + " " + txtApellido.Text + "\r\n" +
                "Edad: " + txtEdad.Text + "\r\n" +
                "Dirección: " + txtDireccion.Text;
            if (txtApellido.Text == "")
            {
                txtApellido.BackColor = Color.Red;
                txtResultado.Text = "Falta completar el campo 'Apellido'";
            }
            else
            {
                txtApellido.BackColor = System.Drawing.SystemColors.Control;
            }
            if (txtNombre.Text == "")
            {
                txtNombre.BackColor = Color.Red;
                txtResultado.Text = "Falta completar el campo 'Nombre'";
            }
            else
            {
                txtNombre.BackColor = System.Drawing.SystemColors.Control;
            }
            if (txtEdad.Text == "")
            {
                txtEdad.BackColor = Color.Red;
                txtResultado.Text = "Falta completar el campo 'Edad'";
            }
            else
            {
                txtEdad.BackColor = System.Drawing.SystemColors.Control;
            }
            if (txtDireccion.Text == "")
            {
                txtDireccion.BackColor = Color.Red;
                txtResultado.Text = "Falta completar el campo 'Direccion'";
            }
            else
            {
                txtDireccion.BackColor = System.Drawing.SystemColors.Control;
            }

        }

        private void txtEdad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 || e.KeyChar > 59) && e.KeyChar != 8)
                e.Handled = true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
