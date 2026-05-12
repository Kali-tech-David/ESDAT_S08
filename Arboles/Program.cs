using System;
using Arboles;

namespace ArbolesBin
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ArbolBB arbol = new ArbolBB();

            while (true)
            {
                Console.WriteLine("Ingrese un número para el árbol o exit para salir: ");
                string Entrada = Console.ReadLine().Trim().ToLower();
                
                if(int.TryParse(Entrada, out int num))
                {
                    arbol.Insertar(num);
                }

                if (Entrada == "exit")
                    break;

            }
            arbol.RecorrerOrden();
        }
    }
}