
using System;

class Person
{
    string firstname;
    string lastname;
    int age;

    public Person(string firstname, string lastname, int age)
    {
        this.firstname = firstname;
        this.lastname = lastname;
        this.age = age;
    }

    public void Display()
    {
        Console.WriteLine("First Name: " + firstname);
        Console.WriteLine("Last Name: " + lastname);
        Console.WriteLine("Age: " + age);
    }

    public string Getfullname()
    {
        return firstname + " " + lastname;
    }

    public bool IsAdult()
    {
        if (age >= 18)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Person p1 = new Person("Anamika", "Vyavahare", 22);

        Console.WriteLine("Person Details:");
        p1.Display();

        Console.WriteLine("Full Name: " + p1.Getfullname());
        Console.WriteLine("Is Adult: " + p1.IsAdult());
    }
}
