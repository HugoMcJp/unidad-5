using System;

class Program
{
    // Método auxiliar que ordena un arreglo de menor a mayor usando Burbuja (Bubble Sort).
    // Es indispensable porque el algoritmo de intercalación requiere que ambas listas ya estén ordenadas.
    static void OrdenarBurbuja(double[] arreglo)
    {
        int n = arreglo.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (arreglo[j] > arreglo[j + 1])
                {
                    double aux = arreglo[j];
                    arreglo[j] = arreglo[j + 1];
                    arreglo[j + 1] = aux;
                }
            }
        }
    }

    static void Main()
    {
        // 1. Captura las calificaciones del primer grupo
        Console.Write("Cantidad de calificaciones del Grupo A: ");
        int n1 = int.Parse(Console.ReadLine());
        double[] grupoA = new double[n1];

        for (int idx = 0; idx < n1; idx++)
        {
            Console.Write($"Calificacion {idx + 1} (Grupo A): ");
            grupoA[idx] = double.Parse(Console.ReadLine());
        }

        // 2. Captura las calificaciones del segundo grupo
        Console.Write("\nCantidad de calificaciones del Grupo B: ");
        int n2 = int.Parse(Console.ReadLine());
        double[] grupoB = new double[n2];

        for (int idx = 0; idx < n2; idx++)
        {
            Console.Write($"Calificacion {idx + 1} (Grupo B): ");
            grupoB[idx] = double.Parse(Console.ReadLine());
        }

        // 3. Ordena ambos arreglos por separado antes de fusionarlos
        OrdenarBurbuja(grupoA);
        OrdenarBurbuja(grupoB);

        // 4. ALGORITMO DE INTERCALACIÓN (MERGE)
        // Crea un arreglo final con capacidad exacta para guardar ambos grupos (n1 + n2)
        double[] consolidada = new double[n1 + n2];
        int i = 0; // Puntero que recorre grupoA
        int j = 0; // Puntero que recorre grupoB
        int k = 0; // Puntero que indica la posición libre en 'consolidada'
        int comparaciones = 0;

        // Compara elemento por elemento de ambos grupos mientras ninguno llegue a su final
        while (i < n1 && j < n2)
        {
            comparaciones++;
            // Toma la calificación menor de las dos, la guarda en 'consolidada' y avanza su puntero
            if (grupoA[i] <= grupoB[j])
            {
                consolidada[k++] = grupoA[i++];
            }
            else
            {
                consolidada[k++] = grupoB[j++];
            }
        }

        // 5. Vacía los sobrantes: si grupoB terminó primero, copia el resto de grupoA directo al final
        while (i < n1)
            consolidada[k++] = grupoA[i++];

        // Si grupoA terminó primero, copia el resto de grupoB directo al final
        while (j < n2)
            consolidada[k++] = grupoB[j++];

        // 6. Muestra los dos arreglos individuales ordenados, el resultado unido y las comparaciones
        Console.WriteLine("\nGrupo A ordenado: " + string.Join(", ", grupoA));
        Console.WriteLine("Grupo B ordenado: " + string.Join(", ", grupoB));
        Console.WriteLine("Lista consolidada: " + string.Join(", ", consolidada));
        Console.WriteLine($"Comparaciones en la intercalacion: {comparaciones}");
    }
}
