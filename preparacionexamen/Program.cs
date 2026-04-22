/*
 Cree un proyecto en c#, consola .NET Core tal que cree una lista enlazada simple de Gatos, es decir que el dato del nodo es tipo Gato, para esto usará clases con los siguientes nombres:
o	Gato:
    	Atributos:
    •	Nombre : string
    •	Edad : int
    •	PrecioCompra : double
o	NodoS
    	Atributos:
    •	Dato : Gato
    •	Sig : NodoS

o	ListaEnlazadaS 
    	Atributos:
    •	Primero .- Atributo que referencia al primer NodoS.
    	Métodos:
    •	Agrega2daPos( nombre: string, edad: int, precioCompra: double): void .- Método que recibe los 3 parámetros para crear un Gato. Debe agregar dichos Gato en la segunda posición de la ListaEnlazadaS. En caso que no haya NodoS se agregará en la primera.
    •	QuitaUltimo(): void .- Método que no recibe parámetros. Quita el último Gato de la lista enlazada simple.
    •	Cantidad(): int .- Método que no recibe parámetros. Retorna la cantidad de Gatos que hay en la lista enlazada simple.
    •	GetGato(posición: int): Gato .- Método que recibe de parámetro la posición de un Gato. Retorna el Gato que hay en esa posición de la lista enlazada simple.
    •	SegundaMitad(): ListaEnlazadaS .- Método que no recibe parámetros. Retorna una lista enlazada donde solo están la segunda mitad de los gatos, es decir que la primera mitad de gatos se pierden.
 */

using preparacionexamen;

ListaEnlazadaS l =  new ListaEnlazadaS();
l.Agrega2daPos("M1", 4, 100);
Console.WriteLine(l.Imprime());
l.Agrega2daPos("M4", 5, 200);
Console.WriteLine(l.Imprime());
l.Agrega2daPos("M3", 6, 300);
l.Agrega2daPos("M2", 2, 300);
Console.WriteLine(l.Imprime());
Console.WriteLine(l.Cantidad());

ListaEnlazadaS n = l.SegundaMitad();
Console.WriteLine(n.Imprime());