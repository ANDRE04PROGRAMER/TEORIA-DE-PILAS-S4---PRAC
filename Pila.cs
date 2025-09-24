using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PILA___STACK__LIFO__SEM4_PRAC
{
    internal class Pila
    {
        Nodo cima = null;
        int contador = 0;

        public void Push(string nom) //apilar
        {
            Nodo nuevo = new Nodo();
            nuevo.Nombre = nom;

            nuevo.Sgnt = cima;
            cima = nuevo;
            contador++;
        }
        public void Mostrar(ListBox list)
        {
            Nodo actual = cima;

            while (actual != null)
            {
                list.Items.Add(actual.Nombre);
                actual = actual.Sgnt;
            }
        }
        public string Pop() //desapilar
        {
            if (cima != null)
            {
                string nom = cima.Nombre;
                cima = cima.Sgnt;
                contador--;
                return nom;
            }
            return null;
        }
        public string Peek() //vistazo
        {
            if (cima != null)
            {
                MessageBox.Show($"Ultimo elemento: {cima.Nombre}");
                return cima.Nombre;
            }
            return null;
        }
        public int Count() //contador de elementos
        {
            MessageBox.Show($"Cantidad de elementos: {contador}");
            return contador;
        }
        public void Clear() //limpiar
        {
            cima = null;
            contador = 0;
        }
    }
}
