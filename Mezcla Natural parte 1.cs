using System;
using System.IO;

class Program
{
    static void Main()
    {
        string archivoPrincipal = "calificaciones.txt";
        string aux1 = "aux1.txt";
        string aux2 = "aux2.txt";

        string[] datosIniciales = { "7.0", "8.2", "9.5", "6.5", "7.8", "8.0", "9.1", "6.0", "8.5", "10.0" };
        File.WriteAllLines(archivoPrincipal, datosIniciales);

        Console.WriteLine("Archivo original: " + string.Join(", ", File.ReadAllLines(archivoPrincipal)));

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
                double anterior = double.Parse(linea);
                sw1.WriteLine(linea);

                while ((linea = sr.ReadLine()) != null)
                {
                    double actual = double.Parse(linea);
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
                        double v1 = double.Parse(l1);
                        double v2 = double.Parse(l2);

                        if (v1 <= v2)
                        {
                            sw.WriteLine(l1);
                            l1 = sr1.ReadLine();
                            if (l1 == null || double.Parse(l1) < v1)
                                finCorrida1 = true;
                        }
                        else
                        {
                            sw.WriteLine(l2);
                            l2 = sr2.ReadLine();
                            if (l2 == null || double.Parse(l2) < v2)
                                finCorrida2 = true;
                        }
                    }

                    while (!finCorrida1)
                    {
                        double v1 = double.Parse(l1);
                        sw.WriteLine(l1);
                        l1 = sr1.ReadLine();
                        if (l1 == null || double.Parse(l1) < v1)
                            finCorrida1 = true;
                    }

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

        Console.WriteLine("Archivo ordenado: " + string.Join(", ", File.ReadAllLines(archivoPrincipal)));
        Console.WriteLine($"Pasadas necesarias: {pasadas}");
    }
}