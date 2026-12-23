namespace Lesson3;

    class Program
    {
        static void Main(string[] args)
        {
            #region if

            // //Console.WriteLine("Enter your age");
            //
            // bool isValidNumber = byte.TryParse(Console.ReadLine(), out byte age);
            //
            // if (isValidNumber && age < 18)
            // {
            //     Console.WriteLine("You can not vote");
            // }    
            // else if (isValidNumber && age >= 18)
            // { 
            //     Console.WriteLine("You can vote");
            // }
            // else
            // {
            //     Console.WriteLine("Invalid age");
            // }
             #endregion
             
             #region switch
            // Console.WriteLine("Enter your gender");
            // String gender = Console.ReadLine();
            //
            // switch  (gender)
            // {
            //     case "Female": Console.WriteLine("You are a female");
            //         break;
            //     case "Male": Console.WriteLine("You are a male");
            //         break;
            //     default: Console.WriteLine("Invalid input");
            //         break;
            // }
             #endregion
             
             // ბილეთის ფასის კალკულატორი: ასაკი 0–120; ბავშვი < 12 — 5 GEL, სტუდენტი 12-25 — 8, სხვა 25< — 12; არასწორი შეყვანა უარყავით.
             //
             //     მუშაობის ეტაპები
             // განსაზღვრეთ შეყვანა, შედეგი და საჭირო ტიპები.
             //     დაწერეთ მინიმალური სამუშაო ვარიანტი.
             //     შეამოწმეთ ჩვეულებრივი და საზღვრული შემთხვევები.
             
             #region cw
             Console.WriteLine("Enter your age");

             byte age;
             if (!byte.TryParse (Console.ReadLine(), out age) || age < 0 || age > 120)
             {
                 Console.WriteLine("Invalid age");
             }
             else if (age < 12)
             {
                 Console.WriteLine("Ticket Price: 5 GEL");
             }
             else if (age <= 25)

             {
                 Console.WriteLine("Ticket Price: 8 GEL");
             }
             else
             {
                 Console.WriteLine("Ticket Price: 12 GEL");
             }
             #endregion
             
             
        }
    }
 