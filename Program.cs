// =====================================================================
//  Student Results Processing System
//  A menu-based C# console application that:
//    - Collects details for one or more students
//    - Collects and validates scores for 5 fixed courses
//    - Computes total, average, grade and academic status
//    - Prints a neat report for every student
//    - (Bonus) Shows best student, lowest average and class average
// =====================================================================

using System.Globalization;

namespace StudentResults;

internal class Program
{
    // ----- The five fixed courses used across the whole program -----
    private static readonly string[] Courses =
    {
        "Programming with C#",
        "Database Systems",
        "Computer Networks",
        "Web Development",
        "Mathematics for Computing"
    };

    // We store every student in this list so that the report
    // (and the bonus statistics) can be produced at any time.
    private static readonly List<Student> Students = new();

    private static void Main()
    {
        Console.Title = "Student Results Processing System";
        Console.WriteLine("Welcome to the Student Results Processing System.\n");

        // ----- Main menu loop -----
        // The loop keeps the program running until the user picks Exit.
        while (true)
        {
            ShowMenu();
            string? choiceLine = Console.ReadLine();

            // If the input stream ends (EOF / redirected input), quit
            // instead of looping forever on an empty choice.
            if (choiceLine is null)
            {
                Console.WriteLine(
                    "\nThank you for using the Student Results Processing System.");
                return;
            }

            switch (choiceLine.Trim())
            {
                case "1":
                    EnterStudentResults();
                    break;
                case "2":
                    ViewStudentReport();
                    break;
                case "3":
                    Console.WriteLine(
                        "\nThank you for using the Student Results Processing System.");
                    return; // leave Main -> the program ends
                default:
                    Console.WriteLine(
                        "\nInvalid option. Please enter 1, 2 or 3.");
                    break;
            }

            Console.WriteLine("\nPress any key to return to the menu...");
            SafeReadKey();
            SafeClear();
        }
    }

    // -----------------------------------------------------------------
    //  MENU
    // -----------------------------------------------------------------
    private static void ShowMenu()
    {
        Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
        Console.WriteLine();
        Console.WriteLine("1. Enter Student Results");
        Console.WriteLine("2. View Student Report");
        Console.WriteLine("3. Exit");
        Console.WriteLine();
        Console.Write("Choose an option: ");
    }

    // -----------------------------------------------------------------
    //  OPTION 1 - Enter student details and scores
    // -----------------------------------------------------------------
    private static void EnterStudentResults()
    {
        SafeClear();
        Console.WriteLine("===== ENTER STUDENT RESULTS =====\n");

        int count = ReadNumberOfStudents();

        // Loop once per student, collecting all of their data.
        int saved = 0;
        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine($"\n--- Enter details for Student {i} ---");

            // If input ends mid-student (EOF / redirected stream), abort
            // this student and return to the menu instead of looping forever.
            string? name      = ReadNonEmpty("Enter full name: ");
            if (name is null)      { Console.WriteLine("\n(Input ended.)"); break; }
            string? id        = ReadNonEmpty("Enter student ID: ");
            if (id is null)        { Console.WriteLine("\n(Input ended.)"); break; }
            string? programme = ReadNonEmpty("Enter programme: ");
            if (programme is null) { Console.WriteLine("\n(Input ended.)"); break; }
            string? level     = ReadNonEmpty("Enter level: ");
            if (level is null)     { Console.WriteLine("\n(Input ended.)"); break; }

            // Collect and validate a score (0-100) for every course.
            int[] scores = new int[Courses.Length];
            bool inputEnded = false;
            for (int c = 0; c < Courses.Length; c++)
            {
                int? score = ReadScore($"Enter score for {Courses[c]}: ");
                if (score is null) { inputEnded = true; break; }
                scores[c] = score.Value;
            }
            if (inputEnded) { Console.WriteLine("\n(Input ended.)"); break; }

            Students.Add(new Student(name, id, programme, level, scores));
            saved++;
            Console.WriteLine($"> Student '{name}' saved successfully.");
        }

