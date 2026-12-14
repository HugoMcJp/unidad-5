using System;

class Program
{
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
        Console.Write("Cantidad de calificaciones del Grupo A: ");
        int n1 = int.Parse(Console.ReadLine());
        double[] grupoA = new double[n1];

        for (int idx = 0; idx < n1; idx++)
        {
            Console.Write($"Calificacion {idx + 1} (Grupo A): ");
            grupoA[idx] = double.Parse(Console.ReadLine());
        }

        Console.Write("\nCantidad de calificaciones del Grupo B: ");
        int n2 = int.Parse(Console.ReadLine());
        double[] grupoB = new double[n2];

        for (int idx = 0; idx < n2; idx++)
        {
            Console.Write($"Calificacion {idx + 1} (Grupo B): ");
            grupoB[idx] = double.Parse(Console.ReadLine());
        }

        OrdenarBurbuja(grupoA);
        OrdenarBurbuja(grupoB);

        double[] consolidada = new double[n1 + n2];
        int i = 0, j = 0, k = 0;
        int comparaciones = 0;

        while (i < n1 && j < n2)
        {
            comparaciones++;
            if (grupoA[i] <= grupoB[j])
            {
                consolidada[k++] = grupoA[i++];
            }
            else
            {
                consolidada[k++] = grupoB[j++];
            }
        }

        while (i < n1)
            consolidada[k++] = grupoA[i++];

        while (j < n2)
            consolidada[k++] = grupoB[j++];

        Console.WriteLine("\nGrupo A ordenado: " + string.Join(", ", grupoA));
        Console.WriteLine("Grupo B ordenado: " + string.Join(", ", grupoB));
        Console.WriteLine("Lista consolidada: " + string.Join(", ", consolidada));
        Console.WriteLine($"Comparaciones en la intercalacion: {comparaciones}");
    }
}