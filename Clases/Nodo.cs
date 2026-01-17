using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasEnlazadasDobles.Clases
{
    public class Nodo
    {
        public int dato;
        public Nodo siguiente;
        public Nodo anterior;
        public Nodo(int dato)
        {
            this.dato = dato;
            this.siguiente = null;
            this.anterior = null;
        }
    }
}