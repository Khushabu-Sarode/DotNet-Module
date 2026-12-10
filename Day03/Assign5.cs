using System;

namespace Assignment5
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        public void Display()
        {
            Console.WriteLine($"Name: {FirstName} {LastName}, Age: {Age}");
        }
    }

    public static class PersonExtensions
    {
        public static string GetFullName(this Person p)
        {
            return p.FirstName + " " + p.LastName;
        }

        public static bool IsAdult(this Person p)
        {
            if (p.Age >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person { FirstName = "John", LastName = "Doe", Age = 25 };
            
            p1.Display();
            Console.WriteLine(p1.GetFullName());
            Console.WriteLine(p1.IsAdult());

            Console.ReadLine();
        }
    }
}