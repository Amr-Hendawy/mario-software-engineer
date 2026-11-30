
using System;

class Program
{
    public static double CalcArea(double a, double b, double h)
    {
        double areaTrap = 0.5 * (a + b) * h;
        return areaTrap;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Enter b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Enter h: ");
        double h = double.Parse(Console.ReadLine());

        double result = CalcArea(a, b, h);

        Console.WriteLine("Area of Trapezoid = " + result);
    }
}
