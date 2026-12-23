namespace Lesson_4;

class Program
{
    static void Main(string[] args)
    {
        #region Task1
        
        // Console.WriteLine("Enter a number:");
        // int number = int.Parse(Console.ReadLine()!);
        //
        // for (int i = 1; i <= 10; i++)
        // {
        //     Console.WriteLine($"{number}*{i}={number * i}");
        // }
        
        #endregion
        
        
        #region Task2
        
        // Console.WriteLine("Enter a number:");
        // int n = int.Parse(Console.ReadLine()!);
        //
        // int sum = 0;
        //
        // for (int i = 2; i <= n; i += 2)
        // {
        //     sum += i;
        // }
        // Console.WriteLine($"Sum of even numbers up to {n}: {sum}");
        #endregion
        
        
        #region Task3
        
        int secretNumber = Random.Shared.Next(1, 101); // 1-დან 100-ის ჩათვლით
        int attempts = 0;

        Console.WriteLine("Guess the number between 1 and 100:");

        while (true)
        {
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("Please enter a valid integer.");
                continue;
            }

            attempts++;

            if (guess < secretNumber)
            {
                Console.WriteLine("Too low! Try again:");
            }
            else if (guess > secretNumber)
            {
                Console.WriteLine("Too high! Try again:");
            }
            else
            {
                Console.WriteLine($"Correct! You guessed it in {attempts} attempts.");
                break;
            }
        }
        #endregion    
    }
}