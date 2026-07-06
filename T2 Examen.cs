using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=========================================");
        Console.WriteLine("       InDrive - Cierre de Turno        ");
        Console.WriteLine("=========================================\n");

        Console.Write("Cantidad de viajes: ");
        int n = int.Parse(Console.ReadLine());

        double[] tarifas = new double[n];
        bool[] picoHora = new bool[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nViaje número " + (i + 1));
            
            double distancia;
            int hora;
            int tipoVehiculo;

            while (true)
            {
                Console.Write("Distancia (km): ");
                distancia = double.Parse(Console.ReadLine());

                Console.Write("Hora (0-23): ");
                hora = int.Parse(Console.ReadLine());

                Console.Write("Tipo vehiculo (1-4): ");
                tipoVehiculo = int.Parse(Console.ReadLine());

                if (EsValido(distancia, hora, tipoVehiculo))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Datos incorrectos. Ingrese otra vez.");
                }
            }

            tarifas[i] = CalcularTarifa(distancia, hora, tipoVehiculo);
            picoHora[i] = EsHoraPico(hora);
        }

        Console.WriteLine("\n=========================================");
        Console.WriteLine("          REPORTE FINAL                  ");
        Console.WriteLine("=========================================");
        Console.WriteLine("Viajes totales      : " + n);
        Console.WriteLine("Total cobrado       : S/ " + CalcularTotal(tarifas));
        Console.WriteLine("Tarifa promedio     : S/ " + CalcularPromedio(tarifas));
        Console.WriteLine("Viaje mas caro      : S/ " + EncontrarMaximo(tarifas));
        Console.WriteLine("Viaje mas barato    : S/ " + EncontrarMinimo(tarifas));
        Console.WriteLine("Viajes en hora pico : " + ContarHoraPico(picoHora));
    }

    public static bool EsHoraPico(int hora)
    {
        if ((hora >= 7 && hora <= 9) || (hora >= 17 && hora <= 20))
        {
            return true;
        }
        return false;
    }

    public static bool EsValido(double distancia, int hora, int tipoVehiculo)
    {
        if (distancia > 0 && (hora >= 0 && hora <= 23) && (tipoVehiculo >= 1 && tipoVehiculo <= 4))
        {
            return true;
        }
        return false;
    }

    public static double CalcularTarifa(double distancia, int hora, int tipoVehiculo)
    {
        double tarifaBase = 0;
        double costokm = 0;

        switch (tipoVehiculo)
        {
            case 1:
                tarifaBase = 2.00;
                costokm = 1.50;
                break;
            case 2:
                break;
                tarifaBase = 3.00;
                costokm = 2.00;
            case 3:
                tarifaBase = 5.00;
                costokm = 3.00;
                break;
            case 4:
                tarifaBase = 1.50;
                costokm = 1.00;
                break;
        }

        double subtotal = tarifaBase + (costokm * distancia);

        if (EsHoraPico(hora))
        {
            subtotal = subtotal * 1.30;
        }

        if (distancia > 15)
        {
            double descuento = subtotal * 0.05;
            subtotal = subtotal - descuento;
        }

        if (subtotal < 5.00)
        {
            subtotal = 5.00;
        }

        return Math.Round(subtotal, 2);
    }

    public static double CalcularTotal(double[] tarifas)
    {
        double suma = 0;
        for (int i = 0; i < tarifas.Length; i++)
        {
            suma = suma + tarifas[i];
        }
        return suma;
    }

    public static double CalcularPromedio(double[] tarifas)
    {
        double total = CalcularTotal(tarifas);
        return Math.Round(total / tarifas.Length, 2);
    }

    public static double EncontrarMaximo(double[] tarifas)
    {
        double max = tarifas[0];
        for (int i = 1; i < tarifas.Length; i++)
        {
            if (tarifas[i] > max)
            {
                max = tarifas[i];
            }
        }
        return max;
    }

    public static double EncontrarMinimo(double[] tarifas)
    {
        double min = tarifas[0];
        for (int i = 1; i < tarifas.Length; i++)
        {
            if (tarifas[i] < min)
            {
                min = tarifas[i];
            }
        }
        return min;
    }

    public static int ContarHoraPico(bool[] picoHora)
    {
        int cant = 0;
        for (int i = 0; i < picoHora.Length; i++)
        {
            if (picoHora[i] == true)
            {
                cant++;
            }
        }
        return cant;
    }
}