using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Libro
    {
        public string titulo;
        public string autor;
        public int anio;
        public int nrPag;

        public override string ToString()
        {
            return $"_____________________________________________\n" +
                   $"Título: {titulo}\n" +
                   $"Autor: {autor}\n" +
                   $"Año: {anio}\n" +
                   $"Nro. Páginas: {nrPag}\n" +
                   $"_____________________________________________\n";
        }
    }
}
