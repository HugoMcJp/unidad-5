using System;

class Program
{
    static void Main()
    {
        Console.Write("1. Capturar alumnos | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 6;
        if (op == 1)
        {
            Console.Write("Cantidad de alumnos: ");
            n = int.Parse(Console.ReadLine());
        }

        string[] nombres = new string[n];
        double[] calif = new double[n];
        Random rnd = new Random();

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
                calif[i] = Math.Round(rnd.NextDouble() * 5 + 5, 1);
            }
        }

        Console.Write("Orden (1. Menor a mayor | 2. Mayor a menor): ");
        int orden = int.Parse(Console.ReadLine());

        Console.WriteLine("\n--- LISTA ORIGINAL ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"{nombres[i]}: {calif[i]}");

        int comp = 0, inter = 0;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                comp++;
                bool condicion = (orden == 1) ? (calif[j] > calif[j + 1]) : (calif[j] < calif[j + 1]);

                if (condicion)
                {
                    double auxCalif = calif[j];
                    calif[j] = calif[j + 1];
                    calif[j + 1] = auxCalif;

                    string auxNom = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = auxNom;

                    inter++;
                }
            }
        }

        Console.WriteLine("\n--- LISTA ORDENADA ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"{nombres[i]}: {calif[i]}");

        Console.WriteLine($"\nComparaciones: {comp} | Intercambios: {inter}");
    }
}