using System;
using System.Collections.Generic;

namespace project_one
{
    public class Course
    {
        public string code { get; set; } = string.Empty;
        public List<Evaluation>? evaluations { get; set; } = new List<Evaluation>();

        public void display_course()
        {
            Console.Write($"{code,-19}");

            if (evaluations != null && evaluations.Count > 0)
            {
                double marks_earned = 0;
                double weight_earned = 0;
                double percent = 0;

                foreach (var evaluation in evaluations)
                {
                    // Only include evaluations where earnedMarks is not null
                    if (evaluation.earnedMarks.HasValue)
                    {
                        double evaluation_percent = (evaluation.earnedMarks.Value / evaluation.outOf) * 100;
                        double course_marks = (evaluation_percent * evaluation.weight) / 100;
                        marks_earned += course_marks;
                        weight_earned += evaluation.weight;
                    }
                }

                // Calculate percentage only if there's weight to avoid division by zero
                if (weight_earned > 0)
                {
                    percent = (marks_earned / weight_earned) * 100;
                }

                Console.Write($"{marks_earned,12:F1}");
                Console.Write($"{weight_earned,18:F1}");
                Console.Write($"{percent,17:F1}");
            }
            else
            {
                Console.Write($"{0.0,12:F1}");
                Console.Write($"{0.0,18:F1}");
                Console.Write($"{0.0,17:F1}");
            }
            Console.WriteLine();
        }
    }
}