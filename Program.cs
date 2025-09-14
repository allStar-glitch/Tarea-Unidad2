// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        Producto producto1 = new Producto("Tenis", 1, 2500.75, 5);  

        Console.WriteLine("****Prueba de producto****");

        producto1.setPrecio(-1000);
        producto1.setStock(-7);

        producto1.DescontarStock(2);
        producto1.DescontarStock(10);
        producto1.DescontarStock(-15);

        producto1.MostrarProducto();

        Console.WriteLine("\n\n****Fin de prueba... Enter para salir****");
        Console.ReadKey();
    }
}

