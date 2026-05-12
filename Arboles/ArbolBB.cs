using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arboles
{
    internal class ArbolBB
    {
        Nodo raiz;

        public void Ingresar(int dato)
        {
            Nodo nuevo = new Nodo(dato);
            if(raiz == null)
            {
                raiz = nuevo;
            }
            else
            {
                Nodo valor = raiz;
                Nodo anterior = null;
                while(valor != null)
                {
                    anterior = valor;
                    if (valor.Dato > dato)
                    {
                        valor = valor.Der;
                    }
                    else
                    {
                        valor = valor.Izq;
                    }
                    if(anterior.Dato < dato)
                    {
                        anterior.Izq.Dato = dato;
                    }
                    else
                    {
                        anterior.Der.Dato = dato;
                    }
                }
            }
        }

        public void Mostrar()
        {
            if(raiz == null)
            {
                Console.WriteLine("No ha ingresado ningun dato.");
            }
            else
            {
                Nodo actual = raiz;

                while (actual != null)
                {

                }
            }
        }
    }
}
