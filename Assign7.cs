using System;

namespace CSharpAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            // Outer loop for the numbers 1 through 12
            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine($"--- Multiplication Table of {i} ---");
                
                // Inner loop to calculate and print the multiples
                for (int j = 1; j <= 10; j++) // Printing up to 10 (you can change this to 12 if needed)
                {
                    Console.WriteLine($"{i} * {j} = {i * j}");
                }
                Console.WriteLine(); // Empty line for better readability between tables
            }

            Console.ReadLine();
        }
    }
}