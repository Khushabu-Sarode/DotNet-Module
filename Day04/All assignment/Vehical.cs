using System;

class Vehicle
{
    public string VehicleType;

    public Vehicle(string vehicleType)
    {
        VehicleType = vehicleType;
    }

    public void DisplayVehicle()
    {
        Console.WriteLine("Vehicle Type: " + VehicleType);
    }
}
 class Car:Vehicle
{
    public string brand;
    public Car(string vehicleType, string brand) : base(vehicleType)
    {
        this.brand = brand;
    }
    public void DisplayCar()
    {
        DisplayVehicle();
        Console.WriteLine("Car Brand: " + brand);
    }
}

class ElectricalCar : Car
{
    public double batteryCapacity;

    public ElectricalCar(string vehicleType, string brand, double batteryCapacity) : base(vehicleType, brand)
    {
        this.batteryCapacity = batteryCapacity;
    }

    public void DisplayElectricalCar()
    {
        DisplayCar();
        Console.WriteLine("Battery Capacity: " + batteryCapacity + " kWh");
    }
}

class program
{
    static void Main(string[] args)
    {
        ElectricalCar eCar = new ElectricalCar("Electric Car", "Tesla", 100.0);
        eCar.DisplayElectricalCar();
    }

}