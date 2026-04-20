using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 0;
            Pilas p = new Pilas();

            do
            {
                Console.Clear();
                Console.WriteLine("--------MENÚ DE OPCIONES--------");
                Console.WriteLine("1. Apilar Libro");
                Console.WriteLine("2. Desapilar Libro");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;

                    case 1:
                        Libro l = new Libro();

                        Console.WriteLine("Ingrese su título: ");
                        l.titulo = Console.ReadLine();
                        Console.WriteLine("Ingrese autor: ");
                        l.autor = Console.ReadLine();
                        Console.WriteLine("Ingrese Año: ");
                        l.anio = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese Nro de páginas: ");
                        l.nrPag = int.Parse(Console.ReadLine());

                        p.Apilar(l);
                        Console.WriteLine("Libro registrado correctamente");
                        break;

                    case 2:
                        Libro l2 = p.Desapilar();

                        if (l2 != null)
                        {
                            Console.WriteLine(l2);
                        }
                        else
                        {
                            Console.WriteLine("Pila Vacía");
                        }

                        Console.WriteLine(p.Desapilar());
                        break;

                    default:
                        Console.WriteLine("Opcion no válida");
                        break;
                }

                Console.ReadKey();
            } while (op != 0);
        }
    }
}
