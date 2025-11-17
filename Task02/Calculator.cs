namespace Task02;

public class Calculator
{
    //void method that returns something
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the calculator!");
    }
    
    //method that adds
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Multiply(int a, int b = 1)
    {
        return a * b;
    }
    
}