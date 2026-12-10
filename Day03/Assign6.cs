using System;
using System.Globalization;

namespace Assignment6
{
    public static class StringExtensions
    {
        public static string ToPascal(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;
                
            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
            return textInfo.ToTitleCase(str.ToLower());
        }

        public static int CountWords(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return 0;
                
            string[] words = str.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        public static string ToReverse(this string str)
        {
            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string myString = "hello world this is csharp";

            Console.WriteLine(myString.ToPascal());
            Console.WriteLine(myString.CountWords());
            Console.WriteLine(myString.ToReverse());

            Console.ReadLine();
        }
    }
}