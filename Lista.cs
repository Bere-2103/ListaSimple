using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSimple
{
    internal class Lista
    {
        public Nodo inicio;

        public Lista()
        {
            inicio = null;
        }

        public bool EstaVacia()
        {
            return inicio == null;
        }

        public void InsertarInicio(int valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = valor;
            nuevo.siguiente = inicio;
            inicio = nuevo;
        }

        public void InsertarFinal(int valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = valor;
            nuevo.siguiente = null;

            if (inicio == null)
            {
                inicio = nuevo;
            }
            else
            {
                Nodo actual = inicio;
                while (actual.siguiente != null)
                {
                    actual = actual.siguiente;
                }
                actual.siguiente = nuevo;
            }
        }
    }
}

