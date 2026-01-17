using ListasEnlazadasDobles.Clases;
using ListasEnlazadasDobles.Clases;
using ListasEnlazadasDobles.Clases;

ListaEnlazadaDoble listaEnlazadaDoble = new ListaEnlazadaDoble();
listaEnlazadaDoble.AgregarAlInicio(new Nodo(10));
listaEnlazadaDoble.AgregarAlFinal(new Nodo(20));
listaEnlazadaDoble.AgregarAlInicio(new Nodo(30));
listaEnlazadaDoble.AgregarAlInicio(new Nodo(40));
listaEnlazadaDoble.AgregarAlFinal(new Nodo(50));
listaEnlazadaDoble.AgregarAlInicio(new Nodo(50));
listaEnlazadaDoble.AgregarAlFinal(new Nodo(50));
listaEnlazadaDoble.AgregarAlInicio(new Nodo(50));

listaEnlazadaDoble.ImprimirAscendente();
listaEnlazadaDoble.InsertarEnPosicion(new Nodo(99), 3); 
Console.WriteLine("Después de insertar en la posición 3 desde CABEZA:");

listaEnlazadaDoble.InsertarEnPosicionDesdeLaCola(new Nodo(12), 3);
Console.WriteLine("Después de insertar en posición 3 desde COLA:");
listaEnlazadaDoble.ImprimirAscendente();

listaEnlazadaDoble.EliminarNodoEnPosicionDesdeCabeza(2);
Console.WriteLine("Después de eliminar en la posición 2 desde CABEZA:");
listaEnlazadaDoble.ImprimirAscendente();

listaEnlazadaDoble.EliminarNodoEnPosicionDesdeCabeza(4);
Console.WriteLine("Después de eliminar en la posición 4 desde COLA:");
listaEnlazadaDoble.ImprimirAscendente();