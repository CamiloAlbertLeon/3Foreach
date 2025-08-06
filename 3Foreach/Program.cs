using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Programa
{
    public static void Main()
    {
        string[] productos = { "Pcgamer", "RTX5090", "Monitor", "Teclado" };
        double[] precios = { 1200.50, 25.99, 45.00, 220.75 };

        Console.WriteLine("Lista de productos y precios:");
        for (int i = 0; i < productos.Length; i++)
        {
            Console.WriteLine($"{productos[i]} - ${precios[i]}");
        }
    }
}
