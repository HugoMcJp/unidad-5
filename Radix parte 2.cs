using System;
using System.Collections.Generic; // Necesario para usar las colas FIFO (Queue<int> y Queue<string>)

class Program
{
    static void Main()
    {
        // 1. Pide la cantidad de ventas a simular y crea los arreglos paralelos
        Console.Write("Cantidad de ventas a generar: ");
        int n = int.Parse(Console.ReadLine());

        int[] folios = new int[n];            // Clave numérica por la que se ordenará
        string[] descripciones = new string[n]; // Dato paralelo vinculado al folio en el índice 'i'
        Random rnd = new Random();

        string[] conceptos = { "Venta Laptop", "Venta Monitor", "Venta Teclado", "Venta Mouse", "Venta Impresora", "Venta Disco SSD" };

        // 2. Genera registros aleatorios de ventas con folios de 3 o 4 dígitos (100 a 9998)
        for (int i = 0; i < n; i++)
        {
            folios[i] = rnd.Next(100, 9999);
            descripciones[i] = conceptos[rnd.Next(conceptos.Length)] + $" (${rnd.Next(200, 5000)})";
        }

        // Muestra las ventas en el orden desordenado en que se generaron
        Console.WriteLine("\n--- REGISTROS ORIGINALES ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"Folio: {folios[i]} | {descripciones[i]}");

        // 3. Busca el folio más alto para determinar cuántas cifras (pasadas) tendrá el ciclo
        int max = folios[0];
        for (int i = 1; i < n; i++)
        {
            if (folios[i] > max)
                max = folios[i];
        }

        // 4. Inicializa dos arreglos paralelos de 10 colas (cubetas para dígitos 0 al 9):
        // Cada vez que un folio entra a una cubeta, su descripción entra a la misma cubeta paralela
        Queue<int>[] cubetasFolio = new Queue<int>[10];
        Queue<string>[] cubetasDesc = new Queue<string>[10];
        for (int i = 0; i < 10; i++)
        {
            cubetasFolio[i] = new Queue<int>();
            cubetasDesc[i] = new Queue<string>();
        }

        // 5. ALGORITMO RADIX SORT SOBRE ARREGLOS PARALELOS
        // 'exp' recorre las posiciones decimales: 1 (unidades), 10 (decenas), 100 (centenas), 1000 (millares)
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            // FASE DE DISTRIBUCIÓN:
            // Calcula el dígito actual del folio y encola tanto el folio como su descripción en la cubeta 'digito'
            for (int i = 0; i < n; i++)
            {
                int digito = (folios[i] / exp) % 10;
                cubetasFolio[digito].Enqueue(folios[i]);
                cubetasDesc[digito].Enqueue(descripciones[i]);
            }

            // FASE DE RECOLECCIÓN:
            // Vacía las cubetas en orden del 0 al 9 reconstruyendo ambos arreglos sincronizados
            int k = 0;
            for (int i = 0; i < 10; i++)
            {
                while (cubetasFolio[i].Count > 0)
                {
                    folios[k] = cubetasFolio[i].Dequeue();
                    descripciones[k] = cubetasDesc[i].Dequeue();
                    k++;
                }
            }
        }

        // 6. Imprime el reporte final ordenado ascendentemente por número de folio
        Console.WriteLine("\n--- REGISTROS ORDENADOS POR FOLIO ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"Folio: {folios[i]} | {descripciones[i]}");
    }
}
