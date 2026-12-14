using System;
using System.IO; // Proporciona clases para lectura y escritura de archivos (File, StreamReader, StreamWriter)

class Program
{
    static void Main()
    {
        // Archivos físicos usados en disco: el principal y dos auxiliares para repartir corridas
        string archivoPrincipal = "calificaciones.txt";
        string aux1 = "aux1.txt";
        string aux2 = "aux2.txt";

        // 1. CREACIÓN DEL ARCHIVO INICIAL
        // Nótese que ya contiene 3 secuencias (corridas) naturalmente ordenadas:
        // Corrida 1: [7.0, 8.2, 9.5] | Corrida 2: [6.5, 7.8, 8.0, 9.1] | Corrida 3: [6.0, 8.5, 10.0]
        string[] datosIniciales = { "7.0", "8.2", "9.5", "6.5", "7.8", "8.0", "9.1", "6.0", "8.5", "10.0" };
        File.WriteAllLines(archivoPrincipal, datosIniciales);

        Console.WriteLine("Archivo original: " + string.Join(", ", File.ReadAllLines(archivoPrincipal)));

        int pasadas = 0;
        bool ordenado = false;

        // 2. CICLO PRINCIPAL DE MEZCLA NATURAL
        // Se repite hasta que todo el archivo forme una sola secuencia continua (corridas == 1)
        while (!ordenado)
        {
            int corridas = 1; // Cuenta cuántas sub-secuencias ordenadas existen en el archivo

            // FASE A: DISTRIBUCIÓN POR CORRIDAS NATURALES
            // Lee el archivo principal y manda cada secuencia ascendente alternando entre aux1 y aux2
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true;
                string linea = sr.ReadLine();
                double anterior = double.Parse(linea);
                sw1.WriteLine(linea); // El primer elemento siempre inicia la primera corrida en aux1

                while ((linea = sr.ReadLine()) != null)
                {
                    double actual = double.Parse(linea);

                    // Si el número actual es menor al anterior, se rompió el orden ascendente:
                    // inicia una nueva corrida natural y cambiamos al otro archivo auxiliar
                    if (actual < anterior)
                    {
                        haciaAux1 = !haciaAux1;
                        corridas++;
                    }

                    if (haciaAux1) sw1.WriteLine(linea);
                    else sw2.WriteLine(linea);

                    anterior = actual;
                }
            }

            // Si solo se detectó 1 corrida en todo el archivo, significa que ya está 100% ordenado
            if (corridas == 1)
            {
                ordenado = true;
                break;
            }

            pasadas++; // Incrementa el contador de pasadas de fusión

            // FASE B: FUSIÓN (INTERCALACIÓN DE CORRIDAS)
            // Toma una corrida natural de aux1 y una de aux2, y las mezcla en orden dentro de calificaciones.txt
            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string l1 = sr1.ReadLine();
                string l2 = sr2.ReadLine();

                while (l1 != null || l2 != null)
                {
                    // Banderas que indican si ya terminó la corrida actual en cada archivo auxiliar
                    bool finCorrida1 = (l1 == null);
                    bool finCorrida2 = (l2 == null);

                    // Compara e intercala elementos mientras ninguna de las dos corridas actuales termine
                    while (!finCorrida1 && !finCorrida2)
                    {
                        double v1 = double.Parse(l1);
                        double v2 = double.Parse(l2);

                        if (v1 <= v2)
                        {
                            sw.WriteLine(l1);
                            l1 = sr1.ReadLine();
                            // Si se acabó el archivo o el siguiente número es menor al recién escrito, terminó esta corrida
                            if (l1 == null || double.Parse(l1) < v1)
                                finCorrida1 = true;
                        }
                        else
                        {
                            sw.WriteLine(l2);
                            l2 = sr2.ReadLine();
                            // Detecta el fin de la corrida actual en aux2 por caída de valor o fin de archivo
                            if (l2 == null || double.Parse(l2) < v2)
                                finCorrida2 = true;
                        }
                    }

                    // Si la corrida de aux2 terminó primero, vacía el resto de la corrida actual de aux1
                    while (!finCorrida1)
                    {
                        double v1 = double.Parse(l1);
                        sw.WriteLine(l1);
                        l1 = sr1.ReadLine();
                        if (l1 == null || double.Parse(l1) < v1)
                            finCorrida1 = true;
                    }

                    // Si la corrida de aux1 terminó primero, vacía el resto de la corrida actual de aux2
                    while (!finCorrida2)
                    {
                        double v2 = double.Parse(l2);
                        sw.WriteLine(l2);
                        l2 = sr2.ReadLine();
                        if (l2 == null || double.Parse(l2) < v2)
                            finCorrida2 = true;
                    }
                }
            }
        }

        // 3. IMPRIME EL ARCHIVO FINAL ORDENADO Y LAS PASADAS REALIZADAS (En este ejemplo: solo 2 pasadas)
        Console.WriteLine("Archivo ordenado: " + string.Join(", ", File.ReadAllLines(archivoPrincipal)));
        Console.WriteLine($"Pasadas necesarias: {pasadas}");
    }
}
