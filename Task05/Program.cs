using Task05;
using System;

class Program
{
    static void Main()
    {
        // ----------------------DAY CHECK------------------------------

        Console.Write("Enter a day: ");
        string day = Console.ReadLine().Trim().ToLower();

        DayType result;

        if (day == "friday" || day == "saturday")
        {
            result = DayType.Weekend;
        }
        else
        {
            result = DayType.Weekday;
        }

        Console.WriteLine("It is: " + result);
        Console.WriteLine("----------------------------------");

        // ----------------------RECORDS------------------------------
        // First book
        Book book1 = new Book("The Alchemist", "Paulo Coelho", 599.0);

        // Second book using "with" (copy + modify)
        Book book2 = book1 with
        {
            title = "Deep Work",
            price = 750.0
        };

        // Print first object
        Console.WriteLine("Book 1:");
        Console.WriteLine(book1);

        Console.WriteLine("----------------------------------");

        // Deconstruct second object
        var (title, author, price) = book2;

        Console.WriteLine("Book 2 Details:");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);
    }
}