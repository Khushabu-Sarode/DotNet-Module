using System;

class Engine
{
    int cc;

    public Engine(int cc)
    {
        this.cc = cc;
    }

    public void StartEngine()
    {
        Console.WriteLine("Engine Started with " + cc + " cc capacity.");
    }
}

class Car
{
    public string color;
    public string make;

    Engine engine;

    public Car(string color,string make,int cc)
    {
        this.color = color;
        this.make = make;
        engine = new Engine(cc);
    }

    public void StartCar()
    {
        Console.WriteLine("Car Color: " + color);
        Console.WriteLine("Car Make: " + make);
        engine.StartEngine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Car car = new Car("Red", "Toyota", 1500);
        car.StartCar();
    }
}