using System;

namespace CSharpAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            // args array holds the command line arguments
            if (args.Length > 0)
            {
                string name = args[0];
                Console.WriteLine($"Welcome {name}");
            }
            else
            {
                Console.WriteLine("No name was provided as a command line argument.");
                Console.WriteLine("Try running it like this: application.exe John");
            }
            
            Console.ReadLine();
        }
    }
}