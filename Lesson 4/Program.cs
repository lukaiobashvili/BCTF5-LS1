namespace Lesson_4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter your Name");
        string name = Console.ReadLine();
        
        Console.WriteLine("Hello" +name + " !");
        
        Console.WriteLine($"Hello " {name}
        " your Age")
        };
        int age = int.Parse(Console.ReadLine());
    }
}