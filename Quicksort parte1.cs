using System;

class Program
{
    static int comparaciones = 0;
    static int llamadas = 0;

    static int Particion(int[] arreglo, int inicio, int fin)
    {
        int pivote = arreglo[fin];
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++;
            if (arreglo[j] <= pivote)
            {
                i++;
                int aux = arreglo[i];
                arreglo[i] = arreglo[j];
                arreglo[j] = aux;
            }
        }

        int auxPivote = arreglo[i + 1];
        arreglo[i + 1] = arreglo[fin];
        arreglo[fin] = auxPivote;

        return i + 1;
    }

    static void Quicksort(int[] arreglo, int inicio, int fin)
    {
        llamadas++;
        if (inicio < fin)
        {
            int indicePivote = Particion(arreglo, inicio, fin);
            Quicksort(arreglo, inicio, indicePivote - 1);
            Quicksort(arreglo, indicePivote + 1, fin);
        }
    }

    static void Main()
    {
        int[] numeros = new int[20];
        Random rnd = new Random();

        Console.Write("1. Capturar 20 numeros | 2. Generar 20 aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        for (int i = 0; i < 20; i++)
        {
            if (op == 1)
            {
                Console.Write($"Numero {i + 1}: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }
            else
            {
                numeros[i] = rnd.Next(1, 101);
            }
        }

        Console.WriteLine("\nLista original: " + string.Join(", ", numeros));

        Quicksort(numeros, 0, numeros.Length - 1);

        Console.WriteLine("Lista ordenada: " + string.Join(", ", numeros));
        Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
        Console.WriteLine($"Llamadas recursivas: {llamadas}");
    }
}