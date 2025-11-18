namespace Task03;

public class ParameterDemo
{
    // 1. REF parameter that increases the value by 10
    public void Increase(ref int number)
    {
        number = number + 10;
    }

    // 2. OUT parameter that assign the full name into the out parameter
    public void GetFullName(out string fullname)
    {
        fullname = "Anuj Sapkota"; 
    }

    // 3. method that returns the sum of all numbers passed
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            sum += n;
        }
        return sum;
    }
}