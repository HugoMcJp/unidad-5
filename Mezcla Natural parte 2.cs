using System;
using System.IO; // Necesario para leer y escribir archivos CSV (File, StreamReader, StreamWriter)

class Program
{
    // Extrae la fecha en formato numérico YYYYMMDD (primera columna antes de la coma)
    // para poder comparar cronológicamente dos eventos como simples números enteros
    static int ObtenerFecha(string linea)
    {
        return int.Parse(linea.Split(',')[0]);
    }

    static void Main()
    {
        // Archivos físicos en disco: el principal y dos auxiliares para repartir las secuencias
        string archivoPrincipal = "bitacora.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

        // 1. REGISTROS INICIALES DESORDENADOS
        // Contiene 3 corridas naturales ya ordenadas cronológicamente:
        // Corrida 1: [20260310, 20260312, 20260315]
        // Corrida 2: [20260301, 20260305, 20260308]
        // Corrida 3: [20260302, 20260318]
        string[] registrosIniciales = {
            "20260310,Inicio de servidor",
            "20260312,Conexion de usuario admin",
            "20260315,Respaldo completado",
            "20260301,Actualizacion de sistema",
            "20260305,Error de lectura en disco",
            "20260308,Reinicio automatico",
            "20260302,Verificacion de red",
            "20260318,Cierre de sesion"
        };

        // Crea el archivo bitacora.csv en disco con los registros iniciales
        File.WriteAllLines(archivoPrincipal, registrosIniciales);

        Console.WriteLine("--- BITACORA ORIGINAL (YYYYMMDD, Evento) ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        int pasadas = 0;
        bool ordenado = false;

        // 2. CICLO DE ORDENAMIENTO EXTERNO POR MEZCLA NATURAL
        // Se ejecuta hasta que todo el archivo forme una única secuencia continua (corridas == 1)
        while (!ordenado)
        {
            int corridas = 1; // Contador de sub-secuencias ordenadas detectadas

            // FASE 1: PARTICIÓN POR CORRIDAS NATURALES
            // Recorre bitacora.csv y envía cada bloque cronológico alternando entre aux1.csv y aux2.csv
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true;
                string linea = sr.ReadLine();
                int anterior = ObtenerFecha(linea);
                sw1.WriteLine(linea); // El primer registro siempre abre la primera corrida en aux1

                while ((linea = sr.ReadLine()) != null)
                {
                    int actual = ObtenerFecha(linea);

                    // Si la fecha actual es anterior a la previa (actual < anterior),
                    // se cortó la secuencia cronológica: inicia una nueva corrida en el otro auxiliar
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

            Console.WriteLine($"\nCorridas detectadas en pasada {pasadas + 1}: {corridas}");

            // Condición de parada: si solo hubo 1 corrida en todo el archivo, ya está ordenado
            if (corridas == 1)
            {
                ordenado = true;
                break;
            }

            pasadas++; // Cuenta una nueva pasada de fusión

            // FASE 2: FUSIÓN (INTERCALACIÓN DE CORRIDAS)
            // Lee en paralelo una corrida de aux1 y una de aux2, las fusiona por fecha y sobrescribe bitacora.csv
            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string l1 = sr1.ReadLine();
                string l2 = sr2.ReadLine();

                while (l1 != null || l2 != null)
                {
                    // Banderas que marcan cuando termina la secuencia actual en cada archivo auxiliar
                    bool finCorrida1 = (l1 == null);
                    bool finCorrida2 = (l2 == null);

                    // Intercala ambos bloques mientras ninguno haya llegado al final de su corrida
                    while (!finCorrida1 && !finCorrida2)
                    {
                        int f1 = ObtenerFecha(l1);
                        int f2 = ObtenerFecha(l2);

                        if (f1 <= f2)
                        {
                            sw.WriteLine(l1);
                            l1 = sr1.ReadLine();
                            // Termina la corrida 1 si se acaba el archivo o la siguiente fecha retrocede en el tiempo
                            if (l1 == null || ObtenerFecha(l1) < f1)
                                finCorrida1 = true;
                        }
                        else
                        {
                            sw.WriteLine(l2);
                            l2 = sr2.ReadLine();
                            // Termina la corrida 2 si se acaba el archivo o la siguiente fecha retrocede en el tiempo
                            if (l2 == null || ObtenerFecha(l2) < f2)
                                finCorrida2 = true;
                        }
                    }

                    // Si la corrida de aux2 terminó primero, vacía el resto de la corrida actual de aux1
                    while (!finCorrida1)
                    {
                        int f1 = ObtenerFecha(l1);
                        sw.WriteLine(l1);
                        l1 = sr1.ReadLine();
                        if (l1 == null || ObtenerFecha(l1) < f1)
                            finCorrida1 = true;
                    }

                    // Si la corrida de aux1 terminó primero, vacía el resto de la corrida actual de aux2
                    while (!finCorrida2)
                    {
                        int f2 = ObtenerFecha(l2);
                        sw.WriteLine(l2);
                        l2 = sr2.ReadLine();
                        if (l2 == null || ObtenerFecha(l2) < f2)
                            finCorrida2 = true;
                    }
                }
            }
        }

        // 3. MUESTRA LA BITÁCORA YA ORDENADA CRONOLÓGICAMENTE (20260301 -> 20260318)
        Console.WriteLine("\n--- BITACORA ORDENADA POR FECHA ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        Console.WriteLine($"\nTotal de pasadas de fusion realizadas: {pasadas}");
    }
}
