using System;

class Program
{
    static void Main()
    {
        // 1. Permite elegir entre captura manual de tiempos o generación aleatoria
        Console.Write("1. Capturar tiempos | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 10; // Cantidad por defecto si se generan datos aleatorios
        if (op == 1)
        {
            Console.Write("Cantidad de tiempos: ");
            n = int.Parse(Console.ReadLine());
        }

        double[] tiempos = new double[n];
        Random rnd = new Random();

        // 2. Llena el arreglo con tiempos en milisegundos (ms)
        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                Console.Write($"Tiempo {i + 1} (ms): ");
                tiempos[i] = double.Parse(Console.ReadLine());
            }
            else
            {
                // Genera tiempos aleatorios entre 10.00 ms y 510.00 ms con 2 decimales
                tiempos[i] = Math.Round(rnd.NextDouble() * 500 + 10, 2);
            }
        }

        Console.WriteLine("\nLista original: " + string.Join(", ", tiempos));

        // Contadores de rendimiento del algoritmo
        int comparaciones = 0;
        int movimientos = 0;

        // 3. ALGORITMO SHELL SORT CON TRAZA DE PASADAS
        // 'gap' es la distancia entre elementos comparados; se divide entre 2 en cada iteración hasta llegar a 1
        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            // Recorre las sub-listas intercaladas separadas por 'gap'
            for (int i = gap; i < n; i++)
            {
                double aux = tiempos[i]; // Valor actual a insertar en su sub-lista correspondiente
                int j = i;

                while (j >= gap)
                {
                    comparaciones++; // Cuenta cada vez que evalúa si el elemento a la izquierda es mayor

                    if (tiempos[j - gap] > aux)
                    {
                        // Desplaza el elemento mayor hacia la derecha y suma un movimiento
                        tiempos[j] = tiempos[j - gap];
                        movimientos++;
                        j -= gap;
                    }
                    else
                    {
                        // Si ya encontró un elemento menor o igual, detiene el retroceso
                        break;
                    }
                }

                // Coloca el valor guardado en su posición ordenada dentro de la sub-lista
                tiempos[j] = aux;
            }

            // Imprime el progreso parcial del arreglo después de terminar todas las inserciones con ese 'gap'
            Console.WriteLine($"Con gap = {gap}: " + string.Join(", ", tiempos));
        }

        // 4. Muestra el arreglo final ordenado de menor a mayor y las estadísticas totales
        Console.WriteLine("\nLista ordenada: " + string.Join(", ", tiempos));
        Console.WriteLine($"Comparaciones: {comparaciones} | Movimientos: {movimientos}");
    }
}
