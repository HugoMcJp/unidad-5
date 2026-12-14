using System;

class Program
{
    static int comparaciones = 0;
    static int intercambios = 0;

    static int Particion(string[] nombres, int[] puntos, int inicio, int fin)
    {
        int pivote = puntos[fin];
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++;
            if (puntos[j] >= pivote)
            {
                i++;
                int auxP = puntos[i];
                puntos[i] = puntos[j];
                puntos[j] = auxP;

                string auxN = nombres[i];
                nombres[i] = nombres[j];
                nombres[j] = auxN;

                intercambios++;
            }
        }

        int auxPivP = puntos[i + 1];
        puntos[i + 1] = puntos[fin];
        puntos[fin] = auxPivP;

        string auxPivN = nombres[i + 1];
        nombres[i + 1] = nombres[fin];
        nombres[fin] = auxPivN;

        intercambios++;
        return i + 1;
    }

    static void Quicksort(string[] nombres, int[] puntos, int inicio, int fin)
    {
        if (inicio < fin)
        {
            int indicePivote = Particion(nombres, puntos, inicio, fin);
            Quicksort(nombres, puntos, inicio, indicePivote - 1);
            Quicksort(nombres, puntos, indicePivote + 1, fin);
        }
    }

    static void Main()
    {
        Console.Write("Cantidad de participantes: ");
        int n = int.Parse(Console.ReadLine());

        string[] nombres = new string[n];
        int[] puntos = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nombre participante {i + 1}: ");
            nombres[i] = Console.ReadLine();
            Console.Write($"Puntuacion de {nombres[i]}: ");
            puntos[i] = int.Parse(Console.ReadLine());
        }

        Quicksort(nombres, puntos, 0, n - 1);

        Console.WriteLine("\n--- RANKING DEL TORNEO ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Posicion #{i + 1}: {nombres[i]} - {puntos[i]} pts");
        }

        Console.WriteLine($"\nComparaciones: {comparaciones} | Intercambios: {intercambios}");
    }
}