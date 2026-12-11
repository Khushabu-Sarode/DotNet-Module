using System;

class Address
{
    public string city;
    public string state;

    public Address(string city,string state)
    {
        this.city = city;
        this.state = state;
    }
}

class Student
{
  int rollNo;
    string name;
   public  Address address;

    public Student(int rollNo,string name,Address address)
    {
        this.rollNo = rollNo;
        this.name = name;
        this.address = address;
    }

    public void DisplayStudent()
    {
        Console.WriteLine("Roll No:" + rollNo);
        Console.WriteLine("Name:" + name);
        Console.WriteLine("City:" + address.city);
        Console.WriteLine("State:" + address.state);
    }
}

public class Program
{
    static void Main(String[] args)
    {
        Address a = new Address("Pune", "Solapur");
        Student s = new Student(15, "Anamika", a);
        s.DisplayStudent();
    }
}