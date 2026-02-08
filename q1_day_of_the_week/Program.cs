namespace q1_day_of_the_week
{
    internal class Program
    {

        enum DayOfWeek
        {
            Saturday = 1, // 1
            Sunday,   // 2
            Monday,   // 3
            Tuesday,  // 4
            Wednesday,// 5
            Thursday, // 6
            Friday    // 7
        }

        static void Main(string[] args)
        {
            // get day number from user
            Console.Write("Enter a day number (1-7): ");
            int inputDayNumber = Int32.Parse(Console.ReadLine());

            if (inputDayNumber == 0 || inputDayNumber > 7)
            {

                Console.WriteLine($"{(DayOfWeek)inputDayNumber} is wrong number");


            }
            else
            {
                Console.WriteLine($"Day:{(DayOfWeek)inputDayNumber}");

                // Switch Statment

                switch ((DayOfWeek)inputDayNumber)
                {
                    case DayOfWeek.Saturday:
                    case DayOfWeek.Friday:
                        Console.WriteLine("It's a Weekend");
                        break;
                    default:
                        Console.WriteLine("It's a Workday");
                        break;
                }
            }



        }
    }
}
