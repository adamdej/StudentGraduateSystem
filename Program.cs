using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string StudentId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string CourseCode { get; set; }
    public Dictionary<string, List<int>> Grades { get; set; } = new Dictionary<string, List<int>>();

    public Student(string studentId, string firstName, string lastName, string courseCode)
    {
        StudentId = studentId;
        FirstName = firstName;
        LastName = lastName;
        CourseCode = courseCode;
    }

    public string FullName => $"{FirstName} {LastName}";
}

class Program
{
    static List<Student> students = new List<Student>();
    static HashSet<string> courseCodes = new HashSet<string>();
    static Queue<Student> assessmentQueue = new Queue<Student>();
    static Stack<string> recentActions = new Stack<string>();

    static void Main()
    {
        SeedData();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== Student Gradebook App =====");
            Console.WriteLine("1. View All Students");
            Console.WriteLine("2. Search Student");
            Console.WriteLine("3. Add Grade");
            Console.WriteLine("4. View Grades");
            Console.WriteLine("5. View Course Codes");
            Console.WriteLine("6. Add Student to Assessment Queue");
            Console.WriteLine("7. Process Assessment Queue");
            Console.WriteLine("8. View Recent Actions");
            Console.WriteLine("9. Exit");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAllStudents();
                    break;
                case "2":
                    SearchStudent();
                    break;
                case "3":
                    AddGrade();
                    break;
                case "4":
                    ViewGrades();
                    break;
                case "5":
                    ViewCourseCodes();
                    break;
                case "6":
                    AddToAssessmentQueue();
                    break;
                case "7":
                    ProcessAssessmentQueue();
                    break;
                case "8":
                    ViewRecentActions();
                    break;
                case "9":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    static void SeedData()
    {
        students.Add(new Student("ST001", "Sarah", "Ahmed", "CSD101"));
        students.Add(new Student("ST002", "James", "Brown", "JAV101"));
        students.Add(new Student("ST003", "Priya", "Patel", "SDET202"));
        students.Add(new Student("ST004", "Michael", "Smith", "DEVOPS301"));
        students.Add(new Student("ST005", "Aisha", "Khan", "CSD101"));

        foreach (Student student in students)
        {
            courseCodes.Add(student.CourseCode);
        }

        recentActions.Push("Seeded initial student data");
    }

    static void ViewAllStudents()
    {
        Console.WriteLine("\nStudents:");
        foreach (Student student in students.OrderBy(s => s.LastName))
        {
            Console.WriteLine($"{student.StudentId} - {student.FullName} - {student.CourseCode}");
        }
    }

    static Student? FindStudentById(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        string trimmed = id.Trim();
        return students.FirstOrDefault(s => s.StudentId.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
    }

    static void SearchStudent()
    {
        Console.Write("Enter student ID: ");
        string? id = Console.ReadLine();
        Student? student = FindStudentById(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.WriteLine($"{student.StudentId} - {student.FullName} - {student.CourseCode}");
    }

    static void AddGrade()
    {
        Console.Write("Enter student ID: ");
        string? id = Console.ReadLine();
        Student? student = FindStudentById(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.Write("Enter subject: ");
        string? subject = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;

        Console.Write("Enter grade: ");
        string? gradeInput = Console.ReadLine();
        if (!int.TryParse(gradeInput, out int grade))
        {
            Console.WriteLine("Invalid grade.");
            return;
        }

        if (!student.Grades.ContainsKey(subject))
        {
            student.Grades[subject] = new List<int>();
        }

        student.Grades[subject].Add(grade);
        recentActions.Push($"Added grade {grade} for {student.StudentId} in {subject}");
        Console.WriteLine("Grade added successfully.");
    }

    static void ViewGrades()
    {
        Console.Write("Enter student ID: ");
        string? id = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;
        Student? student = FindStudentById(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        if (student.Grades.Count == 0)
        {
            Console.WriteLine("No grades found.");
            return;
        }

        foreach (var subject in student.Grades)
        {
            double average = subject.Value.Average();
            Console.WriteLine($"{subject.Key}: {string.Join(", ", subject.Value)} | Average: {average:F2}");
        }
    }

    static void ViewCourseCodes()
    {
        Console.WriteLine("\nUnique Course Codes:");
        foreach (string code in courseCodes)
        {
            Console.WriteLine(code);
        }
    }

    static void AddToAssessmentQueue()
    {
        Console.Write("Enter student ID: ");
        string? id = Console.ReadLine();
        Student? student = FindStudentById(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        assessmentQueue.Enqueue(student);
        recentActions.Push($"Added {student.StudentId} to assessment queue");
        Console.WriteLine($"{student.FullName} added to assessment queue.");
    }

    static void ProcessAssessmentQueue()
    {
        if (assessmentQueue.Count == 0)
        {
            Console.WriteLine("Assessment queue is empty.");
            return;
        }

        Student student = assessmentQueue.Dequeue();
        recentActions.Push($"Processed assessment for {student.StudentId}");
        Console.WriteLine($"Processing assessment for {student.FullName}");
    }

    static void ViewRecentActions()
    {
        Console.WriteLine("\nRecent Actions:");
        foreach (string action in recentActions)
        {
            Console.WriteLine(action);
        }
    }
}