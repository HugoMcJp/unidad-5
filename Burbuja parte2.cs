uusing System;

class Program
{
    static void Main()
    {
        string[] nombres = { "Laptop", "Mouse", "Teclado", "Monitor", "Audifonos", "Webcam", "USB 64GB", "Silla", "Microfono", "Tapete" };
        double[] precios = { 15500.0, 250.5, 680.0, 4200.0, 890.0, 1150.0, 180.0, 3800.0, 1400.0, 120.0 };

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

        int n = precios.Length;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (precios[j] > precios[j + 1])
                {
                    double auxPrecio = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = auxPrecio;

                    string auxNombre = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = auxNombre;
                }
            }
        }

        Console.WriteLine("\n--- INVENTARIO ORDENADO (MENOR A MAYOR) ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{nombres[i]} -> ${precios[i]}");
        }

        Console.Write("\nBuscar producto (1. Mas barato | 2. Mas caro): ");
        int buscar = int.Parse(Console.ReadLine());

        if (buscar == 1)
            Console.WriteLine($"Mas barato: {nombres[0]} (${precios[0]})");
        else if (buscar == 2)
            Console.WriteLine($"Mas caro: {nombres[n - 1]} (${precios[n - 1]})");
    }
}