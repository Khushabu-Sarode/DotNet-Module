using System;

namespace CSharpAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number:");
            string input1 = Console.ReadLine();

            Console.WriteLine("Enter the second number:");
            string input2 = Console.ReadLine();

            if (double.TryParse(input1, out double num1) && double.TryParse(input2, out double num2))
            {
                Console.WriteLine("\n--- Results ---");
                Console.WriteLine($"Addition: {num1} + {num2} = {num1 + num2}");
                Console.WriteLine($"Subtraction: {num1} - {num2} = {num1 - num2}");
                Console.WriteLine($"Multiplication: {num1} * {num2} = {num1 * num2}");
                
                // Check for division by zero
                if (num2 != 0)
                {
                    Console.WriteLine($"Division: {num1} / {num2} = {num1 / num2}");
                }
                else
                {
                    Console.WriteLine("Division: Cannot divide by zero!");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter valid numbers.");
            }
            
            Console.ReadLine();
        }
    }
}