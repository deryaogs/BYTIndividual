using System;

namespace Assignment3Task2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Calculator:\n");

            Calculator add = new Calculator(30, 8, '+');
            Console.WriteLine($"30 + 8 = {add.Calculate()}");

            Calculator sub = new Calculator(30, 8, '-');
            Console.WriteLine($"30 - 8 = {sub.Calculate()}");

            Calculator mul = new Calculator(30, 8, '*');
            Console.WriteLine($"30 * 8 = {mul.Calculate()}");

            Calculator div = new Calculator(32, 8, '/');
            Console.WriteLine($"32 / 8 = {div.Calculate()}");
        }
    }
}