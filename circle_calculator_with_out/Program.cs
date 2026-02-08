namespace circle_calculator_with_out
{
    internal class Program
    {
        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }
        static void Main(string[] args)
        {
            Console.Write("Enter radius: ");
            double radius = double.Parse(Console.ReadLine());

            double area, circumference;


            CalculateCircle(radius, out area, out circumference);

            Console.WriteLine($"Area = {area}");
            Console.WriteLine($"Circumference = {circumference}");
        }
    }
}
