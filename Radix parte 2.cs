using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de ventas a generar: ");
        int n = int.Parse(Console.ReadLine());

        int[] folios = new int[n];
        string[] descripciones = new string[n];
        Random rnd = new Random();

        string[] conceptos = { "Venta Laptop", "Venta Monitor", "Venta Teclado", "Venta Mouse", "Venta Impresora", "Venta Disco SSD" };

        for (int i = 0; i < n; i++)
        {
            folios[i] = rnd.Next(100, 9999);
            descripciones[i] = conceptos[rnd.Next(conceptos.Length)] + $" (${rnd.Next(200, 5000)})";
        }

        Console.WriteLine("\n--- REGISTROS ORIGINALES ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"Folio: {folios[i]} | {descripciones[i]}");

        int max = folios[0];
        for (int i = 1; i < n; i++)
        {
            if (folios[i] > max)
                max = folios[i];
        }

        Queue<int>[] cubetasFolio = new Queue<int>[10];
        Queue<string>[] cubetasDesc = new Queue<string>[10];
        for (int i = 0; i < 10; i++)
        {
            cubetasFolio[i] = new Queue<int>();
            cubetasDesc[i] = new Queue<string>();
        }

        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            for (int i = 0; i < n; i++)
            {
                int digito = (folios[i] / exp) % 10;
                cubetasFolio[digito].Enqueue(folios[i]);
                cubetasDesc[digito].Enqueue(descripciones[i]);
            }

            int k = 0;
            for (int i = 0; i < 10; i++)
            {
                while (cubetasFolio[i].Count > 0)
                {
                    folios[k] = cubetasFolio[i].Dequeue();
                    descripciones[k] = cubetasDesc[i].Dequeue();
                    k++;
                }
            }
        }

        Console.WriteLine("\n--- REGISTROS ORDENADOS POR FOLIO ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"Folio: {folios[i]} | {descripciones[i]}");
    }
}