using System;
using lista;

class Program
{
    static void Main()
    {
        var lista = new ListaSimple<int>();
        lista.Add(1);
        lista.Add(2);
        lista.Add(3);
        lista.Add(4);
        lista.Add(5);
        lista.Add(6);
        lista.Add(7);
        lista.Add(8);
        lista.Add(10);
        lista.Add(9);
        lista.AddFirst(0);

        Console.WriteLine("Contenido de ListaSimple<int>:");
        foreach (var v in lista)
        {
            Console.WriteLine(v);
        }

        lista.Remove(0);
        Console.WriteLine("Tras eliminar :");
        Console.WriteLine(lista);

        Console.WriteLine("Pulsa una tecla para salir...");
        Console.ReadKey();
    }
}