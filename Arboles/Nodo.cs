using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arboles
{
    internal class Nodo
    {
        private Nodo izq, der;
        private int dato;
        public Nodo(int dato)
        {
            this.dato = dato;
        }

        public int Dato { get => dato; set => dato = value; }
        internal Nodo Izq { get => izq; set => izq = value; }
        internal Nodo Der { get => der; set => der = value; }
    }
}
