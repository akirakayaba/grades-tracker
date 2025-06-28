using System;

namespace project_one
{
    public class Evaluation
    {
        public string description { get; set; } = string.Empty;
        public double weight { get; set; }
        public int outOf { get; set; }
        public double? earnedMarks { get; set; }

        public void display_evaluations()
        {
            if (earnedMarks.HasValue)
            {
                double percent = (earnedMarks.Value / outOf) * 100;
                double course_marks = (percent * weight) / 100;

                Console.Write($"{earnedMarks.Value,12:F1}");
                Console.Write($"{outOf,10:F1}");
                Console.Write($"{percent,10:F1}");
                Console.Write($"{course_marks,17:F1}");
                Console.Write($"{weight,13:F1}");
            }
            else
            {
                Console.Write($"{"",12}");
                Console.Write($"{outOf,10:F1}");
                Console.Write($"{0.0,10:F1}");
                Console.Write($"{0.0,17:F1}");
                Console.Write($"{weight,13:F1}");
            }
            Console.WriteLine();
        }
    }
}