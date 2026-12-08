using System;

namespace CSharpAssignments
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Admission Eligibility Checker ---");

            // Get Marks for Maths
            Console.Write("Enter Marks in Maths: ");
            int maths = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Marks in Physics: ");
            int phy = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Marks in Chemistry: ");
            int chem = Convert.ToInt32(Console.ReadLine());

            int total = maths + phy + chem;

            if (maths >= 65 && phy >= 55 && chem >= 50 && total >= 180)
            {
                Console.WriteLine("\nCongratulations! You are ELIGIBLE for admission.");
            }
            else
            {
                Console.WriteLine("\nSorry. You are NOT ELIGIBLE for admission.");
                
                Console.WriteLine("(Criteria: Maths>=65, Phy>=55, Chem>=50, Total>=180)");
            }

            Console.ReadLine();
        }
    }
}