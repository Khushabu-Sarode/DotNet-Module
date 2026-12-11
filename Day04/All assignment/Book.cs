using System;

struct Book
{

    public string Title;
    public string Author;
    public int Year;
    public void DisplayInfo()
    {
        Console.WriteLine($"Title: {Title}, Author: {Author}, Year: {Year}");
    }

}

public class Program
{
    public static void Main(string[] args)
    {
        Book b1 = new Book();
        Console.WriteLine("Enter details of the book1:");

        Console.Write("Title:");
        b1.Title = Console.ReadLine();

        Console.Write("Author:");
        b1.Author = Console.ReadLine();

        Console.Write("Year:");
        b1.Year = Convert.ToInt32(Console.ReadLine());


        Book b2 = new Book();
        Console.WriteLine("Enter details of the book2:");

        Console.Write("Title:");
        b2.Title = Console.ReadLine();

        Console.Write("Author:");
        b2.Author = Console.ReadLine();

        Console.Write("Year:");
        b2.Year = Convert.ToInt32(Console.ReadLine());

        Book b3 = new Book();
        Console.WriteLine("Enter details of the book3:");

        Console.Write("Title:");
        b3.Title = Console.ReadLine();

        Console.Write("Author:");
        b3.Author = Console.ReadLine();

        Console.Write("Year:");
        b3.Year = Convert.ToInt32(Console.ReadLine());

        b1.DisplayInfo();
        b2.DisplayInfo();
        b3.DisplayInfo();

    }
}