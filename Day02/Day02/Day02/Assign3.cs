using System;

namespace ArrayAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] cities = { "New York", "London", "Tokyo", "Paris", "Berlin", "Sydney" };

            Console.WriteLine("Original Array: " + string.Join(", ", cities));

            
            string[] firstThree = cities[..3]; 
            Console.WriteLine("\nFirst 3 cities [..3]: " + string.Join(", ", firstThree));

            string[] middleCities = cities[2..^2]; 
            Console.WriteLine("Middle cities [2..^2]: " + string.Join(", ", middleCities));

            string[] lastTwo = cities[^2..]; 
            Console.WriteLine("Last 2 cities [^2..]: " + string.Join(", ", lastTwo));
        }
    }
}