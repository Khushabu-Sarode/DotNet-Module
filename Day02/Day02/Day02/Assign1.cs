using System;

namespace ArrayAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 10, 20, 30, 40, 50, 60, 70, 80 };

            Console.WriteLine("Original Array: " + string.Join(", ", numbers));

            Console.WriteLine("Last element (^1): " + numbers[^1]);
            Console.WriteLine("Second last element (^2): " + numbers[^2]);
            Console.WriteLine("Third last element (^3): " + numbers[^3]);
        }
    }
}