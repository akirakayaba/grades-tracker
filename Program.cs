using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Schema;
using Newtonsoft.Json.Linq;

namespace project_one
{
    internal class Program
    {
        private const string path = "grade.json";
        private const string schema_path = "gradeSchema.json";

        static void Main(string[] args)
        {
            List<Course> courseList = new List<Course>();

            // Load existing data or create new file
            if (File.Exists(path))
            {
                try
                {
                    courseList = LoadCoursesFromFile(path);
                    Console.WriteLine("Data loaded successfully from grades.json");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading data: {ex.Message}");
                    Console.WriteLine("Starting with empty dataset...");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.Write("Grades data file grades.json not found. Create new file (y/n): ");
                ConsoleKeyInfo createKey = Console.ReadKey();
                Console.WriteLine();

                if (createKey.KeyChar == 'Y' || createKey.KeyChar == 'y')
                {
                    Console.WriteLine("New data set created. Press any key to continue...");
                    Console.ReadKey();
                }
                else
                {
                    Environment.Exit(0);
                }
            }

            // Main application loop
            bool continueRunning = true;
            while (continueRunning)
            {
                Console.Clear();
                DisplayMainMenu(courseList);

                Console.Write("Enter a command: ");
                ConsoleKeyInfo key = Console.ReadKey();
                Console.WriteLine();

                if (key.KeyChar == 'A' || key.KeyChar == 'a')
                {
                    AddCourse(courseList);
                }
                else if (char.IsDigit(key.KeyChar))
                {
                    int courseIndex = int.Parse(key.KeyChar.ToString()) - 1;
                    if (courseIndex >= 0 && courseIndex < courseList.Count)
                    {
                        ManageCourse(courseList, courseIndex);
                    }
                    else
                    {
                        Console.WriteLine("Invalid course number. Press any key to continue...");
                        Console.ReadKey();
                    }
                }
                else if (key.KeyChar == 'X' || key.KeyChar == 'x')
                {
                    continueRunning = false;
                }
                else
                {
                    Console.WriteLine("Invalid command. Press any key to continue...");
                    Console.ReadKey();
                }

                // Save data after each operation
                try
                {
                    SaveCoursesToFile(courseList, path);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving data: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private static void DisplayMainMenu(List<Course> courseList)
        {
            Console.WriteLine("                           ~ GRADES TRACKING SYSTEM ~");
            Console.WriteLine("+------------------------------------------------------------------------------+");
            Console.WriteLine("|                                Grades Summary                                |");
            Console.WriteLine("+------------------------------------------------------------------------------+");
            Console.WriteLine();

            if (courseList.Count > 0)
            {
                Console.WriteLine("#:Course             Marks Earned            Out Of           Percent");
                Console.WriteLine();
                for (int i = 0; i < courseList.Count; i++)
                {
                    Console.Write($"{i + 1}.");
                    courseList[i].display_course();
                }
            }
            else
            {
                Console.WriteLine("There are currently no saved courses.");
            }

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine(" Press # from the above list to view/edit/delete a specific course.");
            Console.WriteLine(" Press A to add a new course.");
            Console.WriteLine(" Press X to quit.");
            Console.WriteLine("--------------------------------------------------------------------------------");
        }

        private static void AddCourse(List<Course> courseList)
        {
            bool valid = false;
            Course course = new Course();

            do
            {
                Console.Write("Enter a course code: ");
                string courseCode = Console.ReadLine() ?? "";
                course.code = courseCode;
                course.evaluations = new List<Evaluation>();

                valid = IsValidCourse(course);
                if (!valid)
                {
                    Console.WriteLine("ERROR: Invalid course code.");
                }
            }
            while (!valid);

            courseList.Add(course);
        }

        private static void ManageCourse(List<Course> courseList, int courseIndex)
        {
            bool returnToMain = false;

            while (!returnToMain)
            {
                Console.Clear();
                DisplayCourseMenu(courseList[courseIndex]);

                Console.Write("Enter a command: ");
                ConsoleKeyInfo key = Console.ReadKey();
                Console.WriteLine();

                if (key.KeyChar == 'D' || key.KeyChar == 'd')
                {
                    Console.Write($"Delete {courseList[courseIndex].code}? (y/n): ");
                    ConsoleKeyInfo deleteKey = Console.ReadKey();
                    Console.WriteLine();

                    if (deleteKey.KeyChar == 'Y' || deleteKey.KeyChar == 'y')
                    {
                        courseList.RemoveAt(courseIndex);
                        Console.WriteLine("Course deleted successfully. Press any key to continue...");
                        Console.ReadKey();
                        returnToMain = true;
                    }
                }
                else if (key.KeyChar == 'A' || key.KeyChar == 'a')
                {
                    AddEvaluation(courseList[courseIndex]);
                }
                else if (char.IsDigit(key.KeyChar))
                {
                    int evalIndex = int.Parse(key.KeyChar.ToString()) - 1;
                    if (evalIndex >= 0 && evalIndex < courseList[courseIndex].evaluations!.Count)
                    {
                        ManageEvaluation(courseList[courseIndex], evalIndex);
                    }
                    else
                    {
                        Console.WriteLine("Invalid evaluation number. Press any key to continue...");
                        Console.ReadKey();
                    }
                }
                else if (key.KeyChar == 'X' || key.KeyChar == 'x')
                {
                    returnToMain = true;
                }
                else
                {
                    Console.WriteLine("Invalid command. Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private static void DisplayCourseMenu(Course course)
        {
            Console.WriteLine("                           ~ GRADES TRACKING SYSTEM ~");
            Console.WriteLine("+------------------------------------------------------------------------------+");
            Console.WriteLine($"|                            {course.code} Evaluations                             |");
            Console.WriteLine("+------------------------------------------------------------------------------+");
            Console.WriteLine();

            if (course.evaluations != null && course.evaluations.Count > 0)
            {
                Console.WriteLine("#:Evaluation     Marks Earned    Out Of   Percent     Course Marks   Weight/100");
                Console.WriteLine();
                for (int i = 0; i < course.evaluations.Count; i++)
                {
                    Console.Write($"{i + 1}.");
                    Console.Write($"{course.evaluations[i].description,-17}");
                    course.evaluations[i].display_evaluations();
                }
            }
            else
            {
                Console.WriteLine($"There are currently no evaluations for {course.code}.");
            }

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine(" Press D to delete this course.");
            Console.WriteLine(" Press A to add an evaluation.");
            Console.WriteLine(" Press # from the above list to edit/delete a specific evaluation.");
            Console.WriteLine(" Press X to return to the main menu.");
            Console.WriteLine("--------------------------------------------------------------------------------");
        }

        private static void AddEvaluation(Course course)
        {
            bool valid = false;

            do
            {
                Evaluation evaluation = new Evaluation();

                // Get description
                Console.Write("Enter a description: ");
                evaluation.description = Console.ReadLine() ?? "";

                // Get out of marks
                while (true)
                {
                    Console.Write("Enter the 'out of' mark: ");
                    string input = Console.ReadLine() ?? "";
                    if (int.TryParse(input, out int outOf) && outOf >= 0)
                    {
                        evaluation.outOf = outOf;
                        break;
                    }
                    Console.WriteLine("ERROR: Invalid 'out of' mark. Must be a non-negative integer.");
                }

                // Get weight
                while (true)
                {
                    Console.Write("Enter the % weight: ");
                    string input = Console.ReadLine() ?? "";
                    if (double.TryParse(input, out double weight) && weight >= 0 && weight <= 100)
                    {
                        evaluation.weight = weight;
                        break;
                    }
                    Console.WriteLine("ERROR: Invalid weight. Must be between 0 and 100.");
                }

                // Get earned marks (optional)
                while (true)
                {
                    Console.Write("Enter marks earned or press ENTER to skip: ");
                    string input = Console.ReadLine() ?? "";
                    if (string.IsNullOrEmpty(input))
                    {
                        evaluation.earnedMarks = null;
                        break;
                    }
                    if (double.TryParse(input, out double earnedMarks) && earnedMarks >= 0)
                    {
                        evaluation.earnedMarks = earnedMarks;
                        break;
                    }
                    Console.WriteLine("ERROR: Invalid marks earned. Must be a non-negative number.");
                }

                // Add evaluation and validate
                course.evaluations!.Add(evaluation);
                valid = IsValidCourse(course);

                if (!valid)
                {
                    Console.WriteLine("ERROR: Invalid evaluation.");
                    course.evaluations.RemoveAt(course.evaluations.Count - 1);
                }
            }
            while (!valid);
        }

        private static void ManageEvaluation(Course course, int evalIndex)
        {
            bool returnToCourse = false;

            while (!returnToCourse)
            {
                Console.Clear();
                DisplayEvaluationMenu(course, evalIndex);

                Console.Write("Enter a command: ");
                ConsoleKeyInfo key = Console.ReadKey();
                Console.WriteLine();

                if (key.KeyChar == 'D' || key.KeyChar == 'd')
                {
                    Console.Write($"Delete {course.evaluations![evalIndex].description}? (y/n): ");
                    ConsoleKeyInfo deleteKey = Console.ReadKey();
                    Console.WriteLine();

                    if (deleteKey.KeyChar == 'Y' || deleteKey.KeyChar == 'y')
                    {
                        course.evaluations.RemoveAt(evalIndex);
                        Console.WriteLine("Evaluation deleted successfully. Press any key to continue...");
                        Console.ReadKey();
                        returnToCourse = true;
                    }
                }
                else if (key.KeyChar == 'E' || key.KeyChar == 'e')
                {
                    EditEvaluation(course, evalIndex);
                }
                else if (key.KeyChar == 'X' || key.KeyChar == 'x')
                {
                    returnToCourse = true;
                }
                else
                {
                    Console.WriteLine("Invalid command. Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private static void DisplayEvaluationMenu(Course course, int evalIndex)
        {
            var evaluation = course.evaluations![evalIndex];

            Console.WriteLine("+------------------------------------------------------------------------------+");
            Console.WriteLine($"|                               {course.code} {evaluation.description}                               |");
            Console.WriteLine("+------------------------------------------------------------------------------+");
            Console.WriteLine();
            Console.WriteLine("Marks Earned    Out Of   Percent     Course Marks   Weight/100");
            Console.WriteLine();
            evaluation.display_evaluations();
            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine(" Press D to delete this evaluation.");
            Console.WriteLine(" Press E to edit this evaluation.");
            Console.WriteLine(" Press X to return to the previous menu.");
            Console.WriteLine("--------------------------------------------------------------------------------");
        }

        private static void EditEvaluation(Course course, int evalIndex)
        {
            var evaluation = course.evaluations![evalIndex];

            while (true)
            {
                Console.Write($"Enter marks earned out of {evaluation.outOf}, press ENTER to leave unassigned: ");
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrEmpty(input))
                {
                    evaluation.earnedMarks = null;
                    break;
                }

                if (double.TryParse(input, out double earnedMarks) && earnedMarks >= 0)
                {
                    evaluation.earnedMarks = earnedMarks;

                    if (IsValidCourse(course))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("ERROR: Invalid 'marks earned' value.");
                        evaluation.earnedMarks = null;
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: Invalid 'marks earned' value.");
                }
            }
        }

        private static bool IsValidCourse(Course course)
        {
            try
            {
                string courseJson = JsonConvert.SerializeObject(new Course[] { course });
                string schemaText = File.ReadAllText(schema_path);
                JSchema schema = JSchema.Parse(schemaText);
                JArray courseArray = JArray.Parse(courseJson);

                return courseArray.IsValid(schema);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static List<Course> LoadCoursesFromFile(string filePath) 
        {
            try
            {
                string jsonText = File.ReadAllText(filePath);
                var courses = JsonConvert.DeserializeObject<List<Course>>(jsonText);
                return courses ?? new List<Course>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load courses from file: {ex.Message}");
            }
        }

        private static void SaveCoursesToFile(List<Course> courses, string filePath)
        {
            try
            {
                string jsonText = JsonConvert.SerializeObject(courses, Formatting.Indented);
                File.WriteAllText(filePath, jsonText);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save courses to file: {ex.Message}");
            }
        }
    }
}