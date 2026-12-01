using System;
using System.IO.Compression;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignment = new Assignment("Olumide Ogunyemi","Inheritance");
        Console.WriteLine(assignment.GetSummary());

        MathAssignment mathAssignment = new MathAssignment("Olumide Ogunyemi","Fractions","7.3","8-19");
        Console.WriteLine(mathAssignment.GetHomeworkList());

        WritingAssignment writingAssignment = new WritingAssignment("Olumide Ogunyemi","Mastering Inheritance","Olumide finally understands Abstration, Encapsulation and Inheritance");
        Console.WriteLine(writingAssignment.GetWritingInformation());
    }
}