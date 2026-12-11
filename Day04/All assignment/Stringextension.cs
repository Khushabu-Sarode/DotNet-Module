
using System;

static class MyExtensions
{
    // 1. Convert to Pascal Case
    public static string ToPascal(this string str)
    {
        string result = "";

        string[] words = str.Split(' ');

        foreach (string word in words)
        {
            if (word.Length > 0)
            {
                result += char.ToUpper(word[0]) + word.Substring(1);
            }
        }
        return result;
    }

    // 2. Count Words
    public static int CountWords(this string str)
    {
        if (str == "")
            return 0;

        return str.Split(' ').Length;
    }

    // 3. Reverse String
    public static string ToReverse(this string str)
    {
        string result = "";

        for (int i = str.Length - 1; i >= 0; i--)
        {
            result += str[i];
        }

        return result;
    }
}

class Program
{
    static void Main()
    {
        string str = "Anamika Nandkumar Vyavahare";

        Console.WriteLine("Original: " + str);

        Console.WriteLine("Pascal: " + str.ToPascal());

        Console.WriteLine("Word Count: " + str.CountWords());

        Console.WriteLine("Reverse: " + str.ToReverse());
    }
}
