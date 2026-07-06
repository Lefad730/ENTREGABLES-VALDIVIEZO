using System;

class ProgramSLA
{
    static void Main(string[] args)
    {
        DateTime fechaCreacion = new DateTime(2023, 10, 10, 14, 0, 0);
        DateTime fechaResolucion = new DateTime(2023, 10, 11, 10, 0, 0);

        double horasLaborales = CalcularHoras(fechaCreacion, fechaResolucion);

        Console.WriteLine("Horas laborales: " + horasLaborales);

        if (horasLaborales <= 8)
        {
            Console.WriteLine("Cumplido");
        }
        else
        {
            double horasDemas = horasLaborales - 8;
            Console.WriteLine("Incumplido: " + horasDemas + " horas de más");
        }
    }

    static double CalcularHoras(DateTime inicio, DateTime fin)
    {
        double minutosTotales = 0;
        DateTime actual = inicio;

        while (actual < fin)
        {
            if (actual.DayOfWeek != DayOfWeek.Saturday && actual.DayOfWeek != DayOfWeek.Sunday)
            {
                if (actual.Hour >= 9 && actual.Hour < 17)
                {
                    minutosTotales++;
                }
            }
            actual = actual.AddMinutes(1);
        }

        return minutosTotales / 60.0;
    }
}
