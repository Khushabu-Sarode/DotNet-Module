using System;

namespace Assignment2
{
    public class Box
    {
        public double height { get; set; }
        public double width { get; set; }
        public double depth { get; set; }

        public Box()
        {
            height = 1;
            width = 1;
            depth = 1;
        }

        public Box(double h, double w, double d)
        {
            height = h;
            width = w;
            depth = d;
        }

        public Box(Box b)
        {
            height = b.height;
            width = b.width;
            depth = b.depth;
        }

        public double CalculateVolume()
        {
            return height * width * depth;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Box box1 = new Box(5.5, 4.0, 3.2);
            Console.WriteLine(box1.CalculateVolume());

            Box box2 = new Box(box1);
            Console.WriteLine(box2.CalculateVolume());

            Console.ReadLine();
        }
    }
}