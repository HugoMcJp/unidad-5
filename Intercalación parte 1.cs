using System;

class Program
{
    static void Main()
    {
        // 1. Pide el tamaño y captura los números de la primera lista (deben ingresarse ordenados)
        Console.Write("Cantidad de elementos de la Lista 1: ");
        int n1 = int.Parse(Console.ReadLine());
        int[] lista1 = new int[n1];

        Console.WriteLine("Capture los numeros de la Lista 1 (en orden ascendente):");
        for (int idx = 0; idx < n1; idx++)
        {
            Console.Write($"Elemento {idx + 1}: ");
            lista1[idx] = int.Parse(Console.ReadLine());
        }

        // 2. Pide el tamaño y captura los números de la segunda lista (también en orden ascendente)
        Console.Write("\nCantidad de elementos de la Lista 2: ");
        int n2 = int.Parse(Console.ReadLine());
        int[] lista2 = new int[n2];

        Console.WriteLine("Capture los numeros de la Lista 2 (en orden ascendente):");
        for (int idx = 0; idx < n2; idx++)
        {
            Console.Write($"Elemento {idx + 1}: ");
            lista2[idx] = int.Parse(Console.ReadLine());
        }

        // 3. PREPARACIÓN PARA LA INTERCALACIÓN
        // Crea el arreglo destino con la suma exacta de los tamaños de ambas listas
        int[] resultado = new int[n1 + n2];
        int i = 0; // Índice que recorre lista1
        int j = 0; // Índice que recorre lista2
        int k = 0; // Índice que indica la siguiente posición libre en 'resultado'

        // 4. FUSIÓN COMPARATIVA
        // Mientras queden elementos sin revisar en AMBAS listas al mismo tiempo:
        while (i < n1 && j < n2)
        {
            // Compara el elemento actual de lista1 contra el de lista2,
            // copia el menor al arreglo 'resultado' y avanza solo el índice de la lista ganadora
            if (lista1[i] <= lista2[j])
            {
                resultado[k++] = lista1[i++];
            }
            else
            {
                resultado[k++] = lista2[j++];
            }
        }

        // 5. VACIADO DE SOBRANTES
        // Si lista2 se terminó primero, copia todos los números restantes de lista1
        while (i < n1)
        {
            resultado[k++] = lista1[i++];
        }

        // Si lista1 se terminó primero, copia todos los números restantes de lista2
        while (j < n2)
        {
            resultado[k++] = lista2[j++];
        }

        // 6. Imprime las dos listas originales y la lista final combinada en orden
        Console.WriteLine("\nLista 1: " + string.Join(", ", lista1));
        Console.WriteLine("Lista 2: " + string.Join(", ", lista2));
        Console.WriteLine("Lista Intercalada: " + string.Join(", ", resultado));
    }
}
