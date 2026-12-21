namespace Lesson3;

public static class Task1
{
    public static void Run()
    {
        Console.WriteLine("Enter your age:");
        int age = int.Parse(Console.ReadLine()!);

        if (age >= 18)
        {
            Console.WriteLine("Congratulations! You are eligible to vote.");
        }
        else
        {
            Console.WriteLine("Unfortunately, you are not yet eligible to vote.");
        }
    }
}