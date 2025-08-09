using System;
using System.Collections.Generic;

namespace Student_Grade_Analyzer;

public static class Program
{
    public static void Main()
    {

        List<int> grades = new List<int>();
        int countA = 0, countB = 0, countC = 0, countD = 0, countF = 0;

        Console.WriteLine("Enter 7 student grades (0–100):");

        // Input grades 
        for (int i = 0; i < 7; i++)
        {
            while (true)// Validate the grades 
            {
                Console.Write($"Grade {i + 1}: ");
                if (int.TryParse(Console.ReadLine(), out int grade))
                {
                    if (grade >= 0 && grade <= 100)
                    {
                        grades.Add(grade);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Grade must be between 0 and 100.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                }
            }
        }

        Console.WriteLine("\nResults:");
        foreach (int grade in grades)
        {
            string letterGrade = "";

            // Pre-categorize for switch
            int category = grade / 10; // e.g., 95 -> 9, 84 -> 8, etc.

            switch (category)
            {
                case 10: // grade = 100
                case 9:
                    letterGrade = "A";
                    countA++;
                    break;
                case 8:
                    letterGrade = "B";
                    countB++;
                    break;
                case 7:
                    letterGrade = "C";
                    countC++;
                    break;
                case 6:
                    letterGrade = "D";
                    countD++;
                    break;
                default:
                    letterGrade = "F";
                    countF++;
                    break;
            }

            Console.WriteLine($"Grade: {grade} → Letter: {letterGrade}");
        }

        // Show count per grade
        Console.WriteLine("\nGrade Counts:");
        Console.WriteLine($"A: {countA}");
        Console.WriteLine($"B: {countB}");
        Console.WriteLine($"C: {countC}");
        Console.WriteLine($"D: {countD}");
        Console.WriteLine($"F: {countF}");
    }
}


