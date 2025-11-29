using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColaEstructura
{
    public partial class Form1: Form
    {
        Cola c1;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTamaño_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCrearColar_Click(object sender, EventArgs e)
        {
            int tamaño = int.Parse(txtTamaño.Text);
            c1 = new Cola(tamaño);

        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            Producto p1;
            if (c1 == null)
            {
                MessageBox.Show("Primero debes crear la cola");

                return;
            }
            if (c1.Llena())
            {
                MessageBox.Show("Cola llena");
                return;
            }
            string codigo = txtCodigo.Text;
            string nombre = txtNombre.Text;
            int cantidad = int.Parse(txtCantidad.Text);
            double precio = double.Parse(txtPrecio.Text);
            int minimo = int.Parse(txtMinimo.Text);
            p1 = new Producto(codigo, nombre, cantidad, precio, minimo);
            c1.Agregar(p1);


        }

        private void btnDesencolar_Click(object sender, EventArgs e)
        {
            if (c1 == null)
            {
                MessageBox.Show("Primero debes crear la cola");
                return;
            }
            if (c1.Vacia())
            {
                MessageBox.Show("Cola vacia");
                return;
            }
            Producto p1 = (Producto)c1.Quitar();


        }

        private void btnVacia_Click(object sender, EventArgs e)
        {
            bool vacia = c1.Vacia();
            if (vacia)
            {
                lblResu.Text = "La cola está vacía";
            }
            else
            {
                lblResu.Text = "La cola no está vacía";
            }
        }

        private void btnLlena_Click(object sender, EventArgs e)
        {
            bool llena = c1.Llena();
            if (llena)
            {
                lblResu.Text = "La cola está llena";
            }
            else
            {
                lblResu.Text = "La cola no está llena";
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            String r= c1.Reporte();
            lblResu.Text = r;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
