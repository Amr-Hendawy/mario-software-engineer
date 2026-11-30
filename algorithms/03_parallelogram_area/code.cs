
using System;

class Program
{
    public static double CalcArea(double Base, double Height)
    {
        double ParaArea = Base * Height;
        return ParaArea;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter Base: ");
        double Base = double.Parse(Console.ReadLine());

        Console.Write("Enter Height: ");
        double Height = double.Parse(Console.ReadLine());

     
        double result = CalcArea(Base , Height);

        Console.WriteLine("Area of Parallelogram = " + result);
    }
}
