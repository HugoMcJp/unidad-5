using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de elementos de la Lista 1: ");
        int n1 = int.Parse(Console.ReadLine());
        int[] lista1 = new int[n1];

        Console.WriteLine("Capture los numeros de la Lista 1 (en orden ascendente):");
        for (int idx = 0; idx < n1; idx++)
        {
            Console.Write($"Elemento {idx + 1}: ");
            lista1[idx] = int.Parse(Console.ReadLine());
        }

        Console.Write("\nCantidad de elementos de la Lista 2: ");
        int n2 = int.Parse(Console.ReadLine());
        int[] lista2 = new int[n2];

        Console.WriteLine("Capture los numeros de la Lista 2 (en orden ascendente):");
        for (int idx = 0; idx < n2; idx++)
        {
            Console.Write($"Elemento {idx + 1}: ");
            lista2[idx] = int.Parse(Console.ReadLine());
        }

        int[] resultado = new int[n1 + n2];
        int i = 0, j = 0, k = 0;

        while (i < n1 && j < n2)
        {
            if (lista1[i] <= lista2[j])
            {
                resultado[k++] = lista1[i++];
            }
            else
            {
                resultado[k++] = lista2[j++];
            }
        }

        while (i < n1)
        {
            resultado[k++] = lista1[i++];
        }

        while (j < n2)
        {
            resultado[k++] = lista2[j++];
        }

        Console.WriteLine("\nLista 1: " + string.Join(", ", lista1));
        Console.WriteLine("Lista 2: " + string.Join(", ", lista2));
        Console.WriteLine("Lista Intercalada: " + string.Join(", ", resultado));
    }
}