using System;

namespace Assignment1
{
    public class Date
    {
        public int dd { get; set; }
        public int mm { get; set; }
        public int yy { get; set; }

        public Date()
        {
            dd = 1;
            mm = 1;
            yy = 2000;
        }

        public Date(int d, int m, int y)
        {
            dd = d;
            mm = m;
            yy = y;
        }

        public void showDate()
        {
            Console.WriteLine($"{dd:D2}/{mm:D2}/{yy}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Date d1 = new Date();
            d1.showDate();

            Date d2 = new Date(25, 12, 2023);
            d2.showDate();

            Date d3 = new Date() { dd = 14, mm = 8, yy = 2024 };
            d3.showDate();

            Date d4 = new Date() { dd = 1, yy = 2025 };
            d4.showDate();

            Console.ReadLine();
        }
    }
}