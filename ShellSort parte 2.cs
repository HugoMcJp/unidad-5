using System;

class Program
{
    static void Main()
    {
        string repetir;

        // Ciclo principal que permite ejecutar el programa varias veces si el usuario responde "s"
        do
        {
            // 1. Valida que el usuario ingrese al menos 15 matrículas
            int n = 0;
            while (n < 15)
            {
                Console.Write("Cantidad de matriculas a capturar (minimo 15): ");
                n = int.Parse(Console.ReadLine());
            }

            int[] matriculas = new int[n];

            // 2. Captura cada matrícula desde el teclado
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Matricula {i + 1}: ");
                matriculas[i] = int.Parse(Console.ReadLine());
            }

            // 3. ALGORITMO SHELL SORT
            // 'gap' es la distancia (salto) entre elementos a comparar: inicia en n/2 y se divide entre 2 en cada pasada
            // Cuando gap == 1, realiza una pasada final de inserción directa sobre un arreglo casi ordenado
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                // Recorre el arreglo desde la posición 'gap' hasta el final
                for (int i = gap; i < n; i++)
                {
                    int aux = matriculas[i]; // Guarda temporalmente la matrícula actual a reubicar
                    int j = i;

                    // Desplaza hacia la derecha los elementos separados por 'gap' que sean mayores que 'aux'
                    while (j >= gap && matriculas[j - gap] > aux)
                    {
                        matriculas[j] = matriculas[j - gap];
                        j -= gap;
                    }

                    // Coloca 'aux' en el hueco ordenado que le corresponde
                    matriculas[j] = aux;
                }
            }

            // 4. Imprime la lista de matrículas ordenada de menor a mayor
            Console.WriteLine("\n--- MATRICULAS ORDENADAS (ASCENDENTE) ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{i + 1}. {matriculas[i]}");
            }

            // 5. Pregunta si se desea capturar otro grupo de matrículas
            Console.Write("\n¿Desea repetir el proceso con otros datos? (s/n): ");
            repetir = Console.ReadLine().ToLower();
            Console.WriteLine();

        } while (repetir == "s");
    }
}
