using System;

class Program
{
    static void Main()
    {
        string caso1 = "B123-00032123";
        bool resultado1 = ValidarComprobanteElectronico(caso1);
        Console.WriteLine("Resultado 1: " + resultado1);

        string caso2 = "A121-32121";
        bool resultado2 = ValidarComprobanteElectronico(caso2);
        Console.WriteLine("Resultado 2: " + resultado2);
    }

    static bool ValidarComprobanteElectronico(string numero)
    {
        if (numero.Length != 13)
        {
            return false;
        }

        if (numero[4] != '-')
        {
            return false;
        }

        if (numero[0] != 'B' && numero[0] != 'F')
        {
            return false;
        }

        for (int i = 1; i <= 3; i++)
        {
            if (numero[i] < '0' || numero[i] > '9')
            {
                return false;
            }
        }

        for (int j = 5; j <= 12; j++)
        {
            if (numero[j] < '0' || numero[j] > '9')
            {
                return false;
            }
        }

        return true;
    }
}



