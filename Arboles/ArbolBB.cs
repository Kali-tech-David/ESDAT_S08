using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arboles
{
    internal class ArbolBB
    {
        private Nodo raiz;

        public ArbolBB()
        {
            raiz = null;
        }

        public void Insertar(int valor)
        {
            raiz = InsertarRecursivo(raiz, valor);
        }

        public Nodo InsertarRecursivo(Nodo raiz, int v)
        {
            if (raiz == null) return new Nodo(v);

            if (raiz.Dato < v) raiz.Der = InsertarRecursivo(raiz.Der, v);
            else if (raiz.Dato > v) raiz.Izq = InsertarRecursivo(raiz.Izq, v);
            else return null;

                return raiz;
        }
        
        public void RecorrerOrden()
        {
            RecorrerInOrdenRec(raiz);
        }
        public void RecorrerInOrdenRec(Nodo r)
        {
            if( r != null)
            {
                RecorrerInOrdenRec(r.Izq);
                Console.Write(r.Dato + "");
                RecorrerInOrdenRec(r.Der);
            }
        }

        public void RecorrerPreOrdenRec(Nodo r)
        {
            if(r != null)
            {
                Console.WriteLine(r.Dato + "");
                RecorrerPreOrdenRec(r.Izq);
                RecorrerPreOrdenRec(r.Der);
            }
        }
        public void RecorrerPostOrdenRec(Nodo r)
        {
            if(r != null)
            {
                RecorrerPostOrdenRec(r.Izq);
                RecorrerPostOrdenRec(r.Der);
                Console.WriteLine(r.Dato + "");
            }
        }
           
    }
}
