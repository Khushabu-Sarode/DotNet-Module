using System;

enum Month
{
    January,
    February,
    March,
    April,
    May,
    June,
    July,
    August,
    September,
    October,
    November,
    December
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Months");
        foreach (Month month in Enum.GetValues(typeof(Month)))
        {
            Console.WriteLine(month);
        }
    }
}