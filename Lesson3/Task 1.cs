namespace Lesson3;

public static class Task2
{
    public static void Run()
    {
        Console.WriteLine("Enter the first number:");
        int first = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Enter the second number:");
        int second = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Enter the third number:");
        int third = int.Parse(Console.ReadLine()!);

        if (first >= second && first >= third)
        {
            Console.WriteLine($"The first number ({first}) is the maximum among the numbers.");
        }
        else if (second >= first && second >= third)
        {
            Console.WriteLine($"The second number ({second}) is the maximum among the numbers.");
        }
        else
        {
            Console.WriteLine($"The third number ({third}) is the maximum among the numbers.");
        }
    }
}