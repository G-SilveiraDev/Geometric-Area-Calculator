using System;
using System.ComponentModel;
using System.Threading;
using System.IO;
using System.Runtime.CompilerServices;
using System.Reflection.Metadata.Ecma335;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hello student!");
            Console.WriteLine("This system is an area calculator!");
            Console.WriteLine("What figure you want calculate the area?");
            string figure = Console.ReadLine()?.ToLower().Trim();

            if (figure == "quadrado")
            {
                Console.WriteLine("Write the square side:");
                Console.WriteLine("Side: ");
                double Lside = double.Parse(Console.ReadLine());
                double areaSquare = CalculateSquare(Lside);
                Console.WriteLine($"The area is: {areaSquare}");
            }

            else if (figure == "triangulo")
            {
                Console.WriteLine("Write the triangle sides:");
                Console.WriteLine("Side 1: ");
                double a = double.Parse(Console.ReadLine());
                Console.WriteLine("Side 2: ");
                double b = double.Parse(Console.ReadLine());
                Console.WriteLine("Side 3: ");
                double c = double.Parse(Console.ReadLine());
                double areaTriangle = CalculateTriangle(a, b, c);
                Console.WriteLine($"The area is: {areaTriangle}");


            }

            else if (figure == "retangulo")
            {
                Console.WriteLine("Write the rectangle sides:");
                Console.WriteLine("Base: ");
                double b = double.Parse(Console.ReadLine());
                Console.WriteLine("Heigth: ");
                double h = double.Parse(Console.ReadLine());
                double areaRectangle = CalculateRectangle(b, h);
                Console.WriteLine($"the area is: {areaRectangle}");
            }

            else
            {
                Console.WriteLine("Invalid figure, please reinicialize this consol again!");
            }
        }

        static double CalculateRectangle(double b, double h)
        {
            return b * h;

        }

        static double CalculateTriangle(double a, double b, double c)
        {
            double s = (a + b + c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
            

        }

        static double CalculateSquare(double Lside)
        {
            return Lside * Lside;
        }

        static double SafeRead(string answer)
        {
            double result;
            while (true)
            {
                Console.Write(answer);
                if (double.TryParse(Console.ReadLine(), out result))
                    return result;
                Console.WriteLine("Invalid input! Please entre a numeric value");
            }
        }
    }

    internal class Calculator
    {
    
    }

}