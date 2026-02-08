namespace mini_student_grade_manager
{
    internal class Program
    {

        enum Grade
        {
            A, B, C, D, F
        }

        static Grade GetGrade(int score)
        {
            if (score >= 90) return Grade.A;
            else if (score >= 80) return Grade.B;
            else if (score >= 70) return Grade.C;
            else if (score >= 60) return Grade.D;
            else return Grade.F;
        }

        static double CalculateAverage(int[] scores)
        {
            int sum = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                sum += scores[i];
            }
            return (double)sum / scores.Length;
        }

        static void GetHighestScore(int[] scores, out int highest)
        {
            highest = scores[0];
            for (int i = 1; i < scores.Length; i++)
            {
                if (scores[i] > highest)
                    highest = scores[i];
            }
        }

        static void Main(string[] args)
        {
            int[] scores = new int[5];

            for (int i = 0; i < scores.Length; i++)
            {
                Console.Write($"Enter score for student {i + 1}: ");
                scores[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n--- Report ---");


            for (int i = 0; i < scores.Length; i++)
            {
                Grade grade = GetGrade(scores[i]);
                Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {grade}");
            }


            double average = CalculateAverage(scores);

            GetHighestScore(scores, out int highest);

            Console.WriteLine($"\nAverage = {average}");
            Console.WriteLine($"Highest Score = {highest}");
        }
    }
}
