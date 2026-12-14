using System;

class Program
{
    // Contadores globales para medir la eficiencia del algoritmo durante la ejecución
    static int comparaciones = 0;
    static int llamadas = 0;

    // FASE DE PARTICIÓN (Esquema de Lomuto):
    // Toma el último elemento como 'pivote', coloca todos los menores o iguales a su izquierda,
    // los mayores a su derecha, y devuelve la posición definitiva donde quedó el pivote.
    static int Particion(int[] arreglo, int inicio, int fin)
    {
        int pivote = arreglo[fin]; // Elige el elemento del extremo derecho como referencia
        int i = inicio - 1;        // Marca la frontera de los números menores o iguales al pivote

        // Recorre el subarreglo desde 'inicio' hasta un lugar antes del pivote
        for (int j = inicio; j < fin; j++)
        {
            comparaciones++; // Registra cada comparación contra el pivote

            // Si el elemento actual es menor o igual al pivote, lo mueve a la zona izquierda
            if (arreglo[j] <= pivote)
            {
                i++;
                int aux = arreglo[i];
                arreglo[i] = arreglo[j];
                arreglo[j] = aux;
            }
        }

        // Coloca el pivote justo después del último elemento menor (en su posición final ordenada)
        int auxPivote = arreglo[i + 1];
        arreglo[i + 1] = arreglo[fin];
        arreglo[fin] = auxPivote;

        return i + 1; // Devuelve el índice definitivo del pivote
    }

    // ALGORITMO RECURSIVO QUICKSORT (Divide y Vencerás):
    // Divide el arreglo en dos mitades alrededor del pivote y ordena cada lado por separado
    static void Quicksort(int[] arreglo, int inicio, int fin)
    {
        llamadas++; // Cuenta cada vez que entra a la función recursiva

        // Caso base: si 'inicio >= fin', el subarreglo tiene 0 o 1 elemento y ya está ordenado
        if (inicio < fin)
        {
            // Acomoda el pivote en su lugar y obtiene su índice
            int indicePivote = Particion(arreglo, inicio, fin);

            // Ordena recursivamente la sublista izquierda (menores al pivote)
            Quicksort(arreglo, inicio, indicePivote - 1);

            // Ordena recursivamente la sublista derecha (mayores al pivote)
            Quicksort(arreglo, indicePivote + 1, fin);
        }
    }

    static void Main()
    {
        int[] numeros = new int[20];
        Random rnd = new Random();

        // 1. Permite elegir entre captura manual o generación automática de 20 números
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
                // Genera un entero aleatorio entre 1 y 100
                numeros[i] = rnd.Next(1, 101);
            }
        }

        // 2. Muestra el arreglo antes de ordenarlo
        Console.WriteLine("\nLista original: " + string.Join(", ", numeros));

        // 3. Ejecuta Quicksort desde el índice 0 hasta el último índice (19)
        Quicksort(numeros, 0, numeros.Length - 1);

        // 4. Muestra el resultado ordenado y las métricas de rendimiento
        Console.WriteLine("Lista ordenada: " + string.Join(", ", numeros));
        Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
        Console.WriteLine($"Llamadas recursivas: {llamadas}");
    }
}