        Console.WriteLine($"\n{saved} student(s) recorded. Total in system: {Students.Count}.");
    }

    // Ask how many students to process this round (supports the
    // "any number of students" bonus, defaults to 3).
    private static int ReadNumberOfStudents()
    {
        const int minimum = 1;
        while (true)
        {
            Console.Write("How many students do you want to enter? (press Enter for 3): ");
            string? line = Console.ReadLine();

            // Empty input or EOF (redirected stream) -> default to 3 students.
            if (line is null || line.Trim().Length == 0) return 3;

            string input = line.Trim();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture,
                             out int n) && n >= minimum)
            {
                return n;
            }

            Console.WriteLine("Invalid number. Please enter a whole number of 1 or more.");
        }
    }

    // -----------------------------------------------------------------
    //  OPTION 2 - Print the full report for every student
    // -----------------------------------------------------------------
    private static void ViewStudentReport()
    {
        SafeClear();
        Console.WriteLine("===== STUDENT RESULTS REPORT =====\n");

        if (Students.Count == 0)
        {
            Console.WriteLine("No student data available yet. Please use option 1 first.");
            return;
        }

        // ----- Print each student's individual report -----
        for (int i = 0; i < Students.Count; i++)
        {
            PrintStudentReport(Students[i]);

            // Separator line between students (but not after the last one).
            if (i < Students.Count - 1)
                Console.WriteLine(new string('-', 45));
        }

        // ----- Bonus statistics -----
        PrintBonusStatistics();
    }

    private static void PrintStudentReport(Student s)
    {
        Console.WriteLine($"Student Name: {s.FullName}");
        Console.WriteLine($"Student ID:   {s.Id}");
        Console.WriteLine($"Programme:    {s.Programme}");
        Console.WriteLine($"Level:        {s.Level}");
        Console.WriteLine();

        for (int c = 0; c < Courses.Length; c++)
        {
            // Course names differ in length; align the scores to a column.
            Console.WriteLine($"{Courses[c],-28}: {s.Scores[c]}");
        }

        Console.WriteLine();
        Console.WriteLine($"Total Score:   {s.Total}");
        Console.WriteLine($"Average Score: {s.Average:F1}");
        Console.WriteLine($"Grade:         {s.Grade}");
        Console.WriteLine($"Status:        {s.Status}");
    }

    // -----------------------------------------------------------------
    //  BONUS - best student, lowest average, class average
    // -----------------------------------------------------------------
    private static void PrintBonusStatistics()
    {
        Console.WriteLine();
        Console.WriteLine("===== CLASS SUMMARY =====");

        double classAverage = Students.Average(st => st.Average);
        Console.WriteLine($"Class Average: {classAverage:F1}");

        // Best student = highest average.
        Student best = Students.OrderByDescending(st => st.Average).First();
        Console.WriteLine($"Best Student:  {best.FullName} ({best.Average:F1})");

        // Lowest average.
        Student lowest = Students.OrderBy(st => st.Average).First();
        Console.WriteLine($"Lowest Average: {lowest.FullName} ({lowest.Average:F1})");
    }

    // -----------------------------------------------------------------
    //  INPUT HELPERS (with simple validation)
    // -----------------------------------------------------------------

    // Console.Clear() throws when the program is run with redirected
    // (non-interactive) input/output. Guard it so the app behaves the
    // same whether launched normally or driven by piped input.
    private static void SafeClear()
    {
        try { Console.Clear(); }
        catch (IOException) { /* no real console attached - skip */ }
    }

    // Same idea for the "press any key" pause.
    private static void SafeReadKey()
    {
        try { Console.ReadKey(intercept: true); }
        catch (InvalidOperationException) { /* input is redirected - skip */ }
    }

    // Reads a non-empty string (a name, ID, etc.).
    // Returns null when the input stream ends (EOF), so callers can stop
    // gracefully instead of looping forever on a closed/redirected stream.
    private static string? ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();

            // Console.ReadLine() returns null at end-of-input (e.g. piped
            // input that has run out, or Ctrl+Z in a console).
            if (line is null) return null;

            string value = line.Trim();
            if (value.Length > 0) return value;

            Console.WriteLine("This field cannot be empty. Please try again.");
        }
    }

    // Reads a score and validates that it is an integer in [0, 100].
    // Returns null when the input stream ends (EOF); otherwise the score.
    private static int? ReadScore(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();

            if (line is null) return null;

            if (int.TryParse(line.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture,
                             out int score) && score >= 0 && score <= 100)
            {
                return score;
            }

            Console.WriteLine("Invalid score. Score must be between 0 and 100.");
        }
    }
}

// =====================================================================
//  Student model - keeps all data + computed results for one student
//  in one place. Computing the results in the constructor guarantees
//  they are always ready when we print the report.
// =====================================================================
internal sealed class Student
{
    public string FullName { get; }
    public string Id { get; }
    public string Programme { get; }
    public string Level { get; }
    public int[] Scores { get; }

    // ----- Computed properties -----
    public int Total { get; }
    public double Average { get; }
    public char Grade { get; }
    public string Status { get; }

    public Student(string fullName, string id, string programme, string level, int[] scores)
    {
        FullName = fullName;
        Id = id;
        Programme = programme;
        Level = level;

        // Store a defensive copy so the caller cannot change the array later.
        Scores = (int[])scores.Clone();

        Total = Scores.Sum();
        Average = Scores.Length > 0
            ? (double)Total / Scores.Length
            : 0.0;

        Grade = ComputeGrade(Average);
        Status = Average >= 50 ? "Passed" : "Failed";
    }

    // Converts an average into a letter grade using the rubric.
    private static char ComputeGrade(double average) => average switch
    {
        >= 80 => 'A',
        >= 70 => 'B',
        >= 60 => 'C',
        >= 50 => 'D',
        _     => 'F'
    };
}
