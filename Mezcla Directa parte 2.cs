using System;
using System.IO; // Necesario para leer y escribir archivos (StreamReader, StreamWriter, File)

class Program
{
    // Extrae el número de operación (primera columna antes de la coma) para poder comparar registros
    static int ObtenerOperacion(string linea)
    {
        return int.Parse(linea.Split(',')[0]);
    }

    static void Main()
    {
        // Nombres de los archivos físicos: 1 principal y 2 auxiliares para intercalar
        string archivoPrincipal = "transacciones.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

        Console.Write("Cantidad de transacciones a generar: ");
        int n = int.Parse(Console.ReadLine());

        Random rnd = new Random();
        string[] tipos = { "Deposito", "Retiro", "Transferencia", "Pago" };

        // 1. GENERACIÓN DEL ARCHIVO INICIAL DESORDENADO
        // 'using' cierra y libera automáticamente el archivo al terminar el bloque
        using (StreamWriter sw = new StreamWriter(archivoPrincipal))
        {
            for (int i = 0; i < n; i++)
            {
                int numOp = rnd.Next(1000, 9999);
                string tipo = tipos[rnd.Next(tipos.Length)];
                int monto = rnd.Next(100, 10000);
                sw.WriteLine($"{numOp},{tipo},${monto}");
            }
        }

        // Muestra el contenido original antes de ordenar
        Console.WriteLine("\n--- TRANSACCIONES ORIGINALES ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        int pasadas = 0;
        int registrosProcesados = 0;

        // 2. ALGORITMO DE MEZCLA DIRECTA (ORDENAMIENTO EXTERNO)
        // Cada pasada duplica el tamaño del bloque ordenado (tamCorrida = 1, 2, 4, 8, 16...)
        for (int tamCorrida = 1; tamCorrida < n; tamCorrida *= 2)
        {
            pasadas++;

            // FASE A: PARTICIÓN (DISTRIBUCIÓN)
            // Lee el archivo principal y reparte bloques de tamaño 'tamCorrida' alternando entre aux1 y aux2
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true; // Bandera que alterna el archivo destino
                int contador = 0;
                string linea;

                while ((linea = sr.ReadLine()) != null)
                {
                    if (haciaAux1) sw1.WriteLine(linea);
                    else sw2.WriteLine(linea);

                    registrosProcesados++;
                    contador++;

                    // Cuando completa un bloque del tamaño actual, cambia al otro archivo auxiliar
                    if (contador == tamCorrida)
                    {
                        haciaAux1 = !haciaAux1;
                        contador = 0;
                    }
                }
            }

            // FASE B: FUSIÓN (INTERCALACIÓN)
            // Lee un bloque de aux1 y un bloque de aux2, los mezcla en orden y los guarda en transacciones.csv
            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string linea1 = sr1.ReadLine();
                string linea2 = sr2.ReadLine();

                // Continúa mientras queden líneas en cualquiera de los dos archivos auxiliares
                while (linea1 != null || linea2 != null)
                {
                    int c1 = 0, c2 = 0; // Cuentan cuántos registros llevamos leídos de la corrida actual

                    // Compara ambos bloques hasta que alguno alcance el límite 'tamCorrida' o se acabe el archivo
                    while (c1 < tamCorrida && c2 < tamCorrida && linea1 != null && linea2 != null)
                    {
                        if (ObtenerOperacion(linea1) <= ObtenerOperacion(linea2))
                        {
                            sw.WriteLine(linea1);
                            linea1 = sr1.ReadLine();
                            c1++;
                        }
                        else
                        {
                            sw.WriteLine(linea2);
                            linea2 = sr2.ReadLine();
                            c2++;
                        }
                        registrosProcesados++;
                    }

                    // Vacía los registros sobrantes de la corrida actual en aux1 (si quedaron)
                    while (c1 < tamCorrida && linea1 != null)
                    {
                        sw.WriteLine(linea1);
                        linea1 = sr1.ReadLine();
                        c1++;
                        registrosProcesados++;
                    }

                    // Vacía los registros sobrantes de la corrida actual en aux2 (si quedaron)
                    while (c2 < tamCorrida && linea2 != null)
                    {
                        sw.WriteLine(linea2);
                        linea2 = sr2.ReadLine();
                        c2++;
                        registrosProcesados++;
                    }
                }
            }
        }

        // 3. MUESTRA EL ARCHIVO FINAL ORDENADO Y LAS MÉTRICAS DE RENDIMIENTO
        Console.WriteLine("\n--- TRANSACCIONES ORDENADAS POR NUMERO DE OPERACION ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        Console.WriteLine($"\nPasadas realizadas: {pasadas}");
        Console.WriteLine($"Total de registros procesados (lectura/escritura en fases): {registrosProcesados}");
    }
}
