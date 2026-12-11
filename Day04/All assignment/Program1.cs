using System;
using System.Collections.Generic;
using System.Text;

namespace Dotnet
{
    public class Program1
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("\n======================== Date Class ========================");
            Date d1 = new Date();
            Console.WriteLine(d1.Display());

            Date d2 = new Date() { DD = 12, MM = 3, YYYY = 2026 };
            Console.WriteLine(d2.Display());

            Date d3 = new Date() { DD = 11, MM = 5 };
            Console.WriteLine(d3.Display());

            Date d4 =new Date { MM=5,YYYY=2026 };
            Console.WriteLine(d4.Display());

            Date d5=new Date { YYYY=2005, MM=2, DD=21 };
            Console.WriteLine(d5.Display());

            Console.WriteLine("\n======================== Date Array ========================");
            Date[] dates = new Date[5] { d1, d2, d3, d4, d5 };
            foreach (Date d in dates)
            {
                Console.WriteLine(d.Display());
            }

            Date[] dates1 =
            {
                new Date(),
                new Date { DD = 1, MM = 1, YYYY = 2020 },
                new Date { DD = 2, MM = 2, YYYY = 2027 }
            };
            foreach (Date d in dates1)
            {
                Console.WriteLine(d.Display());
            }
        }
    }
}
