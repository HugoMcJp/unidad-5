using System;

class Program
{
    // Contadores globales para medir el rendimiento del algoritmo
    static int comparaciones = 0;
    static int intercambios = 0;

    // FASE DE PARTICIÓN (Orden descendente: mayores a la izquierda, menores a la derecha):
    // Toma la puntuación del final como 'pivote', coloca todos los puntajes mayores o iguales
    // a su izquierda y mueve simultáneamente los nombres para no perder la relación participante-puntos.
    static int Particion(string[] nombres, int[] puntos, int inicio, int fin)
    {
        int pivote = puntos[fin]; // Puntaje de referencia (extremo derecho)
        int i = inicio - 1;       // Frontera de los participantes con puntaje >= pivote

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++;

            // Signo '>=' para ordenar de MAYOR a MENOR (primer lugar en el índice 0)
            if (puntos[j] >= pivote)
            {
                i++;

                // Intercambia las puntuaciones
                int auxP = puntos[i];
                puntos[i] = puntos[j];
                puntos[j] = auxP;

                // Intercambia los nombres paralelos para mantener la correspondencia
                string auxN = nombres[i];
                nombres[i] = nombres[j];
                nombres[j] = auxN;

                intercambios++;
            }
        }

        // Coloca el pivote (tanto puntos como nombre) en su posición definitiva del ranking
        int auxPivP = puntos[i + 1];
        puntos[i + 1] = puntos[fin];
        puntos[fin] = auxPivP;

        string auxPivN = nombres[i + 1];
        nombres[i + 1] = nombres[fin];
        nombres[fin] = auxPivN;

        intercambios++;
        return i + 1; // Devuelve la posición final donde quedó el pivote
    }

    // ALGORITMO RECURSIVO QUICKSORT SOBRE ARREGLOS PARALELOS:
    // Divide el ranking en dos sublistas alrededor del pivote y ordena cada mitad
    static void Quicksort(string[] nombres, int[] puntos, int inicio, int fin)
    {
        if (inicio < fin)
        {
            int indicePivote = Particion(nombres, puntos, inicio, fin);
            Quicksort(nombres, puntos, inicio, indicePivote - 1); // Sublista de puntajes más altos
            Quicksort(nombres, puntos, indicePivote + 1, fin);    // Sublista de puntajes más bajos
        }
    }

    static void Main()
    {
        // 1. Pide el número de participantes y crea los dos arreglos paralelos
        Console.Write("Cantidad de participantes: ");
        int n = int.Parse(Console.ReadLine());

        string[] nombres = new string[n];
        int[] puntos = new int[n];

        // 2. Captura el nombre y puntaje de cada jugador
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nombre participante {i + 1}: ");
            nombres[i] = Console.ReadLine();
            Console.Write($"Puntuacion de {nombres[i]}: ");
            puntos[i] = int.Parse(Console.ReadLine());
        }

        // 3. Ordena el ranking de mayor a menor usando Quicksort
        Quicksort(nombres, puntos, 0, n - 1);

        // 4. Imprime la tabla final de posiciones y las métricas de ejecución
        Console.WriteLine("\n--- RANKING DEL TORNEO ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Posicion #{i + 1}: {nombres[i]} - {puntos[i]} pts");
        }

        Console.WriteLine($"\nComparaciones: {comparaciones} | Intercambios: {intercambios}");
    }
}
