using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("1. Capturar numeros | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 10;
        if (op == 1)
        {
            Console.Write("Cantidad de numeros a ordenar: ");
            n = int.Parse(Console.ReadLine());
        }

        int[] numeros = new int[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                do
                {
                    Console.Write($"Numero {i + 1} (no negativo): ");
                    numeros[i] = int.Parse(Console.ReadLine());
                } while (numeros[i] < 0);
            }
            else
            {
                numeros[i] = rnd.Next(1, 1000);
            }
        }

        Console.WriteLine("\nLista original: " + string.Join(", ", numeros));

        int max = numeros[0];
        for (int i = 1; i < n; i++)
        {
            if (numeros[i] > max)
                max = numeros[i];
        }

        // Estructura auxiliar: 10 colas (cubetas) para los digitos del 0 al 9
        Queue<int>[] cubetas = new Queue<int>[10];
        for (int i = 0; i < 10; i++)
            cubetas[i] = new Queue<int>();

        // exp controla la posicion del digito: 1 = unidades, 10 = decenas, 100 = centenas, etc.
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            // Se distribuye cada numero en la cubeta segun el digito actual (unidades, decenas...)
            for (int i = 0; i < n; i++)
            {
                int digito = (numeros[i] / exp) % 10;
                cubetas[digito].Enqueue(numeros[i]);
            }

            // Se recolectan los numeros de las cubetas en orden (0 a 9) para la siguiente pasada
            int k = 0;
            for (int i = 0; i < 10; i++)
            {
                while (cubetas[i].Count > 0)
                {
                    numeros[k++] = cubetas[i].Dequeue();
                }
            }
        }

        Console.WriteLine("Lista ordenada: " + string.Join(", ", numeros));
    }
}