using System;
using System.IO;

class Program
{
    static int ObtenerOperacion(string linea)
    {
        return int.Parse(linea.Split(',')[0]);
    }

    static void Main()
    {
        string archivoPrincipal = "transacciones.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

        Console.Write("Cantidad de transacciones a generar: ");
        int n = int.Parse(Console.ReadLine());

        Random rnd = new Random();
        string[] tipos = { "Deposito", "Retiro", "Transferencia", "Pago" };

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

        Console.WriteLine("\n--- TRANSACCIONES ORIGINALES ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        int pasadas = 0;
        int registrosProcesados = 0;

        for (int tamCorrida = 1; tamCorrida < n; tamCorrida *= 2)
        {
            pasadas++;

            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true;
                int contador = 0;
                string linea;

                while ((linea = sr.ReadLine()) != null)
                {
                    if (haciaAux1) sw1.WriteLine(linea);
                    else sw2.WriteLine(linea);

                    registrosProcesados++;
                    contador++;

                    if (contador == tamCorrida)
                    {
                        haciaAux1 = !haciaAux1;
                        contador = 0;
                    }
                }
            }

            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string linea1 = sr1.ReadLine();
                string linea2 = sr2.ReadLine();

                while (linea1 != null || linea2 != null)
                {
                    int c1 = 0, c2 = 0;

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

                    while (c1 < tamCorrida && linea1 != null)
                    {
                        sw.WriteLine(linea1);
                        linea1 = sr1.ReadLine();
                        c1++;
                        registrosProcesados++;
                    }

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

        Console.WriteLine("\n--- TRANSACCIONES ORDENADAS POR NUMERO DE OPERACION ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        Console.WriteLine($"\nPasadas realizadas: {pasadas}");
        Console.WriteLine($"Total de registros procesados (lectura/escritura en fases): {registrosProcesados}");
    }
}