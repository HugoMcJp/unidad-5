using System;
using System.Collections.Generic; // Necesario para usar la estructura Queue<int> (Colas FIFO)

class Program
{
    static void Main()
    {
        // 1. Permite elegir si los números se capturan a mano o se generan al azar
        Console.Write("1. Capturar numeros | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 10; // Tamaño por defecto si se eligen números aleatorios
        if (op == 1)
        {
            Console.Write("Cantidad de numeros a ordenar: ");
            n = int.Parse(Console.ReadLine());
        }

        int[] numeros = new int[n];
        Random rnd = new Random();

        // 2. Llena el arreglo asegurando que sean enteros no negativos (>= 0),
        // ya que el operador módulo (% 10) básico requiere números positivos
        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                do
                {
                    Console.Write($"Numero {i + 1} (no negativo): ");
                    numeros[i] = int.Parse(Console.ReadLine());
                } while (numeros[i] < 0);
            }
            else
            {
                // Genera números aleatorios de 1 a 3 cifras (entre 1 y 999)
                numeros[i] = rnd.Next(1, 1000);
            }
        }

        Console.WriteLine("\nLista original: " + string.Join(", ", numeros));

        // 3. Busca el número máximo para saber cuántas pasadas (cifras) necesita el algoritmo
        // Por ejemplo, si el mayor es 845 (3 cifras), hará 3 pasadas: unidades, decenas y centenas
        int max = numeros[0];
        for (int i = 1; i < n; i++)
        {
            if (numeros[i] > max)
                max = numeros[i];
        }

        // 4. Estructura auxiliar: 10 colas (cubetas) para los dígitos del 0 al 9.
        // Se usan colas (FIFO) para conservar el orden relativo obtenido en pasadas anteriores (estabilidad)
        Queue<int>[] cubetas = new Queue<int>[10];
        for (int i = 0; i < 10; i++)
            cubetas[i] = new Queue<int>();

        // 5. ALGORITMO RADIX SORT (LSD - Dígito Menos Significativo primero)
        // 'exp' avanza por potencias de 10: 1 (unidades), 10 (decenas), 100 (centenas)...
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            // FASE DE DISTRIBUCIÓN:
            // Extrae el dígito correspondiente a 'exp' (ej. (472 / 10) % 10 = 7) y mete el número en su cubeta
            for (int i = 0; i < n; i++)
            {
                int digito = (numeros[i] / exp) % 10;
                cubetas[digito].Enqueue(numeros[i]);
            }

            // FASE DE RECOLECCIÓN:
            // Vacía las cubetas en orden de la 0 a la 9 devolviendo los números al arreglo original
            int k = 0;
            for (int i = 0; i < 10; i++)
            {
                while (cubetas[i].Count > 0)
                {
                    numeros[k++] = cubetas[i].Dequeue();
                }
            }
        }

        // 6. Imprime el arreglo final completamente ordenado sin haber hecho comparaciones (< o >)
        Console.WriteLine("Lista ordenada: " + string.Join(", ", numeros));
    }
}
