using System;

class Math
{
    public int Addition(int a,int b)
    {
        return a + b;
    }

    public int Addition(int a,int b,int c)
    {
        return a + b + c;
    }

    public float Addition(float a,float b)
    {
        return a + b;
    }

    public int AdditionalOptional(int a,int b=10,int c=20)
    {
        return a + b + c;
    }

    public int Additionparams(params int[] numbers)
    {
        int sum = 0;

        foreach(int num in numbers)
        {
            sum = sum + num;
        }
        return sum;
    }
}

class Program
{

    static void Main(string[] args)
    {
        Math obj = new Math();

        Console.WriteLine("Addition of 2 numbers:" + obj.Addition(10, 20));
        Console.WriteLine("Addition of 3 numbers:" + obj.Addition(10, 20, 30));
        Console.WriteLine("Addition of 2 floats:" + obj.Addition(10.5f, 20.5f));
        Console.WriteLine("Addition with optional parameters:" + obj.AdditionalOptional(10));
        Console.WriteLine("Named parameters:" + obj.AdditionalOptional(c: 30, a: 10,b:20));
        Console.WriteLine("positional parameters:" + obj.AdditionalOptional(10, 20, 30));
        Console.WriteLine("Addition with params:" + obj.Additionparams(10, 20, 30));
    }
}