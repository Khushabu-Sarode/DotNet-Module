using System;

namespace IntegerArrayMenu
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- Menu ---");
                Console.WriteLine("1. Display array elements");
                Console.WriteLine("2. Sum of Array elements");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Array Elements: " + string.Join(", ", numbers));
                        break;
                    case 2:
                        int sum = 0;
                        foreach (int num in numbers)
                        {
                            sum += num;
                        }
                        Console.WriteLine($"Sum of elements: {sum}");
                        break;
                    case 0:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}