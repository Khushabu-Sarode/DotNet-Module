using System;

class Calculator
{
    public void calculate(int no, out int square, out int cube, ref int sum, ref int count)
    {
        square = no * no;
        cube = no * no * no;

        int temp = no;

        sum = 0;
        count = 0;

        while (temp > 0)
        {
            int digit = temp % 10;

            sum += digit;
            count++;

            temp = temp / 10;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number:"); 
        int number = Convert.ToInt32(Console.ReadLine());

        int square, cube;
        int sum = 0, count = 0;

        Calculator calc = new Calculator();
        calc.calculate(number, out square, out cube, ref sum, ref count);

        Console.WriteLine($"Square: {square}");
        Console.WriteLine($"Cube: {cube}");
        Console.WriteLine($"Sum of digits: {sum}");
        Console.WriteLine($"Count of digits: {count}");
    }
}