using Task04;
using System;

class Program
{
    static void Main()
    {
        // Object 1 — default constructor
        Player p1 = new Player();
        Console.WriteLine("Player 1:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        Console.WriteLine("--------------------------------");

        // Object 2 — parameterized constructor
        Player p2 = new Player("Anuj", 5, 100);
        Console.WriteLine("Player 2:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);
    }
}