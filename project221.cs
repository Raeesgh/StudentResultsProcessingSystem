using System;

namespace StudentResultsProcessingSystem
{
    // Holds all the data and computed results for one student
    class Student
    {
        public string FullName;
        public string StudentId;
        public string Programme;
        public string Level;
        public double[] Scores = new double[Program.CourseCount];

        public double Total;
        public double Average;
        public char Grade;
        public string Status;
    }

    class Program
    {
        // The 5 courses every student is scored on
        public static readonly string[] Courses =
        {
            "Programming with C#",
            "Database Systems",
            "Computer Networks",
            "Web Development",
            "Mathematics for Computing"
        };

        public const int CourseCount = 5;

        // Storage for the students entered during the session
        static Student[] students = new Student[0];

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnterStudentResults();
                        break;
                    case "2":
                        ViewStudentReport();
                        break;
                    case "3":
                        Console.WriteLine("\nThank you for using the Student Results Processing System.");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Please choose 1, 2 or 3.\n");
                        break;
                }
            }
        }

        // Displays the main menu
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.Write("\nChoose an option: ");
        }

        // Option 1: collects details and scores for the students
        static void EnterStudentResults()
        {
            int numberOfStudents = ReadNumberOfStudents();

            students = new Student[numberOfStudents];

            for (int i = 0; i < numberOfStudents; i++)
            {
                Console.WriteLine($"\nEnter details for Student {i + 1}");

                Student student = new Student();

                Console.Write("Enter full name: ");
                student.FullName = Console.ReadLine();

                Console.Write("Enter student ID: ");
                student.StudentId = Console.ReadLine();

                Console.Write("Enter programme: ");
                student.Programme = Console.ReadLine();

                Console.Write("Enter level: ");
                student.Level = Console.ReadLine();

                Console.WriteLine();

                for (int c = 0; c < CourseCount; c++)
                {
                    student.Scores[c] = ReadValidScore(Courses[c]);
                }

                CalculateResults(student);
                students[i] = student;
            }

            Console.WriteLine("\nAll student results have been recorded successfully.");
        }

        // Asks how many students to process, enforcing a minimum of 3
        static int ReadNumberOfStudents()
        {
            int number;

            while (true)
            {
                Console.Write("Enter number of students to process (minimum 3): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out number) && number >= 3)
                {
                    return number;
                }

                Console.WriteLine("Invalid entry. Please enter a whole number that is 3 or more.");
            }
        }

        // Reads a score for a course and keeps asking until it is valid (0-100)
        static double ReadValidScore(string courseName)
        {
            double score;

            while (true)
            {
                Console.Write($"Enter score for {courseName}: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out score) && score >= 0 && score <= 100)
                {
                    return score;
                }

                Console.WriteLine("Invalid score. Score must be between 0 and 100.");
            }
        }

        // Works out total, average, grade and status for a student
        static void CalculateResults(Student student)
        {
            double total = 0;

            for (int c = 0; c < CourseCount; c++)
            {
                total += student.Scores[c];
            }

            student.Total = total;
            student.Average = total / CourseCount;
            student.Grade = GetGrade(student.Average);
            student.Status = student.Average >= 50 ? "Passed" : "Failed";
        }

        // Maps an average score to a letter grade
        static char GetGrade(double average)
        {
            if (average >= 80) return 'A';
            if (average >= 70) return 'B';
            if (average >= 60) return 'C';
            if (average >= 50) return 'D';
            return 'F';
        }

        // Option 2: displays the report for every student entered so far
        static void ViewStudentReport()
        {
            if (students.Length == 0)
            {
                Console.WriteLine("\nNo student results have been entered yet. Please choose option 1 first.");
                return;
            }

            Console.WriteLine("\n===== STUDENT RESULTS REPORT =====");

            double sumOfAverages = 0;
            Student best = students[0];
            Student lowest = students[0];

            foreach (Student student in students)
            {
                Console.WriteLine();
                Console.WriteLine($"Student Name: {student.FullName}");
                Console.WriteLine($"Student ID: {student.StudentId}");
                Console.WriteLine($"Programme: {student.Programme}");
                Console.WriteLine($"Level: {student.Level}");
                Console.WriteLine();

                for (int c = 0; c < CourseCount; c++)
                {
                    Console.WriteLine($"{Courses[c]}: {student.Scores[c]}");
                }

                Console.WriteLine();
                Console.WriteLine($"Total Score: {student.Total}");
                Console.WriteLine($"Average Score: {student.Average:0.0}");
                Console.WriteLine($"Grade: {student.Grade}");
                Console.WriteLine($"Status: {student.Status}");

                sumOfAverages += student.Average;

                if (student.Average > best.Average) best = student;
                if (student.Average < lowest.Average) lowest = student;
            }

            double classAverage = sumOfAverages / students.Length;

            Console.WriteLine();
            Console.WriteLine("----- Class Summary -----");
            Console.WriteLine($"Class Average: {classAverage:0.0}");
            Console.WriteLine($"Best Student: {best.FullName} (Average: {best.Average:0.0})");
            Console.WriteLine($"Lowest Average: {lowest.FullName} (Average: {lowest.Average:0.0})");
        }
    }
}
