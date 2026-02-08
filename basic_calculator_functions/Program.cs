namespace basic_calculator_functions
{
    internal class Program
    {
        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                return double.NaN; // graceful handling
            }

            return a / b;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.Write("Enter operation (+, -, *, /): ");
            char op = char.Parse(Console.ReadLine());

            double result;

            switch (op)
            {
                case '+':
                    result = Add(num1, num2);
                    break;

                case '-':
                    result = Subtract(num1, num2);
                    break;

                case '*':
                    result = Multiply(num1, num2);
                    break;

                case '/':
                    result = Divide(num1, num2);
                    break;

                default:
                    Console.WriteLine("Invalid operation.");
                    return;
            }

            if (!double.IsNaN(result))
                Console.WriteLine($"Result = {result}");
        }

    }
}
