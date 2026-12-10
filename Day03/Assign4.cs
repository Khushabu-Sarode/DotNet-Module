using System;

namespace Assignment4
{
    public class Math
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }

        public float Add(float a, float b)
        {
            return a + b;
        }

        public int Add(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Math mathObj = new Math();

            Console.WriteLine(mathObj.Add(a: 10, b: 20));
            Console.WriteLine(mathObj.Add(10, 20, 30));
            Console.WriteLine(mathObj.Add(10.5f, 20.5f));
            Console.WriteLine(mathObj.Add(10, 20, 30, 40, 50));

            Console.ReadLine();
        }
    }
}