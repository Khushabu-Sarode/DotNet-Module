using System;

class Box
{
    public double Height { get; set; }
    public double Width { get; set; }
    public double depth { get; set; }


    public Box()  //default constructor
    {
        Height = 0;
        Width = 0;
        depth = 0;
    }

    public Box(double h,double w,double d)  //parameterized constructor
    {
        Height = h;
        Width = w;
        depth = d;
    }

    public Box(Box b)  //copy constructor
    {
        Height = b.Height;
        Width = b.Width;
        depth = b.depth;
    }

    public double CalculateVolume()
    {
        return Height * Width * depth;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Box box1 = new Box();
        Console.WriteLine("Default Constructor volume: " + box1.CalculateVolume());

        Box box2 = new Box(10,5,4);
        Console.WriteLine("Parameterized Constructor volume: " + box2.CalculateVolume());

        Box box3 = new Box(box2);
        Console.WriteLine("Copy Constructor volume: " + box3.CalculateVolume());
    }

}