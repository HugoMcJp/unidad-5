
using System;

class Program
{
    static void Main()
    {
        // Arreglos paralelos: la posición 'i' vincula cada producto con su precio
        string[] nombres = { "Laptop", "Mouse", "Teclado", "Monitor", "Audifonos", "Webcam", "USB 64GB", "Silla", "Microfono", "Tapete" };
        double[] precios = { 15500.0, 250.5, 680.0, 4200.0, 890.0, 1150.0, 180.0, 3800.0, 1400.0, 120.0 };

        // Pregunta si desea reemplazar los datos precargados por otros nuevos
        Console.Write("¿Desea ingresar los 10 productos manualmente? (s/n): ");
        string op = Console.ReadLine().ToLower();

        if (op == "s")
        {
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Nombre del producto {i + 1}: ");
                nombres[i] = Console.ReadLine();
                Console.Write($"Precio del producto {i + 1}: ");
                precios[i] = double.Parse(Console.ReadLine());
            }
        }

        int n = precios.Length; // Guarda el tamaño del arreglo (10)

        // ORDENAMIENTO BURBUJA (BUBBLE SORT) DE MENOR A MAYOR
        // Ciclo externo: controla las pasadas necesarias para ordenar todo el arreglo
        for (int i = 0; i < n - 1; i++)
        {
            // Ciclo interno: compara elementos vecinos (j y j+1).
            // Se resta 'i' porque los precios más altos ya van quedando acomodados al final
            for (int j = 0; j < n - 1 - i; j++)
            {
                // Si el precio de la izquierda es mayor que el de la derecha, los intercambia
                if (precios[j] > precios[j + 1])
                {
                    // Intercambia los precios usando una variable temporal
                    double auxPrecio = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = auxPrecio;

                    // Mueve también el nombre para mantener sincronizados ambos arreglos
                    string auxNombre = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = auxNombre;
                }
            }
        }

        // Imprime la lista completa ya ordenada desde el más barato hasta el más caro
        Console.WriteLine("\n--- INVENTARIO ORDENADO (MENOR A MAYOR) ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{nombres[i]} -> ${precios[i]}");
        }

        // Consulta rápida de extremos sin necesidad de recorrer el arreglo con otro ciclo:
        // Como ya está ordenado, el mínimo siempre está al inicio [0] y el máximo al final [n - 1]
        Console.Write("\nBuscar producto (1. Mas barato | 2. Mas caro): ");
        int buscar = int.Parse(Console.ReadLine());

        if (buscar == 1)
            Console.WriteLine($"Mas barato: {nombres[0]} (${precios[0]})");
        else if (buscar == 2)
            Console.WriteLine($"Mas caro: {nombres[n - 1]} (${precios[n - 1]})");
    }
}
