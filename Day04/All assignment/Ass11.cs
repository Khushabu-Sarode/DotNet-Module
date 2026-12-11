using System;
class Program
{
    static void Main(string[] args)
    {
        String sentence;
        int wordCount = 0;

        Console.WriteLine("Enter a sentence:");
        sentence = Console.ReadLine();

        wordCount = sentence.Split(' ').Length;
        Console.WriteLine("Word count:" + wordCount);
        Console.ReadLine();
    }
}
