using System;
using System.IO; // Proporciona clases para manipular archivos de texto (File, StreamReader, StreamWriter)

class Program
{
    // Extrae la matrícula del alumno (primer campo antes de la coma) y la convierte a entero para poder compararla
    static int ObtenerClave(string linea)
    {
        string[] partes = linea.Split(',');
        return int.Parse(partes[0]);
    }

    static void Main()
    {
        // Nombres de los tres archivos CSV utilizados durante el ordenamiento externo
        string archivoPrincipal = "alumnos.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

        // 1. DATOS DE PRUEBA (8 registros desordenados por matrícula)
        string[] registrosIniciales = {
            "202305,Ana Lopez,8.9",
            "202301,Luis Perez,9.2",
            "202308,Carla Ruiz,7.8",
            "202303,Mario Diaz,9.5",
            "202306,Sofia Cruz,8.4",
            "202302,Jorge Soto,7.5",
            "202307,Elena Mora,9.0",
            "202304,Diego Vega,8.1"
        };

        // Crea el archivo principal en disco y escribe todas las líneas iniciales
        File.WriteAllLines(archivoPrincipal, registrosIniciales);
        int n = registrosIniciales.Length; // Total de registros (8)

        // Muestra el contenido del archivo antes de iniciar el ordenamiento
        Console.WriteLine("--- ARCHIVO ORIGINAL (alumnos.csv) ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        // 2. CICLO PRINCIPAL DE MEZCLA DIRECTA
        // Con 8 registros realizará 3 pasadas: tamBloque = 1, luego 2, luego 4 (se detiene al llegar a 8)
        for (int tamBloque = 1; tamBloque < n; tamBloque *= 2)
        {
            // FASE 1: DISTRIBUCIÓN (PARTICIÓN)
            // Lee alumnos.csv y reparte grupos de 'tamBloque' líneas alternando entre aux1.csv y aux2.csv
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true; // Controla en cuál de los dos auxiliares toca escribir
                int contador = 0;      // Cuenta cuántas líneas van en el bloque actual
                string linea;

                while ((linea = sr.ReadLine()) != null)
                {
                    if (haciaAux1) sw1.WriteLine(linea);
                    else sw2.WriteLine(linea);

                    contador++;
                    // Al completar 'tamBloque' registros, cambia de archivo destino y reinicia el contador
                    if (contador == tamBloque)
                    {
                        haciaAux1 = !haciaAux1;
                        contador = 0;
                    }
                }
            }

            // FASE 2: FUSIÓN (MEZCLA ORDENADA)
            // Lee un bloque de aux1 y un bloque de aux2, los intercala en orden ascendente y sobrescribe alumnos.csv
            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string linea1 = sr1.ReadLine();
                string linea2 = sr2.ReadLine();

                // Sigue mezclando parejas de bloques hasta consumir por completo ambos archivos auxiliares
                while (linea1 != null || linea2 != null)
                {
                    int leidos1 = 0, leidos2 = 0; // Llevan la cuenta de registros tomados del bloque actual

                    // Intercala el bloque actual de aux1 con el de aux2 comparando sus matrículas
                    while (leidos1 < tamBloque && leidos2 < tamBloque && linea1 != null && linea2 != null)
                    {
                        if (ObtenerClave(linea1) <= ObtenerClave(linea2))
                        {
                            sw.WriteLine(linea1);
                            linea1 = sr1.ReadLine();
                            leidos1++;
                        }
                        else
                        {
                            sw.WriteLine(linea2);
                            linea2 = sr2.ReadLine();
                            leidos2++;
                        }
                    }

                    // Si el bloque de aux2 se agotó antes, copia los elementos restantes del bloque de aux1
                    while (leidos1 < tamBloque && linea1 != null)
                    {
                        sw.WriteLine(linea1);
                        linea1 = sr1.ReadLine();
                        leidos1++;
                    }

                    // Si el bloque de aux1 se agotó antes, copia los elementos restantes del bloque de aux2
                    while (leidos2 < tamBloque && linea2 != null)
                    {
                        sw.WriteLine(linea2);
                        linea2 = sr2.ReadLine();
                        leidos2++;
                    }
                }
            }
            Console.WriteLine($"\n[Fase completada con tamaño de bloque = {tamBloque}]");
        }

        // 3. MUESTRA EL RESULTADO FINAL ORDENADO DE 202301 A 202308
        Console.WriteLine("\n--- ARCHIVO ORDENADO POR MATRICULA (alumnos.csv) ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);
    }
}
