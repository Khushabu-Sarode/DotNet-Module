using System;

namespace CSharpAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Horizontal Multiplication Tables (1 to 12)\n");

            for (int multiplier = 1; multiplier <= 12; multiplier++)
            {
                for (int num = 1; num <= 12; num++)
                {
                    Console.Write("{0,-15}", $"{num} x {multiplier} = {num * multiplier}");
                }
                Console.WriteLine();             }

            Console.ReadLine();
        }
    }
}