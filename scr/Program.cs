using System;

class Program
{
    static void Main()
    {
        double calificacion1 = 8;
        double calificacion2 = 9;
        double calificacion3 = 7;

        double promedio = (calificacion1 + calificacion2 + calificacion3) / 3;

        Console.WriteLine("===== SISTEMA ESCOLAR =====");
        Console.WriteLine($"Promedio final: {promedio}");

        if (promedio >= 7)
        {
            Console.WriteLine("Estado: APROBADO");
        }
        else
        {
            Console.WriteLine("Estado: REPROBADO");
        }
    }
}