using System;

class Person1
{
    public string Name;
    public int Age;

    public Person1(String name,int age)
    {
        Name = name;
        Age = age;
    }

    public void DisplayPerson()
    {

        Console.WriteLine("Name:" + Name);
        Console.WriteLine("Age:" + Age);
    }
}

class Employee : Person1
{
    public int EmployeeId;
   
    public Employee(string name, int age, int employeeId) : base(name, age)
    {
        EmployeeId = employeeId;
    }
    public void DisplayEmployee()
    {
        DisplayPerson();
        Console.WriteLine("Employee ID:" + EmployeeId);
    }
}

class Program
{
    static void Main(String[] args)
    {
        Employee e = new Employee("Anamika", 21, 101);
        e.DisplayEmployee();
    }
}
