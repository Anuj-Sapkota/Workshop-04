using Task01;
using System;

class Program
{
    public static void Main(string[] args)
    {
        //Object Creation
        Student s1 = new Student();
        Student s2 = new Student();
        
        //Assigning Values
        s1.Name = "Anuj";
        s1.Address = "Urlabari";
        s1.Grade = "A";

        s2.Name = "Ankit";
        s2.Address = "Pokhara";
        s2.Grade = "B";
        
        //displaying the field values for s1
        Console.WriteLine("Student 1:");
        Console.WriteLine($"Name: {s1.Name}, Address: {s1.Address}, Grade: {s1.Grade}");
        
        //displaying the field values for s2
        Console.WriteLine("Student 2:");
        Console.WriteLine($"Name: {s2.Name}, Address: {s2.Address}, Grade: {s2.Grade}");

        //displaying the  static field
        Console.WriteLine($"School Name: {Student.SchoolName}");
    }
}
