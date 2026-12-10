using System;

namespace Assignment3
{
    public class Example
    {
        public int Multiply(int a, int b = 2, int c = 3)
        {
            return a * b * c;
        }

        public int Multiply(params int[] numbers)
        {
            int result = 1;
            foreach (int num in numbers)
            {
                result *= num;
            }
            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Example ex = new Example();

            Console.WriteLine(ex.Multiply(5));
            Console.WriteLine(ex.Multiply(a: 5, c: 10, b: 4));
            Console.WriteLine(ex.Multiply(2, 5, 10));
            Console.WriteLine(ex.Multiply(2, 3, 4, 5));

            Console.ReadLine();
        }
    }
}