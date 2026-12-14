using System;
using System.IO;

class Program
{
    static int ObtenerFecha(string linea)
    {
        return int.Parse(linea.Split(',')[0]);
    }

    static void Main()
    {
        string archivoPrincipal = "bitacora.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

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

        File.WriteAllLines(archivoPrincipal, registrosIniciales);

        Console.WriteLine("--- BITACORA ORIGINAL (YYYYMMDD, Evento) ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        int pasadas = 0;
        bool ordenado = false;

        while (!ordenado)
        {
            int corridas = 1;
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true;
                string linea = sr.ReadLine();
                int anterior = ObtenerFecha(linea);
                sw1.WriteLine(linea);

                while ((linea = sr.ReadLine()) != null)
                {
                    int actual = ObtenerFecha(linea);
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

            if (corridas == 1)
            {
                ordenado = true;
                break;
            }

            pasadas++;

            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string l1 = sr1.ReadLine();
                string l2 = sr2.ReadLine();

                while (l1 != null || l2 != null)
                {
                    bool finCorrida1 = (l1 == null);
                    bool finCorrida2 = (l2 == null);

                    while (!finCorrida1 && !finCorrida2)
                    {
                        int f1 = ObtenerFecha(l1);
                        int f2 = ObtenerFecha(l2);

                        if (f1 <= f2)
                        {
                            sw.WriteLine(l1);
                            l1 = sr1.ReadLine();
                            if (l1 == null || ObtenerFecha(l1) < f1)
                                finCorrida1 = true;
                        }
                        else
                        {
                            sw.WriteLine(l2);
                            l2 = sr2.ReadLine();
                            if (l2 == null || ObtenerFecha(l2) < f2)
                                finCorrida2 = true;
                        }
                    }

                    while (!finCorrida1)
                    {
                        int f1 = ObtenerFecha(l1);
                        sw.WriteLine(l1);
                        l1 = sr1.ReadLine();
                        if (l1 == null || ObtenerFecha(l1) < f1)
                            finCorrida1 = true;
                    }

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

        Console.WriteLine("\n--- BITACORA ORDENADA POR FECHA ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        Console.WriteLine($"\nTotal de pasadas de fusion realizadas: {pasadas}");
    }
}