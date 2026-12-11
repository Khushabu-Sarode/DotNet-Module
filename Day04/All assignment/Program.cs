using System;
class Proram
{
    static void Main(string[] args)
    {
        String[] names = { "Anamika", "Shreyash", "Aditi", "Hardik", "Priya", "Harsh", "Disha", "Abhishek", "Adarsh","vivek" };
        foreach(String item in names)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("================================");
        foreach (String item in names)
        { 
            Console.WriteLine(item.ToUpper());
        }
        Console.WriteLine("================================");
        foreach(String item in names)
        {
            Console.WriteLine(item.ToLower());
        }
        Console.WriteLine("================================");
        Array.Sort(names);
        foreach (String item in names)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("================================");
        Array.Reverse(names);
        foreach (String item in names)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine("================================");
        foreach(String  item in names)
        {
            char[] charArray = item.ToCharArray();
            Array.Reverse(charArray);
            String reversedItem = new string(charArray);
            Console.WriteLine(reversedItem);
        }
        Console.WriteLine("================================");
        String longestName = "";
        foreach (String item in names)
        {
            if (item.Length > longestName.Length)
            {
                longestName = item;
            }
        }
        Console.WriteLine("Longest name: " + longestName);
        Console.WriteLine("================================");
        String shortestName = names[0];
        foreach (String item in names)
        {
            if (item.Length < shortestName.Length)
            {
                shortestName = item;
            }
        }
        Console.WriteLine("Shortest name: " + shortestName);
    }
}