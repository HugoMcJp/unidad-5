using System;

class Program
{
    static void Main()
    {
        Console.Write("1. Capturar tiempos | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 10;
        if (op == 1)
        {
            Console.Write("Cantidad de tiempos: ");
            n = int.Parse(Console.ReadLine());
        }

        double[] tiempos = new double[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                Console.Write($"Tiempo {i + 1} (ms): ");
                tiempos[i] = double.Parse(Console.ReadLine());
            }
            else
            {
                tiempos[i] = Math.Round(rnd.NextDouble() * 500 + 10, 2);
            }
        }

        Console.WriteLine("\nLista original: " + string.Join(", ", tiempos));

        int comparaciones = 0;
        int movimientos = 0;

        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                double aux = tiempos[i];
                int j = i;

                while (j >= gap)
                {
                    comparaciones++;
                    if (tiempos[j - gap] > aux)
                    {
                        tiempos[j] = tiempos[j - gap];
                        movimientos++;
                        j -= gap;
                    }
                    else
                    {
                        break;
                    }
                }
                tiempos[j] = aux;
            }
            Console.WriteLine($"Con gap = {gap}: " + string.Join(", ", tiempos));
        }

        Console.WriteLine("\nLista ordenada: " + string.Join(", ", tiempos));
        Console.WriteLine($"Comparaciones: {comparaciones} | Movimientos: {movimientos}");
    }
}