using System;

class Program
{
    static void Main()
    {
        // Pregunta si los datos se escribirán a mano o se inventarán automáticamente
        Console.Write("1. Capturar alumnos | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 6; // Por defecto genera 6 alumnos si se elige la opción 2
        if (op == 1)
        {
            Console.Write("Cantidad de alumnos: ");
            n = int.Parse(Console.ReadLine());
        }

        // Arreglos paralelos: el índice 'i' conecta el nombre de un alumno con su calificación
        string[] nombres = new string[n];
        double[] calif = new double[n];
        Random rnd = new Random();

        // Llena ambos arreglos según la opción elegida
        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                Console.Write($"Nombre {i + 1}: ");
                nombres[i] = Console.ReadLine();
                Console.Write($"Calificacion {i + 1}: ");
                calif[i] = double.Parse(Console.ReadLine());
            }
            else
            {
                nombres[i] = "Alumno_" + (i + 1);
                // Genera una calificación aleatoria entre 5.0 y 10.0 redondeada a 1 decimal
                calif[i] = Math.Round(rnd.NextDouble() * 5 + 5, 1);
            }
        }

        // Permite elegir si ordenar de forma ascendente (1) o descendente (2)
        Console.Write("Orden (1. Menor a mayor | 2. Mayor a menor): ");
        int orden = int.Parse(Console.ReadLine());

        // Muestra cómo quedaron los datos antes de ordenarlos
        Console.WriteLine("\n--- LISTA ORIGINAL ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"{nombres[i]}: {calif[i]}");

        // Contadores de rendimiento del algoritmo
        int comp = 0, inter = 0;

        // ALGORITMO DE ORDENAMIENTO BURBUJA (BUBBLE SORT)
        // Ciclo externo: controla las pasadas completas sobre el arreglo
        for (int i = 0; i < n - 1; i++)
        {
            // Ciclo interno: compara parejas vecinas (j y j+1).
            // Se resta 'i' porque en cada pasada los elementos ya ordenados quedan al final
            for (int j = 0; j < n - 1 - i; j++)
            {
                comp++; // Cuenta cada vez que compara dos calificaciones

                // Define cuándo intercambiar según el sentido elegido:
                // Ascendente (1): intercambia si el izquierdo es MAYOR que el derecho
                // Descendente (2): intercambia si el izquierdo es MENOR que el derecho
                bool condicion = (orden == 1) ? (calif[j] > calif[j + 1]) : (calif[j] < calif[j + 1]);

                if (condicion)
                {
                    // Intercambia las calificaciones usando una variable auxiliar
                    double auxCalif = calif[j];
                    calif[j] = calif[j + 1];
                    calif[j + 1] = auxCalif;

                    // IMPORTANTE: También intercambia los nombres para no mezclar calificaciones de otros alumnos
                    string auxNom = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = auxNom;

                    inter++; // Cuenta cada intercambio realizado
                }
            }
        }

        // Muestra el resultado final ya ordenado
        Console.WriteLine("\n--- LISTA ORDENADA ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"{nombres[i]}: {calif[i]}");

        // Imprime el total de operaciones que le tomó ordenarlos
        Console.WriteLine($"\nComparaciones: {comp} | Intercambios: {inter}");
    }
}
