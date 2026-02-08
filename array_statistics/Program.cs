namespace array_statistics
{
    internal class Program
    {
        static void Main(string[] args)
        {



            // Ask for size
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());


            int[] numbers = new int[size];

            // Read elements
            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element [{i + 1}]: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int max = numbers[0];
            int min = numbers[0];

            // Calculate sum, max, min
            for (int i = 0; i < size; i++)
            {
                sum += numbers[i];

                if (numbers[i] > max)
                    max = numbers[i];

                if (numbers[i] < min)
                    min = numbers[i];
            }

            double average = (double)sum / size;

            Console.WriteLine($"\nSum = {sum}");
            Console.WriteLine($"Average = {average}");
            Console.WriteLine($"Max = {max}");
            Console.WriteLine($"Min = {min}");

            // Reverse order
            Console.Write("Array in reverse order:");
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write(numbers[i] + " ");
            }

        }
    }
}
