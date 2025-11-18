using Task03;
using System;

class Program
{
    static void Main()
    {
        ParameterDemo demo = new ParameterDemo();

        // calling ref method
        int value = 5;
        demo.Increase(ref value);
        Console.WriteLine("After Increase: " + value);

        // calling out method
        string full;
        demo.GetFullName(out full);
        Console.WriteLine("Full Name: " + full);

        // calling sumAll method
        int result = demo.SumAll(10, 20, 30, 40);
        Console.WriteLine("Sum: " + result);
    }
}
