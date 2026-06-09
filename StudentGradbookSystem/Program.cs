using System;// provides access to basic console input/output and other fundamental classes
using System.Collections.Generic;// allows us to use List<T>, Dictionary<TKey, TValue>, HashSet<T>, Queue<T>, Stack<T>
using System.Linq;// provides LINQ extension methods for querying collections

public class Student
{
    public string StudentId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string CourseCode { get; set; }
    public Dictionary<string, List<int>> Grades { get; set; } = new Dictionary<string, List<int>>();// key = subject, value = list of grades for that subject

    public Student(string studentId, string firstName, string lastName, string courseCode)
    {
        StudentId = studentId;
        FirstName = firstName;
        LastName = lastName;
        CourseCode = courseCode;
    }

    public string FullName => $"{FirstName} {LastName}";
}

public class Program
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
            Console.WriteLine("2. View Students by Course");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Add Student");
            Console.WriteLine("5. Remove Student");
            Console.WriteLine("6. Add Grade");
            Console.WriteLine("7. View Grades");
            Console.WriteLine("8. View Course Codes");
            Console.WriteLine("9. Add Student to Assessment Queue");
            Console.WriteLine("10. Process Assessment Queue");
            Console.WriteLine("11. View Assessment Queue");
            Console.WriteLine("12. View Recent Actions");
            Console.WriteLine("13. View Top Performing Student");
            Console.WriteLine("14. Exit");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAllStudents();
                    break;
                case "2":
                    ViewStudentsByCourse();
                    break;
                case "3":
                    SearchStudent();
                    break;
                case "4":
                    AddStudent();
                    break;
                case "5":
                    RemoveStudent();
                    break;
                case "6":
                    AddGrade(); 
                    break;
                case "7":
                    ViewGrades();
                    break;
                case "8":
                    ViewCourseCodes(); 
                    break;
                case "9":
                    AddToAssessmentQueue(); 
                    break;
                case "10":
                    ProcessAssessmentQueue(); 
                    break;
                case "11":
                    ViewAssessmentQueue();
                    break;
                case "12":
                    ViewRecentActions(); 
                    break;
                case "13":
                    ViewTopStudent();
                    break;
                case "14":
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

    static void AddStudent()
    {
        Console.Write("Enter first name: ");
        string? firstName = Console.ReadLine()?.Trim() ?? string.Empty;    

        Console.Write("Enter last name: ");
        string? lastName = Console.ReadLine()?.Trim() ?? string.Empty;

        int nextNumber = students.Count + 1;
        string? studentId = $"ST{nextNumber:D3}";

        string[] availabeCourses = { "CSD101", "JAV101", "SDET202", "DEVOPS301" };
        Random random = new Random();
        string? courseCode = availabeCourses[random.Next(availabeCourses.Length)];

        Student newStudent = new Student(studentId, firstName, lastName, courseCode);
        students.Add(newStudent);
        courseCodes.Add(courseCode);
        recentActions.Push($"Added student {studentId} - {firstName} {lastName}");

        Console.WriteLine($"Student {firstName} {lastName} added with ID {studentId} and course {courseCode}.");

    }

    static void RemoveStudent()
    {
        Console.Write("Enter student ID to remove: ");
        string? id = Console.ReadLine()?.Trim() ?? string.Empty;
        Student? student = FindStudentById(id);
        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }
        students.Remove(student);
        recentActions.Push($"Removed student {student.StudentId} - {student.FullName}");
        Console.WriteLine($"Student {student.FullName} removed successfully.");
    }
    static void ViewAllStudents()
    {
        Console.WriteLine("\nStudents:");
        foreach (Student student in students.OrderBy(s => s.LastName))
        {
            Console.WriteLine($"{student.StudentId} - {student.FullName} - {student.CourseCode}");
        }
    }
    static void ViewStudentsByCourse()
    {
        Console.Write("Enter course code: ");
        string? courseCode = Console.ReadLine()?.Trim().ToUpper() ?? string.Empty;
        var filteredStudents = students.Where(s => s.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase)).ToList();
        // CourseCode (capital C) = the property stored on the Student object, defined in the Student class
        // courseCode (lowercase c) = the local variable holding what the user typed in
        // s.CourseCode.Equals(courseCode) compares the student's stored course code against the user's input
        if (filteredStudents.Count == 0)
        {
            Console.WriteLine("No students found for this course.");
            return;
        }
        Console.WriteLine($"\nStudents in {courseCode}:");
        foreach (Student student in filteredStudents)
        {
            Console.WriteLine($"{student.StudentId} - {student.FullName}");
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
        
        if (grade < 0 || grade > 100)
        {
            Console.WriteLine("Grade must be between 0 and 100.");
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

    static void ViewAssessmentQueue()
    {
        Console.WriteLine("\nAssessment Queue:");
        if (assessmentQueue.Count == 0)
        {
            Console.WriteLine("No students in the assessment queue.");
            return;
        }
        foreach (Student student in assessmentQueue)
        {
            Console.WriteLine($"{student.StudentId} - {student.FullName} - {student.CourseCode}");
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

    static void ViewTopStudent()
    {
        var topStudent = students
            // .Select() transforms each student into a new anonymous object (new { }) that holds two things:
            //   Student = s         -> keeps a reference to the original student object
            //   AverageGrade = ...  -> calculates and stores their overall average
            //
            // The average calculation has three steps:
            //   s.Grades.Values        -> gets all the grade lists for that student e.g. [85,90,78], [72,80]
            //   .SelectMany(g => g)    -> flattens those separate lists into one single list e.g. [85,90,78,72,80]
            //                             without this you would have a list of lists which you cannot average directly
            //   .Average()             -> calculates the average of that flattened list
            .Where(s => s.Grades.Count > 0)
            .Select(s => new
            {
                Student = s,
                AverageGrade = s.Grades.Values.SelectMany(g => g).Average()// calculates the average grade across all subjects for each student
            })
            .OrderByDescending(s => s.AverageGrade)
            .FirstOrDefault();
        if (topStudent == null)
        {
            Console.WriteLine("No students with grades found.");
            return;
        }
        Console.WriteLine($"Top Performing Student: {topStudent.Student.FullName} with an average grade of {topStudent.AverageGrade:F2}");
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