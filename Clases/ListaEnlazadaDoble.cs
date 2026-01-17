using ListasEnlazadasDobles.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasEnlazadasDobles.Clases
{
    public class ListaEnlazadaDoble
    {
        public Nodo cabeza;
        public Nodo cola;
        public ListaEnlazadaDoble()
        {
            this.cabeza = null;
            this.cola = null;
        }


        public void AgregarAlInicio(Nodo nuevoNodo)
        {
            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                cola = nuevoNodo;
            }
            else
            {
                nuevoNodo.siguiente = cabeza;
                cabeza.anterior = nuevoNodo;
                cabeza = nuevoNodo;
            }
        }

        public void AgregarAlFinal(Nodo nuevoNodo)
        {
            if (cola == null)
            {
                cabeza = nuevoNodo;
                cola = nuevoNodo;
            }
            else
            {
                nuevoNodo.anterior = cola;
                cola.siguiente = nuevoNodo;
                cola = nuevoNodo;
            }
        }

        public void ImprimirAscendente()
        {
            Nodo carrito = cabeza;
            while (carrito != null)
            {
                Console.WriteLine(carrito.dato);
                carrito = carrito.siguiente;
            }
        }

        public void ImprimirDescendente()
        {
            Nodo carrito = cola;
            while (carrito != null)
            {
                Console.WriteLine(carrito.dato);
                carrito = carrito.anterior;
            }
        }


        public void InsertarEnPosicion(Nodo nuevoNodo, int posicion)
        {
            if (posicion == 1)
            {
                AgregarAlInicio(nuevoNodo);
                return;
            }
            int contador = 1;
            Nodo carrito = cabeza;
            while (carrito != null && contador < posicion)
            {
                carrito = carrito.siguiente;
                contador++;
            }
            if (carrito == null)
            {
                AgregarAlFinal(nuevoNodo);
            }
            else
            {
                nuevoNodo.anterior = carrito.anterior;
                nuevoNodo.siguiente = carrito;
                carrito.anterior.siguiente = nuevoNodo;
                carrito.anterior = nuevoNodo;
            }

        }
        public void InsertarEnPosicionDesdeLaCola(Nodo nuevoNodo, int posicion)
        {
            if (posicion == 1)
            {
                AgregarAlFinal(nuevoNodo);
                return;
            }
            int contador = 1;
            Nodo carrito = cola;
            while (carrito != null && contador < posicion)
            {
                carrito = carrito.anterior;
                contador++;
            }
            if (carrito == null)
            {
                AgregarAlInicio(nuevoNodo);
            }
            else
            {
                nuevoNodo.siguiente = carrito.siguiente;
                nuevoNodo.anterior = carrito;
                carrito.siguiente.anterior = nuevoNodo;
                carrito.siguiente = nuevoNodo;

                //nuevoNodo.anterior = carrito.anterior;
                //nuevoNodo.siguiente = carrito;
                //carrito.anterior.siguiente = nuevoNodo;
                //carrito.anterior = nuevoNodo;
            }

        }
        public void EliminarNodoEnPosicionDesdeCabeza(int posicion)
        {
            if (cabeza == null) return;
            if (posicion == 1)
            {
                cabeza = cabeza.siguiente;
                if (cabeza != null)
                    cabeza.anterior = null;
                else
                    cola = null;
                return;
            }
            int contador = 1;
            Nodo carrito = cabeza;
            while (carrito != null && contador < posicion)
            {
                carrito = carrito.siguiente;
                contador++;
            }
            if (carrito != null)
            {
                if (carrito.siguiente != null)
                    carrito.siguiente.anterior = carrito.anterior;
                else
                    cola = carrito.anterior;
                if (carrito.anterior != null)
                    carrito.anterior.siguiente = carrito.siguiente;
            }
        }

        public void EliminarNodoEnPosicionDesdeCola(int posicion)
        {
            if (cola == null) return;
            if (posicion == 1)
            {
                cola = cola.anterior;
                if (cola != null)
                    cola.siguiente = null;
                else
                    cabeza = null;
                return;
            }
            int contador = 1;
            Nodo carrito = cola;
            while (carrito != null && contador < posicion)
            {
                carrito = carrito.anterior;
                contador++;
            }
            if (carrito != null)
            {
                if (carrito.anterior != null)
                    carrito.anterior.siguiente = carrito.siguiente;
                else
                    cabeza = carrito.siguiente;
                if (carrito.siguiente != null)
                    carrito.siguiente.anterior = carrito.anterior;
            }
        }
    }

}


