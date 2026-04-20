using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pilas
    {
        public Nodo Cima = null;

        //Apilar
        public void Apilar(Libro d)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            if (Cima == null)
            {
                Cima = nuevo;
            }
            else
            {
                nuevo.Sig = Cima;
                Cima = nuevo;
            }
        }

        //Desapilar
        public Libro Desapilar()
        {
            Libro dato = null;
            if (Cima != null)
            {
                dato = Cima.dato;
                Cima = Cima.Sig;
            }
            return dato;
        }
    }
}