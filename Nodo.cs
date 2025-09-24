using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILA___STACK__LIFO__SEM4_PRAC
{
    internal class Nodo
    {
        private string nombre;
        private Nodo sgnt;

        public string Nombre { get => nombre; set => nombre = value; }
        internal Nodo Sgnt { get => sgnt; set => sgnt = value; }
    }
}
