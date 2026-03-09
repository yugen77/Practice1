using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите x: ");
        double x = Convert.ToDouble(Console.ReadLine());

        double y = 2 * (Math.Cos(3 * x) / Math.Sin(3 * x)) - Math.Log(Math.Cos(x)) / Math.Log(1 + x * x);

        Console.WriteLine($"Результат = {y:f4}");
    }
}