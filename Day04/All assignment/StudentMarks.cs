using System;

class StudentMarks
{
    int[] marks = new int[5];

    public int this[int index]
    {
        get { return marks[index]; }
        set { marks[index] = value; }
    }
}

class Program
{
    static void Main(String[] args)
    {
        StudentMarks s = new StudentMarks();

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Enter marks of student " + (i + 1) + ": ");
            s[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nStudent Marks:");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Student " + (i + 1) + ": " + s[i]);
        }
    }
}