using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListaSimple
{
    public partial class Form1 : Form
    {
        Lista lista = new Lista();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (txtValor.Text != "")
            {
                int valor = int.Parse(txtValor.Text);
                lista.InsertarInicio(valor);
                txtValor.Clear();
                txtValor.Focus();
            }
            else
            {
                MessageBox.Show("Ingrese un valor.");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            if (txtValor.Text != "")
            {
                int valor = int.Parse(txtValor.Text);
                lista.InsertarFinal(valor);
                txtValor.Clear();
                txtValor.Focus();
            }
            else
            {
                MessageBox.Show("Ingrese un valor.");
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            lstElementos.Items.Clear();

            if (lista.EstaVacia())
            {
                MessageBox.Show("La lista está vacía.");
                return;
            }

            Nodo actual = lista.inicio;
            while (actual != null)
            {
                lstElementos.Items.Add(actual.dato);
                actual = actual.siguiente;
            }
        }
    }
}

