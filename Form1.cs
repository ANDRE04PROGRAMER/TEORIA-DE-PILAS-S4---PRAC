using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PILA___STACK__LIFO__SEM4_PRAC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Pila p = new Pila();

        private void btnApilar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre.");
                txtNombre.Clear();
                txtNombre.Focus();

            }
            else
            {
                lstBox.Items.Clear();
                p.Push(txtNombre.Text.Trim());
                p.Mostrar(lstBox);
                txtNombre.Clear();
                txtNombre.Focus();
            }
        }

        private void btnDesapilar_Click(object sender, EventArgs e)
        {
            lstBox.Items.Clear();
            p.Pop();
            p.Mostrar(lstBox);
            txtNombre.Clear();
            txtNombre.Focus();
        }

        private void btnVistazo_Click(object sender, EventArgs e)
        {
            p.Peek();
        }

        private void btnCantidad_Click(object sender, EventArgs e)
        {
            p.Count();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            p.Clear();
            lstBox.Items.Clear();
            p.Mostrar(lstBox);
            txtNombre.Clear();
            txtNombre.Focus();
        }
    }
}
