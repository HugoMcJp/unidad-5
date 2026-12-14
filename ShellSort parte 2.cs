using System;

class Program
{
    static void Main()
    {
        string repetir;

        do
        {
            int n = 0;
            while (n < 15)
            {
                Console.Write("Cantidad de matriculas a capturar (minimo 15): ");
                n = int.Parse(Console.ReadLine());
            }

            int[] matriculas = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Matricula {i + 1}: ");
                matriculas[i] = int.Parse(Console.ReadLine());
            }

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int aux = matriculas[i];
                    int j = i;

                    while (j >= gap && matriculas[j - gap] > aux)
                    {
                        matriculas[j] = matriculas[j - gap];
                        j -= gap;
                    }
                    matriculas[j] = aux;
                }
            }

            Console.WriteLine("\n--- MATRICULAS ORDENADAS (ASCENDENTE) ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{i + 1}. {matriculas[i]}");
            }

            Console.Write("\n¿Desea repetir el proceso con otros datos? (s/n): ");
            repetir = Console.ReadLine().ToLower();
            Console.WriteLine();

        } while (repetir == "s");
    }
}