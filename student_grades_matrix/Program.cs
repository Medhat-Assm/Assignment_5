namespace student_grades_matrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int students = 3;
            int subjects = 4;

            int[,] grades = new int[students, subjects];

            // Read grades
            for (int i = 0; i < students; i++)
            {
                Console.WriteLine($"\nEnter grades for Student {i + 1}:");

                for (int j = 0; j < subjects; j++)
                {
                    Console.Write($"Subject {j + 1}: ");
                    grades[i, j] = int.Parse(Console.ReadLine());
                }
            }

            int classSum = 0;

            // Calculate each student's average
            for (int i = 0; i < students; i++)
            {
                int studentSum = 0;

                for (int j = 0; j < subjects; j++)
                {
                    studentSum += grades[i, j];
                }

                double studentAverage = (double)studentSum / subjects;
                Console.WriteLine($"Student {i + 1} Average = {studentAverage}");

                classSum += studentSum;
            }

            // Overall class average
            double classAverage = (double)classSum / (students * subjects);
            Console.WriteLine($"\nClass Average = {classAverage}");
        }
    }
}
