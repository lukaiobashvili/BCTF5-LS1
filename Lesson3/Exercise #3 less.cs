namespace Lesson3;

public class Exercise__3_less
{
    public static void Main()
    {
        int age;

        Console.WriteLine("Enter your age:");
        age = int.Parse(Console.ReadLine()!);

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