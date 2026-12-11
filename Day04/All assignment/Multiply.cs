using System;
class Multiply
{
    public int MultiplyNumbers(int a, int b=1,int c=1)
    {
        return a * b*c;
    }

    public int MultiplyNamed(int a,int b,int c)
    {
        return a * b * c;
    }

    public int MultiplyPositional(int a, int b = 1, int c = 1)
    {
        return a * b * c;
    }

    public int MultiplyParams(params int[] numbers)
    {
        int result = 1;
        foreach (int number in numbers)
        {
            result *= number;
        }
        return result;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Multiply multiply = new Multiply();

       //optional paameter
       Console.WriteLine("optional parameter:"+multiply.MultiplyNumbers(5,8));

        //named parameter
        Console.WriteLine("named parameter:" + multiply.MultiplyNamed(b: 5, a: 8, c: 2));

        //positional parameter
        Console.WriteLine("positional parameter:" + multiply.MultiplyPositional(5, 8, 2));

        //params parameter
        Console.WriteLine("params parameter:" + multiply.MultiplyParams(5, 8, 2, 3));
    }
}