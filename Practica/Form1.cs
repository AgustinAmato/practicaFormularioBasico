using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bienvenido a tu primera App de práctica");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string edad = txtEdad.Text;

            listResultado.Items.Add("Nombre: "+ nombre);
            listResultado.Items.Add("Apellido: " + apellido);
            listResultado.Items.Add("Edad: " + edad);

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {

                txtNombre.BackColor = Color.Red;
                txtApellido.BackColor = Color.Red;
                txtEdad.BackColor = Color.Red;

            }
        }

        

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
